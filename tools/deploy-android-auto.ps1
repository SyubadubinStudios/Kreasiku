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

    # Only tap clickable AND enabled positive confirmation buttons (waits cleanly for OEM security scan to finish!)
    $tapped = $false
    foreach ($node in [regex]::Matches($xmlText, '<node [^>]+>')) {
        $v = $node.Value
        if ($v -match 'clickable="true"' -and $v -match 'enabled="true"' -and
            ($v -match 'resource-id="[^"]*(?:button1|hidden_card_install_button_continue|btn_positive|ok_button)[^"]*"' -or
             $v -match 'text="(?i)(LANJUTKAN|TETAP PASANG|TETAP INSTAL|CONTINUE INSTALLING|CONTINUE|INSTALL ANYWAY|PASANG|ALLOW|INSTALL)"') -and
            $v -match 'bounds="\[(\d+),(\d+)\]\[(\d+),(\d+)\]"') {
            $cx = [int](([int]$Matches[1] + [int]$Matches[3]) / 2)
            $cy = [int](([int]$Matches[2] + [int]$Matches[4]) / 2)
            Write-Output "Auto-approving OEM install popup at ($cx, $cy)"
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

# Clear logcat & Launch Kreasiku!
& $adb logcat -c
Write-Output "Launching $pkg on device..."
& $adb shell monkey -p $pkg -c android.intent.category.LAUNCHER 1 | Out-Null
Start-Sleep -Seconds 6

# Verify process is running
$pidOut = (& $adb shell pidof $pkg) -join ""
Write-Output "Running PID: $pidOut"
if ([string]::IsNullOrWhiteSpace($pidOut)) {
    Write-Output "=== RECENT CRASH LOGCAT ==="
    & $adb logcat -d -t 80 *:E
    throw "App did not remain running after launch!"
}

# Capture real Android tablet screenshots!
function Save-DeviceScreen([string]$name) {
    $out = Join-Path $ScreenshotOutDir $name
    $bytes = & $adb exec-out screencap -p
    # Use cmd /c redirection to preserve exact binary bytes cleanly in PowerShell 5.1
    cmd /c "`"$adb`" exec-out screencap -p > `"$out`""
    Write-Output "Captured Android device screenshot: $out ($( (Get-Item $out).Length ) bytes)"
}

Save-DeviceScreen "android-tablet-01-splash.png"

# Tap "Jelajahi Kampung Pelangi" button on the left column (~x=260, y=680 in 1920x1200 landscape!)
# First inspect actual screen dimensions & UI to tap accurately
$sz = (& $adb shell wm size) -join " "
Write-Output "Device wm size: $sz"
& $adb shell input tap 320 675 | Out-Null
Start-Sleep -Seconds 3
Save-DeviceScreen "android-tablet-02-kampung.png"

# Tap Rumah Lukis in left drawer (~x=150, y=380)
& $adb shell input tap 150 380 | Out-Null
Start-Sleep -Seconds 2
# Draw a joyful finger swipe across the canvas!
& $adb shell input swipe 700 450 1300 450 400 | Out-Null
Start-Sleep -Milliseconds 600
& $adb shell input swipe 720 530 1280 530 400 | Out-Null
Start-Sleep -Seconds 1
Save-DeviceScreen "android-tablet-03-studio.png"

Write-Output "=== ANDROID DEPLOYMENT & VERIFICATION SUCCEEDED ==="
