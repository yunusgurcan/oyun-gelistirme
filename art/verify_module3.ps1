$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$root = Split-Path $PSScriptRoot -Parent
$base = Join-Path $root 'game/assets/module3'
$checks = @(
    @{Dir='character';Sheet='explorer_sheet.png';Width=256;Cell=32;Count=19},
    @{Dir='effects';Sheet='effects_sheet.png';Width=96;Cell=16;Count=8}
)
$total = 0
foreach ($check in $checks) {
    $dir = Join-Path $base $check.Dir
    $meta = Get-Content (Join-Path $dir 'animations.json') -Raw | ConvertFrom-Json
    $sheet = [Drawing.Bitmap]::new((Join-Path $dir $check.Sheet))
    try {
        if ($sheet.Width -ne $check.Width -or $sheet.Height -ne $check.Count*$check.Cell) { throw "Yanlış sprite sheet ölçüsü: $($check.Sheet)" }
        $entries = @($meta.animations.PSObject.Properties)
        if ($entries.Count -ne $check.Count) { throw "Animasyon sayısı yanlış: $($check.Dir)" }
        foreach ($entry in $entries) {
            $data = $entry.Value
            if ($data.frames -ne $data.durations_ms.Count -or $data.frames -lt 2 -or $data.frames -gt ($check.Width/$check.Cell)) { throw "Kare/süre uyumsuzluğu: $($entry.Name)" }
            $path = Join-Path $dir ($entry.Name + '.ase')
            $bytes = [IO.File]::ReadAllBytes($path)
            if ([BitConverter]::ToUInt16($bytes,4) -ne 0xA5E0 -or [BitConverter]::ToUInt16($bytes,6) -ne $data.frames -or [BitConverter]::ToUInt16($bytes,8) -ne $check.Cell -or [BitConverter]::ToUInt16($bytes,10) -ne $check.Cell) { throw "ASE başlığı hatalı: $path" }
            $offset = 128
            for ($i=0; $i -lt $data.frames; $i++) {
                if ([BitConverter]::ToUInt16($bytes,$offset+4) -ne 0xF1FA -or [BitConverter]::ToUInt16($bytes,$offset+8) -ne $data.durations_ms[$i]) { throw "ASE zaman çizelgesi hatalı: $path kare $i" }
                $offset += [BitConverter]::ToUInt32($bytes,$offset)
            }
            if ($offset -ne $bytes.Length) { throw "ASE dosya uzunluğu hatalı: $path" }
            $total++
        }
    } finally { $sheet.Dispose() }
}
$tiles = [Drawing.Bitmap]::new((Join-Path $base 'tiles/world_tileset.png'))
try { if ($tiles.Width -ne 64 -or $tiles.Height -ne 64) { throw 'Tile sheet ölçüsü yanlış' } } finally { $tiles.Dispose() }
$tileMeta = Get-Content (Join-Path $base 'tiles/tiles.json') -Raw | ConvertFrom-Json
if (@($tileMeta.tiles.PSObject.Properties).Count -ne 16) { throw 'Tile sayısı yanlış' }
Write-Output "Modül 3 doğrulandı: $total ASE animasyonu, 2 sheet, 16 tile."
