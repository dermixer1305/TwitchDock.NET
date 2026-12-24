<#
.SYNOPSIS
Runs every check a release needs and prints one line per check. Exits with 1 when any of them fails.
.DESCRIPTION
Builds the solution, runs all test projects on both target frameworks, validates the API coverage, packs the packages, runs a program
that uses the packed packages and compiles it to a native executable. No Twitch account is needed. Logs are written to artifacts/release-check.
.PARAMETER SkipAot
Leaves out the native executable, which needs the C++ build tools of the platform (see docs/testing.md).
.PARAMETER Live
Also runs the read-only checks against the real Twitch services.
#>
[CmdletBinding()]
param([switch]$SkipAot, [switch]$Live)

$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$logs = Join-Path $root 'artifacts/release-check'
$cache = Join-Path $root 'artifacts/smoke-cache'
$frameworks = 'net8.0', 'net10.0'
$results = [System.Collections.Generic.List[object]]::new()
New-Item -ItemType Directory -Force $logs | Out-Null
Set-Location $root

# Runs independent commands at the same time. Every check is a name, a program and its arguments.
function Invoke-Checks([object[]]$Checks) {
    $running = foreach ($check in $Checks) {
        $log = Join-Path $logs (($check.Name -replace '[^A-Za-z0-9.]+', '-') + '.log')
        $process = Start-Process $check.Program -ArgumentList $check.Arguments -NoNewWindow -PassThru -RedirectStandardOutput $log -RedirectStandardError "$log.err"
        # Windows PowerShell reports no exit code unless the handle was read while the process existed.
        $null = $process.Handle
        [pscustomobject]@{ Name = $check.Name; Process = $process; Log = $log; Expected = $check.Expected; Started = Get-Date }
    }
    foreach ($item in $running) {
        $item.Process.WaitForExit()
        $output = @(Get-Content $item.Log -ErrorAction SilentlyContinue)
        $passed = $item.Process.ExitCode -eq 0 -and (-not $item.Expected -or ($output -match $item.Expected))
        $details = ($output | Select-String 'Failed: +(\d+), Passed: +(\d+), Skipped: +(\d+)' | ForEach-Object {
            "$($_.Matches[0].Groups[2].Value) passed, $($_.Matches[0].Groups[1].Value) failed, $($_.Matches[0].Groups[3].Value) skipped" }) -join '; '
        if (-not $passed) { $details = "$details see $($item.Log)".Trim() }
        $results.Add([pscustomobject]@{ Check = $item.Name; Result = $(if ($passed) { 'passed' } else { 'FAILED' }); Details = $details })
        Write-Host ("{0,-7} {1} {2}" -f $results[-1].Result, $item.Name, $details)
        if (-not $passed) { @(Get-Content $item.Log, "$($item.Log).err" -ErrorAction SilentlyContinue | Select-String 'error|\[FAIL\]|^  Failed' | Select-Object -First 15) | ForEach-Object { Write-Host "        $_" } }
    }
}

function New-Check([string]$Name, [string]$Arguments, [string]$Expected, [string]$Program = 'dotnet') {
    [pscustomobject]@{ Name = $Name; Program = $Program; Arguments = $Arguments; Expected = $Expected }
}

function Complete-Checks {
    $failed = @($results | Where-Object Result -eq 'FAILED')
    Write-Host ''
    Write-Host $(if ($failed) { "$($failed.Count) of $($results.Count) checks failed." } else { "All $($results.Count) checks passed." })
    exit $(if ($failed) { 1 } else { 0 })
}

$previousLive = $env:TWITCHDOCK_LIVE
$env:TWITCHDOCK_LIVE = if ($Live) { '1' } else { $null }
try {
    Invoke-Checks (New-Check 'Build without warnings' 'build TwitchDock.slnx -c Release --nologo')
    # Without a build the other checks would test old binaries.
    if ($results[-1].Result -eq 'FAILED') { Complete-Checks }

    $shell = if ($PSVersionTable.PSEdition -eq 'Core') { 'pwsh' } else { 'powershell' }
    $tests = foreach ($framework in $frameworks) {
        New-Check "Unit and contract tests $framework" "test tests/TwitchDock.Tests -c Release -f $framework --no-build --nologo"
        New-Check "Acceptance tests $framework" "test tests/TwitchDock.AcceptanceTests -c Release -f $framework --no-build --nologo"
        New-Check "Twitch CLI tests $framework" "test tests/TwitchDock.IntegrationTests -c Release -f $framework --no-build --nologo"
    }
    Invoke-Checks (@($tests) + (New-Check 'API coverage' '-NoProfile -ExecutionPolicy Bypass -File tools/Test-ApiCoverage.ps1 -RequireComplete' -Program $shell))

    # NuGet never replaces a cached version, so remove the packages of an earlier run from the private cache.
    if (Test-Path $cache) { Get-ChildItem $cache -Filter 'twitchdock.*' | Remove-Item -Recurse -Force }
    $smoke = 'tests/TwitchDock.PackageSmoke/TwitchDock.PackageSmoke.csproj'
    $packages = '-p:RestorePackagesPath="{0}"' -f $cache
    Invoke-Checks (New-Check 'Pack' 'pack TwitchDock.slnx -c Release --no-build -o artifacts/packages --nologo')
    Invoke-Checks (New-Check 'Restore the packed packages' "restore $smoke $packages")
    Invoke-Checks (New-Check 'Build with the packed packages' "build $smoke -c Release --no-restore --nologo $packages")
    Invoke-Checks ($frameworks | ForEach-Object { New-Check "Packed packages $_" "tests/TwitchDock.PackageSmoke/bin/Release/$_/TwitchDock.PackageSmoke.dll" 'native AOT: False' })

    if (-not $SkipAot) {
        $isWindowsHost = [System.Runtime.InteropServices.RuntimeInformation]::IsOSPlatform([System.Runtime.InteropServices.OSPlatform]::Windows)
        $isMac = [System.Runtime.InteropServices.RuntimeInformation]::IsOSPlatform([System.Runtime.InteropServices.OSPlatform]::OSX)
        $system = if ($isWindowsHost) { 'win' } elseif ($isMac) { 'osx' } else { 'linux' }
        $rid = "$system-$([System.Runtime.InteropServices.RuntimeInformation]::OSArchitecture)".ToLowerInvariant()
        $extension = if ($isWindowsHost) { '.exe' } else { '' }
        # One after the other: both publish through the same obj folder.
        foreach ($framework in $frameworks) {
            Invoke-Checks (New-Check "Native compilation $framework" "publish $smoke -c Release -f $framework -r $rid -p:PublishAot=true -o artifacts/aot/$framework --nologo $packages")
            if ($results[-1].Result -eq 'passed') {
                Invoke-Checks (New-Check "Native program $framework" '--smoke' 'native AOT: True' -Program (Join-Path $root "artifacts/aot/$framework/TwitchDock.PackageSmoke$extension"))
            }
        }
    }
    Complete-Checks
}
finally { $env:TWITCHDOCK_LIVE = $previousLive }
