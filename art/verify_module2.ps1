$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$root = Split-Path $PSScriptRoot -Parent
$base = Join-Path $root 'game\assets\module2'
$expect = @{
    'studies\star_8.png' = @(8,8)
    'inventory\inventory_sheet.png' = @(96,16)
    'characters\explorer_16_alt.png' = @(16,16)
    'characters\explorer_32_sheet.png' = @(128,32)
    'studies\study_sheet.png' = @(80,16)
}

foreach ($name in @('sword','shield','key','gold','potion','chest')) { $expect["inventory\$name.png"] = @(16,16) }
foreach ($name in @('idle','happy','wave','armor')) { $expect["characters\explorer_32_$name.png"] = @(32,32) }
foreach ($name in @('sphere','cube','metal','wood','dither','gold_silhouette','gold_no_outline')) { $expect["studies\$name.png"] = @(16,16) }

foreach ($relative in $expect.Keys) {
    $path = Join-Path $base $relative
    if (-not (Test-Path -LiteralPath $path)) { throw "Eksik PNG: $relative" }
    $image = [System.Drawing.Image]::FromFile($path)
    try {
        if ($image.Width -ne $expect[$relative][0] -or $image.Height -ne $expect[$relative][1]) {
            throw "Hatalı boyut: $relative $($image.Width)x$($image.Height)"
        }
    } finally { $image.Dispose() }
    if ($relative -notmatch 'sheet\.png$') {
        $ase = [System.IO.Path]::ChangeExtension($path,'.ase')
        if (-not (Test-Path -LiteralPath $ase)) { throw "Eksik ASE: $ase" }
    }
}

$layered = Join-Path $base 'inventory\chest_layers.ase'
if (-not (Test-Path -LiteralPath $layered)) { throw 'Katmanlı sandık yok.' }
$stream = [System.IO.File]::OpenRead($layered)
$reader = [System.IO.BinaryReader]::new($stream)
try {
    $stream.Position = 128
    $frameSize = $reader.ReadUInt32()
    if ($reader.ReadUInt16() -ne 0xF1FA) { throw 'ASE frame başlığı hatalı.' }
    $chunkCount = $reader.ReadUInt16()
    $stream.Position = 144
    $layerCount = 0
    for ($i=0; $i -lt $chunkCount; $i++) {
        $position = $stream.Position
        $size = $reader.ReadUInt32()
        if ($reader.ReadUInt16() -eq 0x2004) { $layerCount++ }
        $stream.Position = $position + $size
    }
    if ($layerCount -ne 3) { throw "Beklenen 3 katman yerine $layerCount katman bulundu." }
} finally { $reader.Dispose(); $stream.Dispose() }

$verifyPath = Join-Path $root 'tools\chest_layers_verify.png'
$libre = Join-Path $root 'tools\LibreSprite\libresprite.exe'
& $libre --batch $layered --save-as $verifyPath | Out-Null
if (-not (Test-Path -LiteralPath $verifyPath)) { throw 'LibreSprite katmanlı sandığı PNG olarak açamadı.' }
$flat = [System.Drawing.Bitmap]::new((Join-Path $base 'inventory\chest.png'))
$rendered = [System.Drawing.Bitmap]::new($verifyPath)
try {
    $different = 0
    for ($y=0; $y -lt 16; $y++) {
        for ($x=0; $x -lt 16; $x++) {
            $a=$flat.GetPixel($x,$y); $b=$rendered.GetPixel($x,$y)
            if (($a.A -gt 0 -or $b.A -gt 0) -and $a.ToArgb() -ne $b.ToArgb()) { $different++ }
        }
    }
    if ($different -ne 0) { throw "Katmanlı sandık görseli farklı: $different piksel" }
} finally { $flat.Dispose(); $rendered.Dispose() }

Write-Output "OK: $($expect.Count) PNG boyutu, 19 düzenlenebilir ASE, 3 sandık katmanı, 0 görünür piksel farkı."
