<#
.SYNOPSIS
    Builds self-contained installers & release bundles for Windows, Linux, macOS, and collects Android APK/AAB.
#>
param(
    [string]$Version = "1.0.0",
    [string]$RepoRoot = (Join-Path $PSScriptRoot "..")
)

$ErrorActionPreference = "Stop"
$RepoRoot = (Resolve-Path $RepoRoot).Path
$RelDir = Join-Path $RepoRoot "releases"
$StageDir = Join-Path $RelDir "_stage"
New-Item -ItemType Directory -Force -Path $RelDir, $StageDir | Out-Null

$AppCsproj = Join-Path $RepoRoot "src\Kreasiku.App\Kreasiku.App.csproj"
$IconPng = Join-Path $RepoRoot "docs\playstore\assets\icon-512-rounded.png"

Write-Output "=== 1. Publishing Windows x64 (self-contained) ==="
$winPub = Join-Path $StageDir "win-x64"
if (Test-Path $winPub) { Remove-Item $winPub -Recurse -Force }
dotnet publish $AppCsproj -c Release -r win-x64 --self-contained true `
    -p:PublishSingleFile=false -p:DebugType=None -p:DebugSymbols=false -o $winPub
if ($LASTEXITCODE -ne 0) { throw "Windows publish failed" }

# Portable ZIP
$winZip = Join-Path $RelDir "Kreasiku-v$Version-win-x64-portable.zip"
if (Test-Path $winZip) { Remove-Item $winZip -Force }
Compress-Archive -Path "$winPub\*" -DestinationPath $winZip -CompressionLevel Optimal
Write-Output "OK: $winZip"

# Windows MSI Installer via WiX 5
Write-Output "=== 2. Building Windows x64 MSI Installer (WiX) ==="
$wxs = Join-Path $RepoRoot "packaging\wix\Kreasiku.wxs"
$iconIco = Join-Path $RepoRoot "src\Kreasiku.UI\Assets\Art\kreasiku.ico"
$winMsi = Join-Path $RelDir "Kreasiku-v$Version-win-x64-setup.msi"
if (Test-Path $winMsi) { Remove-Item $winMsi -Force }
wix build $wxs -d "PublishDir=$winPub" -d "IconPath=$iconIco" -o $winMsi
if ($LASTEXITCODE -ne 0) { throw "WiX MSI build failed" }
Write-Output "OK: $winMsi"

# Linux x64 (.tar.gz with install.sh + .desktop + icon)
Write-Output "=== 3. Publishing Linux x64 ==="
$linStage = Join-Path $StageDir "linux-x64-pkg"
$linApp = Join-Path $linStage "app"
if (Test-Path $linStage) { Remove-Item $linStage -Recurse -Force }
New-Item -ItemType Directory -Force -Path $linApp | Out-Null
dotnet publish $AppCsproj -c Release -r linux-x64 --self-contained true `
    -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false -o $linApp
if ($LASTEXITCODE -ne 0) { throw "Linux publish failed" }
Copy-Item (Join-Path $RepoRoot "packaging\linux\kreasiku.desktop") $linStage -Force
Copy-Item (Join-Path $RepoRoot "packaging\linux\install.sh") $linStage -Force
if (Test-Path $IconPng) { Copy-Item $IconPng (Join-Path $linStage "kreasiku.png") -Force }
$linTar = Join-Path $RelDir "Kreasiku-v$Version-linux-x64.tar.gz"
if (Test-Path $linTar) { Remove-Item $linTar -Force }
tar -czf $linTar -C $linStage .
Write-Output "OK: $linTar"

# macOS arm64 & x64 (.app bundle tar.gz)
foreach ($rid in @("osx-arm64", "osx-x64")) {
    Write-Output "=== 4. Publishing macOS $rid (.app bundle) ==="
    $macStage = Join-Path $StageDir "$rid-pkg"
    $appRoot = Join-Path $macStage "Kreasiku.app\Contents"
    $macOsDir = Join-Path $appRoot "MacOS"
    $resDir = Join-Path $appRoot "Resources"
    if (Test-Path $macStage) { Remove-Item $macStage -Recurse -Force }
    New-Item -ItemType Directory -Force -Path $macOsDir, $resDir | Out-Null

    dotnet publish $AppCsproj -c Release -r $rid --self-contained true `
        -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:DebugType=None -p:DebugSymbols=false -o $macOsDir
    if ($LASTEXITCODE -ne 0) { throw "macOS $rid publish failed" }

    Copy-Item (Join-Path $RepoRoot "packaging\macos\Info.plist") (Join-Path $appRoot "Info.plist") -Force
    if (Test-Path $IconPng) { Copy-Item $IconPng (Join-Path $resDir "kreasiku.png") -Force }

    $macTar = Join-Path $RelDir "Kreasiku-v$Version-$rid.tar.gz"
    if (Test-Path $macTar) { Remove-Item $macTar -Force }
    tar -czf $macTar -C $macStage Kreasiku.app
    Write-Output "OK: $macTar"
}

# Collect signed Android APK & AAB if built
$apkSigned = Get-ChildItem (Join-Path $RelDir "android-apk") -Filter "*-Signed.apk" -ErrorAction SilentlyContinue | Select-Object -First 1
if (-not $apkSigned) { $apkSigned = Get-ChildItem (Join-Path $RelDir "android-apk") -Filter "*.apk" -ErrorAction SilentlyContinue | Select-Object -First 1 }
if ($apkSigned) {
    Copy-Item $apkSigned.FullName (Join-Path $RelDir "Kreasiku-v$Version-android.apk") -Force
    Write-Output "OK: Kreasiku-v$Version-android.apk"
}

$aabSigned = Get-ChildItem (Join-Path $RelDir "android-aab") -Filter "*-Signed.aab" -ErrorAction SilentlyContinue | Select-Object -First 1
if (-not $aabSigned) { $aabSigned = Get-ChildItem (Join-Path $RelDir "android-aab") -Filter "*.aab" -ErrorAction SilentlyContinue | Select-Object -First 1 }
if ($aabSigned) {
    Copy-Item $aabSigned.FullName (Join-Path $RelDir "Kreasiku-v$Version-android-playstore.aab") -Force
    Write-Output "OK: Kreasiku-v$Version-android-playstore.aab"
}

Write-Output "=== ALL RELEASE ARTIFACTS ==="
Get-ChildItem $RelDir -File | Select-Object Name, @{N='SizeMB';E={[math]::Round($_.Length/1MB,2)}} | Format-Table -AutoSize
