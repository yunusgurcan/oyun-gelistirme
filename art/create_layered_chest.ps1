# Aseprite/LibreSprite ASE biçiminde üç katmanlı bir sandık oluşturur.
# Biçim: https://github.com/aseprite/aseprite/blob/main/docs/ase-file-specs.md
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$root = Split-Path $PSScriptRoot -Parent
$inventory = Join-Path $root 'game\assets\module2\inventory'
$source = [System.Drawing.Bitmap]::new((Join-Path $inventory 'chest.png'))
$layers = @('Ahşap gövde', 'Metal çemberler', 'Altın kilit')

function New-Chunk([uint16]$kind, [byte[]]$data) {
    $stream = [System.IO.MemoryStream]::new()
    $writer = [System.IO.BinaryWriter]::new($stream)
    $writer.Write([uint32](6 + $data.Length))
    $writer.Write($kind)
    $writer.Write($data)
    $result = $stream.ToArray()
    $writer.Dispose(); $stream.Dispose()
    return ,$result
}

function New-LayerChunk([string]$name) {
    $stream = [System.IO.MemoryStream]::new()
    $writer = [System.IO.BinaryWriter]::new($stream)
    $writer.Write([uint16]3)      # Visible + editable
    $writer.Write([uint16]0)      # Image layer
    $writer.Write([uint16]0)      # Child level
    $writer.Write([uint16]0); $writer.Write([uint16]0)
    $writer.Write([uint16]0)      # Normal blend
    $writer.Write([byte]255)      # Full opacity
    $writer.Write([byte[]]@(0,0,0))
    $nameBytes = [System.Text.Encoding]::UTF8.GetBytes($name)
    $writer.Write([uint16]$nameBytes.Length)
    $writer.Write($nameBytes)
    $result = New-Chunk 0x2004 $stream.ToArray()
    $writer.Dispose(); $stream.Dispose()
    return ,$result
}

function Get-LayerIndex($pixel) {
    if ($pixel.A -eq 0) { return -1 }
    if (($pixel.R -eq 83 -and $pixel.G -eq 104) -or ($pixel.R -eq 159 -and $pixel.G -eq 185)) { return 1 }
    if (($pixel.R -eq 251 -and $pixel.G -eq 211) -or ($pixel.R -eq 255 -and $pixel.G -eq 242)) { return 2 }
    return 0
}

function New-CelChunk([int]$layerIndex) {
    $stream = [System.IO.MemoryStream]::new()
    $writer = [System.IO.BinaryWriter]::new($stream)
    $writer.Write([uint16]$layerIndex)
    $writer.Write([int16]0); $writer.Write([int16]0)
    $writer.Write([byte]255)
    $writer.Write([uint16]0)      # Raw RGBA cel
    $writer.Write([int16]0)       # Z-order
    $writer.Write([byte[]]@(0,0,0,0,0))
    $writer.Write([uint16]16); $writer.Write([uint16]16)
    for ($y=0; $y -lt 16; $y++) {
        for ($x=0; $x -lt 16; $x++) {
            $pixel = $source.GetPixel($x,$y)
            if ((Get-LayerIndex $pixel) -ne $layerIndex) { $pixel=[System.Drawing.Color]::Transparent }
            $writer.Write([byte]$pixel.R)
            $writer.Write([byte]$pixel.G)
            $writer.Write([byte]$pixel.B)
            $writer.Write([byte]$pixel.A)
        }
    }
    $result = New-Chunk 0x2005 $stream.ToArray()
    $writer.Dispose(); $stream.Dispose()
    return ,$result
}

try {
    if ($source.Width -ne 16 -or $source.Height -ne 16) { throw 'Sandık 16x16 olmalı.' }
    $chunks = [System.Collections.Generic.List[byte[]]]::new()
    foreach ($name in $layers) { $chunks.Add((New-LayerChunk $name)) }
    for ($i=0; $i -lt $layers.Count; $i++) { $chunks.Add((New-CelChunk $i)) }

    $frameSize = 16
    foreach ($chunk in $chunks) { $frameSize += $chunk.Length }
    $stream = [System.IO.MemoryStream]::new()
    $writer = [System.IO.BinaryWriter]::new($stream)
    $writer.Write([uint32](128+$frameSize))
    $writer.Write([uint16]0xA5E0)
    $writer.Write([uint16]1)
    $writer.Write([uint16]16); $writer.Write([uint16]16)
    $writer.Write([uint16]32)     # RGBA
    $writer.Write([uint32]1)      # Layer opacity valid
    $writer.Write([uint16]100)
    $writer.Write([uint32]0); $writer.Write([uint32]0)
    $writer.Write([byte]0); $writer.Write([byte[]]@(0,0,0))
    $writer.Write([uint16]0)
    $writer.Write([byte]1); $writer.Write([byte]1)
    $writer.Write([int16]0); $writer.Write([int16]0)
    $writer.Write([uint16]16); $writer.Write([uint16]16)
    $writer.Write([byte[]]::new(84))
    if ($stream.Length -ne 128) { throw "Hatalı ASE başlığı: $($stream.Length)" }

    $writer.Write([uint32]$frameSize)
    $writer.Write([uint16]0xF1FA)
    $writer.Write([uint16]$chunks.Count)
    $writer.Write([uint16]100)
    $writer.Write([byte[]]@(0,0))
    $writer.Write([uint32]0)
    foreach ($chunk in $chunks) { $writer.Write($chunk) }
    $output = Join-Path $inventory 'chest_layers.ase'
    [System.IO.File]::WriteAllBytes($output, $stream.ToArray())
    Write-Output $output
    $writer.Dispose(); $stream.Dispose()
} finally {
    $source.Dispose()
}
