$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$root = Split-Path $PSScriptRoot -Parent
$out = Join-Path $root 'game/assets/module3'
$charDir = Join-Path $out 'character'
$fxDir = Join-Path $out 'effects'
$tileDir = Join-Path $out 'tiles'
foreach ($dir in @($out,$charDir,$fxDir,$tileDir)) { [System.IO.Directory]::CreateDirectory($dir) | Out-Null }
$source = [System.Drawing.Bitmap]::new((Join-Path $root 'game/assets/module2/characters/explorer_32_idle.png'))
$ink=[System.Drawing.Color]::FromArgb(255,28,42,61)
$blue=[System.Drawing.Color]::FromArgb(255,53,148,207)
$light=[System.Drawing.Color]::FromArgb(255,159,222,238)
$gold=[System.Drawing.Color]::FromArgb(255,251,211,90)
$orange=[System.Drawing.Color]::FromArgb(255,238,119,64)
$white=[System.Drawing.Color]::FromArgb(255,255,242,207)
$green=[System.Drawing.Color]::FromArgb(255,76,154,105)
$dark=[System.Drawing.Color]::FromArgb(255,48,76,84)
function Bitmap([int]$w,[int]$h) { return [System.Drawing.Bitmap]::new($w,$h,[System.Drawing.Imaging.PixelFormat]::Format32bppArgb) }
function Rect($b,[int]$x,[int]$y,[int]$w,[int]$h,$c) { for($yy=[Math]::Max(0,$y);$yy -lt [Math]::Min($b.Height,$y+$h);$yy++){for($xx=[Math]::Max(0,$x);$xx -lt [Math]::Min($b.Width,$x+$w);$xx++){$b.SetPixel($xx,$yy,$c)}} }
function Line($b,[int]$x1,[int]$y1,[int]$x2,[int]$y2,$c) { $n=[Math]::Max([Math]::Abs($x2-$x1),[Math]::Abs($y2-$y1));if($n -eq 0){Rect $b $x1 $y1 1 1 $c;return};for($i=0;$i -le $n;$i++){Rect $b ([int][Math]::Round($x1+($x2-$x1)*$i/$n)) ([int][Math]::Round($y1+($y2-$y1)*$i/$n)) 1 1 $c} }
function Draw-Base($b,[int]$dx,[int]$dy,[string]$dir) { for($y=0;$y -lt 32;$y++){for($x=0;$x -lt 32;$x++){ $p=$source.GetPixel($x,$y); if($p.A -eq 0){continue}; $tx=if($dir -eq 'left'){31-$x}else{$x};$tx+=$dx;$ty=$y+$dy;if($tx -ge 0 -and $tx -lt 32 -and $ty -ge 0 -and $ty -lt 32){$b.SetPixel($tx,$ty,$p)} }};if($dir -eq 'up'){Rect $b (11+$dx) (8+$dy) 10 5 $blue;Rect $b (13+$dx) (9+$dy) 6 2 $light} }
function Chunk([uint16]$type,[byte[]]$data){$s=[IO.MemoryStream]::new();$w=[IO.BinaryWriter]::new($s);$w.Write([uint32](6+$data.Length));$w.Write($type);$w.Write($data);$v=$s.ToArray();$w.Dispose();$s.Dispose();return ,$v}
function Ase($path,$frames,$durations,$tag,[int]$size) {
  $all=[IO.MemoryStream]::new();$w=[IO.BinaryWriter]::new($all)
  $w.Write([byte[]]::new(128))
  for($f=0;$f -lt $frames.Count;$f++){
    $chunks=[Collections.Generic.List[byte[]]]::new()
    if($f -eq 0){
      $s=[IO.MemoryStream]::new();$cw=[IO.BinaryWriter]::new($s);$cw.Write([uint16]3);$cw.Write([uint16]0);$cw.Write([uint16]0);$cw.Write([uint16]0);$cw.Write([uint16]0);$cw.Write([uint16]0);$cw.Write([byte]255);$cw.Write([byte[]]@(0,0,0));$name=[Text.Encoding]::UTF8.GetBytes('Animasyon');$cw.Write([uint16]$name.Length);$cw.Write($name);$chunks.Add((Chunk 0x2004 $s.ToArray()));$cw.Dispose();$s.Dispose()
      $s=[IO.MemoryStream]::new();$cw=[IO.BinaryWriter]::new($s);$cw.Write([uint16]1);$cw.Write([byte[]]::new(8));$cw.Write([uint16]0);$cw.Write([uint16]($frames.Count-1));$cw.Write([byte]0);$cw.Write([uint16]0);$cw.Write([byte[]]::new(6));$cw.Write([byte[]]@(251,211,90));$cw.Write([byte]0);$name=[Text.Encoding]::UTF8.GetBytes($tag);$cw.Write([uint16]$name.Length);$cw.Write($name);$chunks.Add((Chunk 0x2018 $s.ToArray()));$cw.Dispose();$s.Dispose()
    }
    $s=[IO.MemoryStream]::new();$cw=[IO.BinaryWriter]::new($s);$cw.Write([uint16]0);$cw.Write([int16]0);$cw.Write([int16]0);$cw.Write([byte]255);$cw.Write([uint16]0);$cw.Write([int16]0);$cw.Write([byte[]]::new(5));$cw.Write([uint16]$size);$cw.Write([uint16]$size)
    for($y=0;$y -lt $size;$y++){for($x=0;$x -lt $size;$x++){$p=$frames[$f].GetPixel($x,$y);$cw.Write([byte[]]@($p.R,$p.G,$p.B,$p.A))}}
    $chunks.Add((Chunk 0x2005 $s.ToArray()));$cw.Dispose();$s.Dispose()
    $length=16;foreach($c in $chunks){$length+=$c.Length};$w.Write([uint32]$length);$w.Write([uint16]0xF1FA);$w.Write([uint16]$chunks.Count);$w.Write([uint16]$durations[$f]);$w.Write([byte[]]@(0,0));$w.Write([uint32]0);foreach($c in $chunks){$w.Write($c)}
  }
  $bytes=$all.ToArray();$h=[IO.MemoryStream]::new($bytes);$hw=[IO.BinaryWriter]::new($h);$h.Position=0;$hw.Write([uint32]$bytes.Length);$hw.Write([uint16]0xA5E0);$hw.Write([uint16]$frames.Count);$hw.Write([uint16]$size);$hw.Write([uint16]$size);$hw.Write([uint16]32);$hw.Write([uint32]1);$hw.Write([uint16]100);$hw.Write([uint32]0);$hw.Write([uint32]0);$hw.Write([byte]0);$hw.Write([byte[]]::new(3));$hw.Write([uint16]0);$hw.Write([byte]1);$hw.Write([byte]1);$hw.Write([int16]0);$hw.Write([int16]0);$hw.Write([uint16]$size);$hw.Write([uint16]$size);[IO.File]::WriteAllBytes($path,$bytes);$hw.Dispose();$h.Dispose();$w.Dispose();$all.Dispose()
}
$defs=[ordered]@{
 idle_down=@(180,180,140,280);idle_up=@(180,180,140,280);idle_left=@(180,180,140,280);idle_right=@(180,180,140,280)
 walk_down=@(110,110,110,110);walk_up=@(110,110,110,110);walk_left=@(110,110,110,110);walk_right=@(110,110,110,110)
 run_down=@(75,75,75,75,75,75);jump_down=@(90,120,180,120,100)
 sword_down=@(90,80,65,65,90,130);ranged_down=@(110,100,80,140);magic_down=@(110,100,90,90,150);combo_down=@(80,70,60,70,70,60,80,140)
 hurt_down=@(80,90,140);knockback_down=@(75,75,140);stun_down=@(130,130,130,130);death_down=@(90,90,100,120,150,280);respawn_down=@(120,110,100,100,140)
}
$atlas=Bitmap 256 (32*$defs.Count);$manifest=[ordered]@{frame_width=32;frame_height=32;columns=8;animations=[ordered]@{}}
$row=0
foreach($name in $defs.Keys){
  $d=$defs[$name];$frames=[Collections.Generic.List[System.Drawing.Bitmap]]::new();$dir=($name -split '_')[-1];if($dir -notin @('up','down','left','right')){$dir='down'}
  for($i=0;$i -lt $d.Count;$i++){
    $b=Bitmap 32 32;$dy=0;$dx=0
    if($name.StartsWith('idle')){$dy=@(0,-1,0,0)[$i]}
    if($name.StartsWith('walk')){$dy=@(0,-1,0,-1)[$i];$dx=@(-1,0,1,0)[$i]}
    if($name.StartsWith('run')){$dy=@(0,-2,0,-2,0,-1)[$i];$dx=@(-1,0,1,-1,0,1)[$i]}
    if($name.StartsWith('jump')){$dy=@(1,-2,-5,-3,0)[$i]}
    if($name.StartsWith('knockback')){$dx=@(0,-2,-4)[$i]}
    if($name.StartsWith('death')){$dy=@(0,1,2,4,6,8)[$i]}
    Draw-Base $b $dx $dy $dir
    if($name.StartsWith('idle') -and $i -eq 2 -and $dir -ne 'up'){Rect $b (12+$dx) (12+$dy) 8 1 $blue}
    if($name.StartsWith('walk') -or $name.StartsWith('run')){Rect $b (10+$dx) (26+$dy) 4 2 $ink;Rect $b (18-$dx) (26+$dy) 4 2 $ink}
    if($name.StartsWith('jump') -and $i -eq 2){Rect $b 11 28 10 1 $dark}
    if($name.StartsWith('sword') -or $name.StartsWith('combo')){if($i -ge 1 -and $i -le 4){Line $b (21+$dx) (17+$dy) (25+[int]($i/2)) (7+$i) $white;Line $b 24 16 29 (9+$i) $light;Rect $b 20 16 4 2 $gold}}
    if($name.StartsWith('ranged')){Rect $b 20 16 6 2 $gold;if($i -ge 2){Line $b 25 16 31 16 $white}}
    if($name.StartsWith('magic')){for($k=0;$k -le $i;$k++){Rect $b (24+($k%2)*2) (12-$k*2) 2 2 $(if($k%2){$light}else{$gold})}}
    if($name.StartsWith('hurt')){Rect $b 12 11 8 2 $orange}
    if($name.StartsWith('stun')){Rect $b (11+$i*3) 4 2 2 $gold}
    if($name.StartsWith('death') -and $i -ge 3){Rect $b 10 (27-$i) 12 2 $dark}
    if($name.StartsWith('respawn')){for($k=0;$k -le $i;$k++){Rect $b (7+$k*4) 4 2 2 $gold}}
    $frames.Add($b)
    for($y=0;$y -lt 32;$y++){for($x=0;$x -lt 32;$x++){ $atlas.SetPixel($i*32+$x,$row*32+$y,$b.GetPixel($x,$y)) }}
  }
  Ase (Join-Path $charDir "$name.ase") $frames $d $name 32
  $manifest.animations[$name]=[ordered]@{row=$row;frames=$d.Count;durations_ms=$d;loop=($name -match '^(idle|walk|run|stun)')}
  foreach($b in $frames){$b.Dispose()};$row++
}
$atlas.Save((Join-Path $charDir 'explorer_sheet.png'),[Drawing.Imaging.ImageFormat]::Png);$atlas.Dispose()
($manifest|ConvertTo-Json -Depth 6)|Set-Content (Join-Path $charDir 'animations.json') -Encoding UTF8

$fxDefs=[ordered]@{bouncing_ball=@(90,90,90,90,90,90);fire=@(100,100,100,100);smoke=@(110,110,110,110,150);water=@(130,130,130,130);explosion=@(60,60,70,80,90,110);magic=@(90,90,90,90,120);hit=@(55,60,75,110);particles=@(90,90,90,90)}
$fxAtlas=Bitmap 96 (16*$fxDefs.Count);$fxMeta=[ordered]@{frame_width=16;frame_height=16;columns=6;animations=[ordered]@{}};$row=0
foreach($name in $fxDefs.Keys){$d=$fxDefs[$name];$frames=[Collections.Generic.List[System.Drawing.Bitmap]]::new();for($i=0;$i -lt $d.Count;$i++){$b=Bitmap 16 16
  switch($name){
    'bouncing_ball' {$yy=@(2,5,9,11,8,4)[$i];$h=@(5,7,6,3,7,5)[$i];Rect $b 5 $yy 6 $h $gold;Rect $b 6 $yy 3 1 $white}
    'fire' {Rect $b 5 (9-$i%2) 6 6 $orange;Rect $b (7+$i%2) (4+$i%2) 3 9 $gold;Rect $b 8 10 2 3 $white}
    'smoke' {Rect $b (6-$i) (10-$i*2) (3+$i) (3+$i) $dark;Rect $b (8+$i%2) (8-$i*2) 3 3 $light}
    'water' {for($x=0;$x -lt 16;$x++){Rect $b $x (8+[int][Math]::Round([Math]::Sin(($x+$i*2)*0.65))) 1 5 $blue};Rect $b (2+$i*3) 9 3 1 $light}
    'explosion' {Rect $b (7-$i) (7-$i) (2+$i*2) (2+$i*2) $(if($i%2){$orange}else{$gold});Rect $b 6 6 4 4 $white}
    'magic' {for($k=0;$k -lt (3+$i);$k++){Rect $b (($k*5+$i*3)%15) (($k*7+$i*2)%15) 2 2 $(if($k%2){$light}else{$gold})}}
    'hit' {Line $b (8-$i) 8 (8+$i) 8 $white;Line $b 8 (8-$i) 8 (8+$i) $gold}
    'particles' {for($k=0;$k -lt 5;$k++){Rect $b (($k*3+$i*2)%15) (($k*5+$i*3)%15) 1 1 $(if($k%2){$light}else{$gold})}}
  };$frames.Add($b);for($y=0;$y -lt 16;$y++){for($x=0;$x -lt 16;$x++){$fxAtlas.SetPixel($i*16+$x,$row*16+$y,$b.GetPixel($x,$y))}}}
  Ase (Join-Path $fxDir "$name.ase") $frames $d $name 16;$fxMeta.animations[$name]=[ordered]@{row=$row;frames=$d.Count;durations_ms=$d;loop=($name -in @('bouncing_ball','fire','smoke','water','particles'))};foreach($b in $frames){$b.Dispose()};$row++}
$fxAtlas.Save((Join-Path $fxDir 'effects_sheet.png'),[Drawing.Imaging.ImageFormat]::Png);$fxAtlas.Dispose();($fxMeta|ConvertTo-Json -Depth 6)|Set-Content (Join-Path $fxDir 'animations.json') -Encoding UTF8

$names=@('grass','dirt','stone','wall','water','path','tree','plant','grass_dirt_top','grass_dirt_bottom','grass_dirt_left','grass_dirt_right','dungeon_floor','dungeon_wall','dungeon_corner','dungeon_door')
$tiles=Bitmap 64 64;$tileMap=[ordered]@{tile_width=16;tile_height=16;columns=4;tiles=[ordered]@{}}
for($j=0;$j -lt $names.Count;$j++){$name=$names[$j];$b=Bitmap 16 16;$base= switch -Regex ($name){'grass|tree|plant'{$green;break};'dirt|path'{$orange;break};'water'{$blue;break};default{$dark}};Rect $b 0 0 16 16 $base
  if($name -match 'grass_dirt'){Rect $b 0 0 16 16 $orange;switch -Regex($name){'top'{Rect $b 0 0 16 8 $green};'bottom'{Rect $b 0 8 16 8 $green};'left'{Rect $b 0 0 8 16 $green};'right'{Rect $b 8 0 8 16 $green}}}
  for($k=0;$k -lt 12;$k++){ $x=1+(($k*7+$j*3)%13);$y=1+(($k*11+$j*5)%14);Rect $b $x $y 2 1 $(if($name -match 'water'){$light}elseif($name -match 'grass|tree|plant'){$light}else{$ink}) }
  if($name -eq 'tree'){Rect $b 7 8 3 8 $orange;Rect $b 3 2 10 9 $green;Rect $b 5 3 3 2 $light}
  if($name -eq 'plant'){Rect $b 7 9 2 6 $ink;Line $b 7 11 3 7 $green;Line $b 9 12 13 6 $light}
  if($name -match 'wall'){Line $b 0 7 15 7 $ink;Line $b 8 0 8 7 $ink;Line $b 4 8 4 15 $ink;Line $b 12 8 12 15 $ink}
  if($name -eq 'dungeon_corner'){Rect $b 0 0 4 16 $ink;Rect $b 0 0 16 4 $ink}
  if($name -eq 'dungeon_door'){Rect $b 3 3 10 13 $ink;Rect $b 5 5 6 11 $orange;Rect $b 9 10 1 1 $gold}
  if($name -in @('grass','dirt','stone','water','path','dungeon_floor')){for($n=0;$n -lt 16;$n++){$b.SetPixel(0,$n,$base);$b.SetPixel(15,$n,$base);$b.SetPixel($n,0,$base);$b.SetPixel($n,15,$base)}}
  for($y=0;$y -lt 16;$y++){for($x=0;$x -lt 16;$x++){$tiles.SetPixel(($j%4)*16+$x,[int][Math]::Floor($j/4)*16+$y,$b.GetPixel($x,$y))}};$tileMap.tiles[$name]=[ordered]@{x=($j%4);y=[int][Math]::Floor($j/4)};$b.Dispose()}
$tiles.Save((Join-Path $tileDir 'world_tileset.png'),[Drawing.Imaging.ImageFormat]::Png);$tiles.Dispose();($tileMap|ConvertTo-Json -Depth 5)|Set-Content (Join-Path $tileDir 'tiles.json') -Encoding UTF8
$source.Dispose();Write-Output "Module 3 generated: $($defs.Count) character animations, $($fxDefs.Count) studies/effects, $($names.Count) tiles."
