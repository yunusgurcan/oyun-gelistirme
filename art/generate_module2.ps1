$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$root = Split-Path $PSScriptRoot -Parent
$assets = Join-Path $root 'game\assets\module2'
$icons = Join-Path $assets 'inventory'
$characters = Join-Path $assets 'characters'
$studies = Join-Path $assets 'studies'
foreach ($folder in @($icons, $characters, $studies)) {
    New-Item -ItemType Directory -Force -Path $folder | Out-Null
}

$c = @{
    clear = [System.Drawing.Color]::Transparent
    ink = [System.Drawing.Color]::FromArgb(26, 31, 53)
    deep = [System.Drawing.Color]::FromArgb(39, 55, 86)
    steelDark = [System.Drawing.Color]::FromArgb(83, 104, 132)
    steel = [System.Drawing.Color]::FromArgb(159, 185, 199)
    ice = [System.Drawing.Color]::FromArgb(222, 243, 238)
    blueDark = [System.Drawing.Color]::FromArgb(39, 100, 128)
    blue = [System.Drawing.Color]::FromArgb(77, 166, 187)
    blueLight = [System.Drawing.Color]::FromArgb(178, 234, 247)
    goldDark = [System.Drawing.Color]::FromArgb(161, 91, 47)
    gold = [System.Drawing.Color]::FromArgb(251, 211, 107)
    goldLight = [System.Drawing.Color]::FromArgb(255, 242, 170)
    woodDark = [System.Drawing.Color]::FromArgb(98, 59, 45)
    wood = [System.Drawing.Color]::FromArgb(178, 105, 58)
    woodLight = [System.Drawing.Color]::FromArgb(224, 152, 86)
    purpleDark = [System.Drawing.Color]::FromArgb(91, 58, 121)
    purple = [System.Drawing.Color]::FromArgb(170, 105, 199)
    purpleLight = [System.Drawing.Color]::FromArgb(224, 164, 231)
    green = [System.Drawing.Color]::FromArgb(85, 183, 132)
    red = [System.Drawing.Color]::FromArgb(224, 95, 106)
}

function New-Canvas([int]$width, [int]$height) {
    return [System.Drawing.Bitmap]::new($width, $height, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
}

function Pixel($bmp, [int]$x, [int]$y, [string]$color) {
    if ($x -ge 0 -and $y -ge 0 -and $x -lt $bmp.Width -and $y -lt $bmp.Height) {
        $bmp.SetPixel($x, $y, $c[$color])
    }
}

function Rect($bmp, [int]$x, [int]$y, [int]$width, [int]$height, [string]$color) {
    for ($yy=$y; $yy -lt $y+$height; $yy++) {
        for ($xx=$x; $xx -lt $x+$width; $xx++) { Pixel $bmp $xx $yy $color }
    }
}

function Save-Png($bmp, [string]$path) {
    $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
    Write-Output $path
}

function Copy-To-Sheet($sheet, $sprite, [int]$offsetX, [int]$offsetY) {
    for ($y=0; $y -lt $sprite.Height; $y++) {
        for ($x=0; $x -lt $sprite.Width; $x++) {
            $sheet.SetPixel($offsetX+$x, $offsetY+$y, $sprite.GetPixel($x, $y))
        }
    }
}

# Ders 11: ilk 8x8 nesne. Simetrik yıldız, tek piksellik parıltı.
$star = New-Canvas 8 8
foreach ($point in @(@(3,0),@(4,0),@(3,1),@(4,1),@(0,3),@(1,3),@(2,2),@(5,2),@(6,3),@(7,3),@(2,4),@(5,4),@(3,5),@(4,5),@(3,6),@(4,6),@(3,7),@(4,7))) {
    Pixel $star $point[0] $point[1] 'gold'
}
Rect $star 3 2 2 3 'goldLight'
Save-Png $star (Join-Path $studies 'star_8.png')
$star.Dispose()

$inventoryNames = @('sword','shield','key','gold','potion','chest')
$inventoryBitmaps = @()

# Kılıç: 1-2 piksellik merdiven kümeleri, parlak ağız, altın kabza.
$b = New-Canvas 16 16
foreach ($p in @(@(11,1),@(10,2),@(9,3),@(8,4),@(7,5),@(6,6),@(5,7),@(4,8))) {
    Rect $b ($p[0]-1) $p[1] 4 2 'ink'
    Pixel $b $p[0] $p[1] 'ice'
    Pixel $b ($p[0]+1) ($p[1]+1) 'steel'
}
Rect $b 3 8 7 2 'ink'; Rect $b 4 8 5 1 'gold'
Rect $b 3 10 3 4 'ink'; Rect $b 4 10 1 3 'goldDark'
Rect $b 2 13 4 2 'ink'; Rect $b 3 13 2 1 'goldLight'
$inventoryBitmaps += $b

# Kalkan: silüet önce, yüzey sonra, ortada ışıltılı arma.
$b = New-Canvas 16 16
$left = @(3,2,2,2,2,2,3,3,4,4,5,6)
$right = @(12,13,13,13,13,13,12,12,11,11,10,9)
for ($i=0; $i -lt $left.Count; $i++) {
    $y=$i+2
    Rect $b $left[$i] $y ($right[$i]-$left[$i]+1) 1 'ink'
    if ($right[$i]-$left[$i] -gt 2) { Rect $b ($left[$i]+1) $y ($right[$i]-$left[$i]-1) 1 'blue' }
}
Rect $b 4 3 2 7 'blueLight'; Rect $b 11 3 2 7 'blueDark'
Rect $b 7 5 2 6 'gold'; Rect $b 5 7 6 2 'goldLight'
$inventoryBitmaps += $b

# Anahtar: halka, sap ve dişler farklı kümeler.
$b = New-Canvas 16 16
Rect $b 2 3 7 7 'ink'; Rect $b 3 4 5 5 'gold'; Rect $b 4 5 3 3 'clear'
Rect $b 8 6 6 3 'ink'; Rect $b 8 7 5 1 'goldLight'
Rect $b 11 9 2 3 'ink'; Rect $b 11 9 1 2 'gold'
Rect $b 13 8 2 4 'ink'; Pixel $b 13 9 'gold'
$inventoryBitmaps += $b

# Altın: basamaklı daire ve hue-shift gölge.
$b = New-Canvas 16 16
$coinLeft = @(6,4,3,2,2,2,2,2,3,4,6)
$coinRight = @(9,11,12,13,13,13,13,13,12,11,9)
for ($i=0; $i -lt $coinLeft.Count; $i++) {
    $y=$i+2
    Rect $b $coinLeft[$i] $y ($coinRight[$i]-$coinLeft[$i]+1) 1 'ink'
    if ($coinRight[$i]-$coinLeft[$i] -gt 2) { Rect $b ($coinLeft[$i]+1) $y ($coinRight[$i]-$coinLeft[$i]-1) 1 'gold' }
}
Rect $b 5 4 5 2 'goldLight'; Rect $b 10 7 2 4 'goldDark'; Rect $b 7 6 2 5 'goldLight'
$inventoryBitmaps += $b

# İksir: cam konturu, mor sıvı ve yansıyan ışık.
$b = New-Canvas 16 16
Rect $b 6 1 4 3 'ink'; Rect $b 7 1 2 2 'woodLight'
Rect $b 5 4 6 3 'ink'; Rect $b 6 4 4 2 'blueLight'
$flaskLeft = @(4,3,3,3,3,4,5)
$flaskRight = @(11,12,12,12,12,11,10)
for ($i=0; $i -lt $flaskLeft.Count; $i++) {
    $y=$i+7
    Rect $b $flaskLeft[$i] $y ($flaskRight[$i]-$flaskLeft[$i]+1) 1 'ink'
    if ($flaskRight[$i]-$flaskLeft[$i] -gt 2) { Rect $b ($flaskLeft[$i]+1) $y ($flaskRight[$i]-$flaskLeft[$i]-1) 1 'purple' }
}
Rect $b 5 9 2 3 'purpleLight'; Rect $b 10 9 1 3 'purpleDark'; Pixel $b 7 8 'ice'
$inventoryBitmaps += $b

# Sandık: kavisli kapak, ahşap gövde, ince metal çemberler ve altın kilit.
$b = New-Canvas 16 16
Rect $b 4 3 8 1 'ink'; Rect $b 3 4 10 1 'ink'
Rect $b 2 5 12 4 'ink'; Rect $b 3 5 10 3 'woodLight'
Rect $b 3 7 10 1 'woodDark'
Rect $b 2 8 12 6 'ink'; Rect $b 3 9 10 4 'wood'
Rect $b 3 10 10 1 'woodLight'; Rect $b 4 12 8 1 'woodDark'
Rect $b 4 5 1 8 'steelDark'; Rect $b 11 5 1 8 'steelDark'
Pixel $b 4 5 'steel'; Pixel $b 11 5 'steel'
Rect $b 7 7 2 5 'ink'; Rect $b 7 8 2 3 'gold'; Pixel $b 8 9 'goldLight'
$inventoryBitmaps += $b

$coinSilhouette = New-Canvas 16 16
$coinWithoutOutline = New-Canvas 16 16
for ($y=0; $y -lt 16; $y++) {
    for ($x=0; $x -lt 16; $x++) {
        $pixel = $inventoryBitmaps[3].GetPixel($x,$y)
        if ($pixel.A -gt 0) {
            $coinSilhouette.SetPixel($x,$y,$c.ink)
            if ($pixel.ToArgb() -eq $c.ink.ToArgb()) { $pixel=$c.goldDark }
            $coinWithoutOutline.SetPixel($x,$y,$pixel)
        }
    }
}
Save-Png $coinSilhouette (Join-Path $studies 'gold_silhouette.png')
Save-Png $coinWithoutOutline (Join-Path $studies 'gold_no_outline.png')
$coinSilhouette.Dispose(); $coinWithoutOutline.Dispose()

$sheet = New-Canvas 96 16
for ($i=0; $i -lt $inventoryBitmaps.Count; $i++) {
    Save-Png $inventoryBitmaps[$i] (Join-Path $icons ($inventoryNames[$i]+'.png'))
    Copy-To-Sheet $sheet $inventoryBitmaps[$i] ($i*16) 0
    $inventoryBitmaps[$i].Dispose()
}
Save-Png $sheet (Join-Path $icons 'inventory_sheet.png')
$sheet.Dispose()

# Ders 19: ilk 16x16 karakterin alternatif yeşil tulumlu sürümü.
$source = [System.Drawing.Bitmap]::new((Join-Path $root 'game\assets\characters\player.png'))
$alt = New-Canvas 16 16
for ($y=0; $y -lt 16; $y++) {
    for ($x=0; $x -lt 16; $x++) {
        $pixel = $source.GetPixel($x,$y)
        if ($pixel.R -eq 77 -and $pixel.G -eq 166 -and $pixel.B -eq 187) { $pixel=$c.green }
        elseif ($pixel.R -eq 39 -and $pixel.G -eq 100 -and $pixel.B -eq 128) { $pixel=$c.blueDark }
        $alt.SetPixel($x,$y,$pixel)
    }
}
Save-Png $alt (Join-Path $characters 'explorer_16_alt.png')

# Ders 20: 32x32 anatomik detay, ifade, poz ve ekipman varyasyonları.
$names = @('idle','happy','wave','armor')
$charSheet = New-Canvas 128 32
for ($variant=0; $variant -lt 4; $variant++) {
    $b = New-Canvas 32 32
    for ($y=0; $y -lt 32; $y++) {
        for ($x=0; $x -lt 32; $x++) {
            $b.SetPixel($x,$y,$source.GetPixel([int][Math]::Floor($x/2),[int][Math]::Floor($y/2)))
        }
    }
    Rect $b 12 4 7 2 'blueLight'; Rect $b 10 8 2 2 'ice'
    Rect $b 13 17 6 3 'ink'; Rect $b 14 17 4 2 'gold'
    Rect $b 10 25 4 2 'steelDark'; Rect $b 19 25 4 2 'steelDark'
    if ($variant -eq 1) {
        Rect $b 12 12 2 2 'deep'; Rect $b 19 12 2 2 'deep'
        Pixel $b 15 15 'deep'; Pixel $b 16 16 'deep'; Pixel $b 17 15 'deep'
    }
    if ($variant -eq 2) {
        Rect $b 25 14 4 7 'clear'; Rect $b 25 9 3 8 'ink'
        Rect $b 26 10 2 5 'blue'; Rect $b 24 7 5 3 'ink'
        Rect $b 25 7 3 2 'goldLight'
    }
    if ($variant -eq 3) {
        Rect $b 8 18 5 5 'ink'; Rect $b 9 18 4 3 'steel'
        Rect $b 20 18 5 5 'ink'; Rect $b 20 18 4 3 'steelDark'
        Rect $b 12 20 9 5 'ink'; Rect $b 13 20 7 3 'steel'
        Rect $b 15 20 3 3 'goldLight'
    }
    Save-Png $b (Join-Path $characters ('explorer_32_'+$names[$variant]+'.png'))
    Copy-To-Sheet $charSheet $b ($variant*32) 0
    $b.Dispose()
}
Save-Png $charSheet (Join-Path $characters 'explorer_32_sheet.png')
$charSheet.Dispose(); $source.Dispose(); $alt.Dispose()

# Ders 16-17: küre, küp, metal, ahşap ve kontrollü dithering örnekleri.
$studyNames = @('sphere','cube','metal','wood','dither')
$studySheet = New-Canvas 80 16
for ($index=0; $index -lt $studyNames.Count; $index++) {
    $b = New-Canvas 16 16
    switch ($studyNames[$index]) {
        'sphere' {
            for ($y=2; $y -le 13; $y++) { for ($x=2; $x -le 13; $x++) {
                $dx=$x-7.5; $dy=$y-7.5; $dist=[Math]::Sqrt($dx*$dx+$dy*$dy)
                if ($dist -le 5.8) {
                    $shade = if ($dist -ge 5.1) {'ink'} elseif ($x+$y -lt 12) {'blueLight'} elseif ($x+$y -lt 19) {'blue'} else {'blueDark'}
                    Pixel $b $x $y $shade
                }
            }}
            Rect $b 5 4 3 2 'ice'
        }
        'cube' {
            Rect $b 6 2 4 1 'ink'; Rect $b 4 3 8 1 'ink'
            Rect $b 3 4 10 9 'ink'
            Rect $b 4 4 8 2 'blueLight'; Rect $b 6 3 4 1 'ice'
            Rect $b 4 6 4 6 'blue'; Rect $b 8 6 4 6 'blueDark'
            Rect $b 8 6 1 6 'steelDark'; Rect $b 4 11 4 1 'steel'
        }
        'metal' {
            Rect $b 2 3 12 10 'ink'; Rect $b 3 4 10 8 'steelDark'
            Rect $b 4 5 8 2 'steel'; Rect $b 5 5 5 1 'ice'
            Rect $b 5 9 7 2 'steel'; Pixel $b 4 5 'ice'
            Pixel $b 4 10 'ink'; Pixel $b 11 10 'ink'
        }
        'wood' {
            Rect $b 2 3 12 10 'ink'; Rect $b 3 4 10 8 'wood'
            Rect $b 4 5 7 1 'woodLight'; Rect $b 5 7 6 1 'woodDark'
            Rect $b 4 9 8 1 'woodLight'; Rect $b 8 10 3 1 'woodDark'
            Rect $b 11 5 1 5 'goldDark'
        }
        'dither' {
            for ($y=2; $y -le 13; $y++) { for ($x=2; $x -le 13; $x++) {
                $dx=$x-7.5; $dy=$y-7.5; $dist=[Math]::Sqrt($dx*$dx+$dy*$dy)
                if ($dist -le 5.8) {
                    $shade = if ($dist -ge 5.1) {'ink'} elseif ($y -lt 6) {'purpleLight'} elseif ($y -lt 10 -and (($x+$y)%2 -eq 0)) {'purpleLight'} elseif ($y -lt 10) {'purple'} elseif (($x+$y)%2 -eq 0) {'purple'} else {'purpleDark'}
                    Pixel $b $x $y $shade
                }
            }}
        }
    }
    Save-Png $b (Join-Path $studies ($studyNames[$index]+'.png'))
    Copy-To-Sheet $studySheet $b ($index*16) 0
    $b.Dispose()
}
Save-Png $studySheet (Join-Path $studies 'study_sheet.png')
$studySheet.Dispose()
