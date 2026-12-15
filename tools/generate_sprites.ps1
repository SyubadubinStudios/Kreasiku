<#
.SYNOPSIS
    Generates optimized 2D game sprites, smooth multi-frame idle breathing animations,
    and projected ground shadows for Kreasiku mascots using sprite-gen.
.DESCRIPTION
    Pipeline:
      1. Downscales high-resolution Rodin MCP illustrations into 256x256 RGBA frames
         for optimal Blitz.Net texture memory footprint.
      2. Runs `sprite-gen breathe --mode smooth --loop-cells 8` to synthesize silky
         8-frame breathing idle loops (saved as horizontal sprite sheets + individual frames).
      3. Runs `sprite-gen shadow` to project soft ground contact shadows.
#>
param(
    [string]$ArtDir = (Join-Path $PSScriptRoot "..\src\Kreasiku.UI\Assets\Art"),
    [string]$SpriteRoot = (Join-Path $PSScriptRoot "..\src\Kreasiku.UI\Assets\Sprites")
)

$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing

function Resize-Png {
    param([string]$Source, [string]$Dest, [int]$Width, [int]$Height)
    $srcImg = [System.Drawing.Image]::FromFile($Source)
    try {
        $bmp = New-Object System.Drawing.Bitmap($Width, $Height, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
        try {
            $g = [System.Drawing.Graphics]::FromImage($bmp)
            try {
                $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
                $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
                $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
                $g.CompositingQuality = [System.Drawing.Drawing2D.CompositingQuality]::HighQuality
                $g.Clear([System.Drawing.Color]::Transparent)
                $g.DrawImage($srcImg, 0, 0, $Width, $Height)
            } finally { $g.Dispose() }
            $dir = Split-Path $Dest -Parent
            New-Item -ItemType Directory -Force -Path $dir | Out-Null
            $bmp.Save($Dest, [System.Drawing.Imaging.ImageFormat]::Png)
        } finally { $bmp.Dispose() }
    } finally { $srcImg.Dispose() }
}

function Pack-StripSheet {
    param([string]$FrameDir, [string]$OutSheet)
    $files = Get-ChildItem -Path $FrameDir -Filter "*.png" | Sort-Object Name
    if ($files.Count -eq 0) { throw "No frames found in $FrameDir" }
    $first = [System.Drawing.Image]::FromFile($files[0].FullName)
    $fw = $first.Width; $fh = $first.Height
    $first.Dispose()

    $sheet = New-Object System.Drawing.Bitmap(($fw * $files.Count), $fh, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    try {
        $g = [System.Drawing.Graphics]::FromImage($sheet)
        try {
            $g.Clear([System.Drawing.Color]::Transparent)
            for ($i = 0; $i -lt $files.Count; $i++) {
                $fImg = [System.Drawing.Image]::FromFile($files[$i].FullName)
                try {
                    $g.DrawImage($fImg, $i * $fw, 0, $fw, $fh)
                } finally { $fImg.Dispose() }
            }
        } finally { $g.Dispose() }
        $sheet.Save($OutSheet, [System.Drawing.Imaging.ImageFormat]::Png)
    } finally { $sheet.Dispose() }
    return $files.Count
}

New-Item -ItemType Directory -Force -Path $SpriteRoot | Out-Null

# Optimize background panoramas for Blitz.Net (1200x800 crisp 3:2)
Resize-Png -Source (Join-Path $ArtDir "kampung_pelangi_bg.png") -Dest (Join-Path $SpriteRoot "kampung_pelangi_game.png") -Width 1200 -Height 800
Resize-Png -Source (Join-Path $ArtDir "hero_splash.png") -Dest (Join-Path $SpriteRoot "hero_splash_game.png") -Width 1200 -Height 800
Write-Output "Optimized game panoramas (1200x800)."

$mascots = @("kiki", "bimo", "naya", "lala", "jaka")
$tempBase = Join-Path $env:TEMP "kreasiku_spritegen"
if (Test-Path $tempBase) { Remove-Item $tempBase -Recurse -Force }
New-Item -ItemType Directory -Force -Path $tempBase | Out-Null

foreach ($m in $mascots) {
    $src = Join-Path $ArtDir "mascot_$m.png"
    $inDir = Join-Path $tempBase "$m\in"
    $outDir = Join-Path $tempBase "$m\breathe"
    $shadowDir = Join-Path $tempBase "$m\shadow"
    New-Item -ItemType Directory -Force -Path $inDir | Out-Null

    # Create 256x256 base frame and duplicate for 8-frame loop input so sprite-gen breathe generates an 8-frame smooth animation
    $basePng = Join-Path $inDir "frame_00.png"
    Resize-Png -Source $src -Dest $basePng -Width 256 -Height 256
    for ($i = 1; $i -lt 8; $i++) {
        Copy-Item $basePng (Join-Path $inDir ("frame_{0:D2}.png" -f $i))
    }

    Write-Output "Running sprite-gen breathe for $m..."
    & sprite-gen breathe --mode smooth --depth 0.018 --depth-x 0.025 --breaths 1 $inDir $outDir
    if ($LASTEXITCODE -ne 0) { throw "sprite-gen breathe failed for $m" }

    Write-Output "Running sprite-gen shadow for $m..."
    & sprite-gen shadow --source $basePng --out-dir $shadowDir --squash 0.28 --shear 0.2 --opacity 0.22 --blur 6 --color "#3B281B"
    if ($LASTEXITCODE -ne 0) { throw "sprite-gen shadow failed for $m" }

    $sheetPath = Join-Path $SpriteRoot "mascot_${m}_idle_sheet.png"
    $count = Pack-StripSheet -FrameDir $outDir -OutSheet $sheetPath

    # Copy shadow PNG if produced
    $shadowPng = Get-ChildItem -Path $shadowDir -Filter "*.png" | Select-Object -First 1
    if ($shadowPng) {
        Copy-Item $shadowPng.FullName (Join-Path $SpriteRoot "mascot_${m}_shadow.png") -Force
    }
    # Copy breathe metadata JSON
    $metaJson = Join-Path $outDir "breathe.json"
    if (Test-Path $metaJson) {
        Copy-Item $metaJson (Join-Path $SpriteRoot "mascot_${m}_breathe.json") -Force
    }
    Write-Output "OK: $m -> $sheetPath ($count frames, 256x256 each)"
}

Write-Output "=== Sprite-Gen Pipeline Complete ==="
Get-ChildItem $SpriteRoot | Select-Object Name, Length
