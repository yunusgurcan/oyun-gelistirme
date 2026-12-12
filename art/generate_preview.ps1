$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$root = Split-Path $PSScriptRoot -Parent
$assets = Join-Path $root 'game\assets\module2'
$output = Join-Path $root 'docs\modul-2-onizleme.png'
$preview = [System.Drawing.Bitmap]::new(840, 560)
$graphics = [System.Drawing.Graphics]::FromImage($preview)
$font = [System.Drawing.Font]::new('Consolas', 15, [System.Drawing.FontStyle]::Bold)
$brush = [System.Drawing.SolidBrush]::new([System.Drawing.Color]::FromArgb(222,243,238))

function Draw-Asset([string]$path, [int]$x, [int]$y, [int]$scale) {
    $sprite = [System.Drawing.Bitmap]::new($path)
    try {
        $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
        $graphics.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
        $graphics.DrawImage($sprite, [System.Drawing.Rectangle]::new($x,$y,$sprite.Width*$scale,$sprite.Height*$scale), 0,0,$sprite.Width,$sprite.Height,[System.Drawing.GraphicsUnit]::Pixel)
    } finally { $sprite.Dispose() }
}

try {
    $graphics.Clear([System.Drawing.Color]::FromArgb(23,32,49))
    $graphics.DrawString('MODUL 2 / PIKSEL SANATI', $font, $brush, 24, 16)
    $graphics.DrawString('16x16 ENVANTER', $font, $brush, 24, 56)
    Draw-Asset (Join-Path $assets 'inventory\inventory_sheet.png') 24 88 7
    $graphics.DrawString('Kilic     Kalkan    Anahtar   Altin     Iksir     Sandik', $font, $brush, 24, 210)
    $graphics.DrawString('32x32 KARAKTER VARYASYONLARI', $font, $brush, 24, 258)
    Draw-Asset (Join-Path $assets 'characters\explorer_32_sheet.png') 24 290 4
    $graphics.DrawString('Normal       Mutlu        Selam        Zirhli', $font, $brush, 24, 430)
    $graphics.DrawString('16x16 ALTERNATIF', $font, $brush, 590, 258)
    Draw-Asset (Join-Path $assets 'characters\explorer_16_alt.png') 600 290 8
    $graphics.DrawString('ISIK VE DOKU', $font, $brush, 24, 465)
    Draw-Asset (Join-Path $assets 'studies\study_sheet.png') 24 492 3
    $graphics.DrawString('8x8 YILDIZ', $font, $brush, 570, 465)
    Draw-Asset (Join-Path $assets 'studies\star_8.png') 590 492 6
    $preview.Save($output, [System.Drawing.Imaging.ImageFormat]::Png)
    Write-Output $output
} finally {
    $brush.Dispose(); $font.Dispose(); $graphics.Dispose(); $preview.Dispose()
}
