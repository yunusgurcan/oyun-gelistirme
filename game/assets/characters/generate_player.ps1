$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$pixels = @(
    '................',
    '.....XXXXXX.....',
    '....XBBBBBBX....',
    '...XBBBBBBBBX...',
    '...XVVVVVVVVX...',
    '...XVVVVVVVVX...',
    '...XVVPPVVVVX...',
    '....XBBBBBBX....',
    '....XXYYYYXX....',
    '....XBBBBBBX....',
    '...XXBBBBBBXX...',
    '...XSBBSXSBBX...',
    '...XSBBSXSBBX...',
    '....XXSXXSXX....',
    '....XSSXXSSX....',
    '....XXXX.XXXX...'
)

$colors = @{
    '.' = [System.Drawing.Color]::Transparent
    'X' = [System.Drawing.Color]::FromArgb(26,31,53)
    'B' = [System.Drawing.Color]::FromArgb(77,166,187)
    'V' = [System.Drawing.Color]::FromArgb(178,234,247)
    'Y' = [System.Drawing.Color]::FromArgb(251,211,107)
    'S' = [System.Drawing.Color]::FromArgb(39,100,128)
    'P' = [System.Drawing.Color]::FromArgb(255,189,134)
}

if ($pixels.Count -ne 16 -or @($pixels | Where-Object { $_.Length -ne 16 }).Count -gt 0) {
    throw 'Karakter tam olarak 16x16 piksel olmalı.'
}

$bitmap = New-Object System.Drawing.Bitmap 16,16
try {
    for ($y=0; $y -lt 16; $y++) {
        for ($x=0; $x -lt 16; $x++) {
            $bitmap.SetPixel($x, $y, $colors[[string]$pixels[$y][$x]])
        }
    }
    $output = Join-Path $PSScriptRoot 'player.png'
    $bitmap.Save($output, [System.Drawing.Imaging.ImageFormat]::Png)
    Write-Output $output
} finally {
    $bitmap.Dispose()
}
