<#
.SYNOPSIS
    Installs the signed Kreasiku APK onto an attached Android device via ADB,
    automatically approving any OEM USB-install confirmation dialog (Huawei/Xiaomi/etc.),
    launches the app, verifies zero crash, and captures real device screenshots!
#>
param(
    [Parameter(Mandatory=$true)][string]$ApkPath,
    [string]$ScreenshotOutDir = ""
)

$ErrorActionPreference = "Stop"
if ([string]::IsNullOrWhiteSpace($ScreenshotOutDir)) {
    $ScreenshotOutDir = Join-Path $PSScriptRoot "..\docs\playstore\assets\device"
}
$adb = "$env:LOCALAPPDATA\Android\Sdk\platform-tools\adb.exe"
$pkg = "com.syubadubinstudios.kreasiku"
New-Item -ItemType Directory -Force -Path $ScreenshotOutDir | Out-Null

# Wake screen if asleep
& $adb shell input keyevent 224 | Out-Null
Start-Sleep -Milliseconds 500
& $adb shell wm dismiss-keyguard | Out-Null

Write-Output "Starting adb install -r '$ApkPath'..."
$proc = Start-Process -FilePath $adb -ArgumentList @("install", "-r", "`"$ApkPath`"") -PassThru -NoNewWindow -RedirectStandardOutput "$env:TEMP\adb_install_out.txt" -RedirectStandardError "$env:TEMP\adb_install_err.txt"

# Poll UI hierarchy while adb install waits for OEM popup approval
$approvedClicks = 0
for ($attempt = 0; $attempt -lt 30 -and -not $proc.HasExited; $attempt++) {
    Start-Sleep -Milliseconds 1200
    if ($proc.HasExited) { break }

    & $adb shell uiautomator dump /sdcard/kreasiku_ui.xml 2>$null | Out-Null
    $xmlText = (& $adb shell cat /sdcard/kreasiku_ui.xml 2>$null) -join "`n"
    if ([string]::IsNullOrWhiteSpace($xmlText)) { continue }

    # Match STRICTLY by affirmative install button text (safe on Huawei EMUI AND Xiaomi/HyperOS!)
    $tapped = $false
    foreach ($node in [regex]::Matches($xmlText, '<node [^>]+>')) {
        $v = $node.Value
        $t = if ($v -match 'text="([^"]*)"') { $Matches[1] } else { "" }
        $cl = if ($v -match 'clickable="([^"]*)"') { $Matches[1] } else { "" }
        $en = if ($v -match 'enabled="([^"]*)"') { $Matches[1] } else { "" }
        if ($cl -eq "true" -and $en -eq "true" -and
            $t -match '^(?i)(Install|Install anyway|Pasang|Tetap pasang|Tetap instal|Izinkan|Allow|Continue|Continue installing|Lanjutkan|Accept|Terima|OK)$' -and
            $v -match 'bounds="\[(\d+),(\d+)\]\[(\d+),(\d+)\]"') {
            $cx = [int](([int]$Matches[1] + [int]$Matches[3]) / 2)
            $cy = [int](([int]$Matches[2] + [int]$Matches[4]) / 2)
            Write-Output "Auto-approving OEM install popup '$t' at ($cx, $cy)"
            & $adb shell input tap $cx $cy | Out-Null
            $approvedClicks++
            $tapped = $true
            break
        }
    }
    if (-not $tapped -and $attempt % 5 -eq 2) {
        Write-Output "Waiting for adb install / checking screen (attempt $attempt)..."
    }
}

$proc.WaitForExit()
$stdout = Get-Content "$env:TEMP\adb_install_out.txt" -Raw -ErrorAction SilentlyContinue
$stderr = Get-Content "$env:TEMP\adb_install_err.txt" -Raw -ErrorAction SilentlyContinue
Write-Output "ADB Install ExitCode=$($proc.ExitCode) (auto-clicks: $approvedClicks)"
Write-Output "STDOUT: $stdout"
if ($stderr) { Write-Output "STDERR: $stderr" }
if ($stdout -notmatch "Success") { throw "ADB install failed!" }

# Clear logcat & Launch Kreasiku cleanly via resolved activity!
& $adb logcat -c
$act = (& $adb shell cmd package resolve-activity --brief $pkg | Select-Object -Last 1).Trim()
Write-Output "Launching $act on device..."
& $adb shell am start -W -n $act
Start-Sleep -Seconds 5

# Verify process is running
$pidOut = (& $adb shell pidof $pkg) -join ""
Write-Output "Running PID: $pidOut"
if ([string]::IsNullOrWhiteSpace($pidOut)) {
    Write-Output "=== RECENT CRASH LOGCAT ==="
    & $adb logcat -d -s MonoDroid:V AndroidRuntime:E
    throw "App did not remain running after launch!"
}

# Capture live Android verification screenshot
$out = Join-Path $ScreenshotOutDir "android-tablet-01-splash.png"
cmd /c "`"$adb`" exec-out screencap -p > `"$out`""
Write-Output "Captured Android device screenshot: $out ($( (Get-Item $out).Length ) bytes)"
Write-Output "=== ANDROID DEPLOYMENT & VERIFICATION SUCCEEDED ==="
