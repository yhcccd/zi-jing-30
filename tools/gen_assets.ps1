# 《紫荆三十载》占位像素资产生成脚本（程序化生成，自产CC0）
# 后期可用正式美术直接替换同名PNG，碰撞/互动盒在chapters.json独立定义，换图不改代码
Add-Type -AssemblyName System.Drawing
$ErrorActionPreference = 'Stop'
$out = 'C:\Users\HW\Desktop\youx\src\Assets\Sprites'
New-Item -ItemType Directory -Force -Path $out | Out-Null

# ---------- 精细像素小人（Yuppie Psycho 风格：16x24网格 x3 = 48x72） ----------
# 模板字符: k轮廓 h头发 s皮肤 S肤阴 t上衣 u内衬 d裤 e鞋 a帽 c胸前细节
function Render-Rows($rows, $scale, $path, $map) {
  $h = $rows.Count; $w = $rows[0].Length
  $bmp = New-Object System.Drawing.Bitmap ($w*$scale), ($h*$scale)
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.Clear([System.Drawing.Color]::Transparent)
  for ($y=0; $y -lt $h; $y++) { for ($x=0; $x -lt $w; $x++) {
    $ch = [string]$rows[$y][$x]
    if ($ch -ne '.' -and $map.ContainsKey($ch)) {
      $br = New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml($map[$ch]))
      $g.FillRectangle($br, $x*$scale, $y*$scale, $scale, $scale); $br.Dispose()
    }
  }}
  $g.Dispose(); $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
  Write-Host "OK $path"
}
# 横向多帧sheet（走路动画用）
function Render-Sheet($frames, $scale, $path, $map) {
  $h = $frames[0].Count; $w = $frames[0][0].Length; $n = $frames.Count
  $bmp = New-Object System.Drawing.Bitmap ($w*$n*$scale), ($h*$scale)
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.Clear([System.Drawing.Color]::Transparent)
  for ($f=0; $f -lt $n; $f++) { for ($y=0; $y -lt $h; $y++) { for ($x=0; $x -lt $w; $x++) {
    $ch = [string]$frames[$f][$y][$x]
    if ($ch -ne '.' -and $map.ContainsKey($ch)) {
      $br = New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml($map[$ch]))
      $g.FillRectangle($br, ($f*$w+$x)*$scale, $y*$scale, $scale, $scale); $br.Dispose()
    }
  }}}
  $g.Dispose(); $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
  Write-Host "OK $path"
}
function Rev-Rows($rows) { $r = @(); foreach ($s in $rows) { $a = $s.ToCharArray(); [Array]::Reverse($a); $r += (-join $a) }; return ,$r }
function CharMap($hair, $top, $shirt, $pants, $shoe, $hat, $chest) {
  $m = New-Object System.Collections.Hashtable ([System.StringComparer]::Ordinal)
  $m['k']='#1a1c2c'; $m['s']='#f0c090'; $m['S']='#d8a070'; $m['h']=$hair
  $m['t']=$top; $m['u']=$shirt; $m['d']=$pants; $m['e']=$shoe; $m['a']=$hat; $m['c']=$chest
  return $m
}

# 头部（发型/脸/眼/颈）
$HeadHair = @(
"....kkkkkkkk....",
"...khhhhhhhhk...",
"..khhhhhhhhhhk..",
"..khhhhhhhhhhk..",
"..khhsssssshhk..",
"..khsssssssshk..",
"..kssksssskssk..",
"..kSssssssssSk..",
"...kssssssssk...",
".....kssssk.....")
# 戴帽头部（记者帽/大檐帽/草帽）
$HeadHat = @(
"....kaaaaaak....",
"...kaaaaaaaak...",
".kaaaaaaaaaaaak.",
"..khhhhhhhhhhk..",
"..khhsssssshhk..",
"..khsssssssshk..",
"..kssksssskssk..",
"..kSssssssssSk..",
"...kssssssssk...",
".....kssssk.....")
# 双马尾头部
$HeadGirl = @(
"....kkkkkkkk....",
"...khhhhhhhhk...",
".kkhhhhhhhhhhkk.",
".khkhhhhhhhhkhk.",
".khksssssssskhk.",
"..khsssssssshk..",
"..kssksssskssk..",
"..kSssssssssSk..",
"...kssssssssk...",
".....kssssk.....")
# 眼镜头部（厚镜框）
$HeadGlasses = $HeadHair.Clone()
$HeadGlasses[6] = "..ksskksskkssk.."

# 躯干（带胸前相机=玩家）
$TorsoCam = @(
"...kttttttttk...",
"..kttuuuuuuttk..",
"..kttukkkkuuttk..",
"..kttukcckuuttk..",
"..kttuuuuuuttk..",
"..kttttttttttk..",
"..kstttttttttsk..",
"...kttttttttk...")
# 躯干（普通内衬）
$TorsoPlain = @(
"...kttttttttk...",
"..kttuuuuuuttk..",
"..kttuuuuuuttk..",
"..kttuuuuuuttk..",
"..kttuuuuuuttk..",
"..kttttttttttk..",
"..kstttttttttsk..",
"...kttttttttk...")
# 裙装躯干+腿
$TorsoSkirt = @(
"...kttttttttk...",
"..kttuuuuuuttk..",
"..kttuuuuuuttk..",
"..kttuuuuuuttk..",
"..kttuuuuuuttk..",
"..kttttttttttk..",
".kttttttttttttk.",
".kttttttttttttk.")
$LegsSkirt = @(
"..kttttttttttk..",
"...kssk..kssk...",
"...kssk..kssk...",
"...kssk..kssk...",
"...keek..keek...",
"..keeek..keeek..")
# 腿部三姿态：站立/跨步/并步（走路4帧=跨步,并步,反跨步,并步）
$LegsIdle = @(
"...kddkkkkddk...",
"...kddk..kddk...",
"...kddk..kddk...",
"...kddk..kddk...",
"...keek..keek...",
"..keeek..keeek..")
$LegsStride = @(
"...kddkkkkddk...",
"..kddk....kddk..",
"..kddk....kddk..",
".kddk......kddk.",
".keek......keek.",
"keeek......keeek")
$LegsPass = @(
"...kddkkkkddk...",
"....kddddddk....",
"....kddkkddk....",
"....kddk.kddk...",
"....keek.keek...",
"................")

# 玩家=摄影记者林晓（蓝外套+胸前相机+走路sheet）
$mapPlayer = CharMap '#3a2c1e' '#3b6fd4' '#f4f4f4' '#22263a' '#4a3626' '#3b6fd4' '#6cd4d4'
Render-Rows ($HeadHair + $TorsoCam + $LegsIdle) 3 "$out\player.png" $mapPlayer
$walkFrames = @(
  ($HeadHair + $TorsoCam + $LegsStride),
  ($HeadHair + $TorsoCam + $LegsPass),
  ($HeadHair + $TorsoCam + (Rev-Rows $LegsStride)),
  ($HeadHair + $TorsoCam + $LegsPass))
Render-Sheet $walkFrames 3 "$out\player_walk.png" $mapPlayer

# 祖父林耀祖35岁（记者帽+橙色记者背心）
$mapGrand = CharMap '#3a2c1e' '#e8863b' '#f4f4f4' '#22263a' '#4a3626' '#8a8f98' '#f4c430'
Render-Rows ($HeadHat + $TorsoPlain + $LegsIdle) 3 "$out\grandfather.png" $mapGrand

# 小女孩（双马尾+红裙）
$mapGirl = CharMap '#3a2c1e' '#d43b3b' '#f4f4f4' '#f0c090' '#a02828' '#d43b3b' '#f4f4f4'
Render-Rows ($HeadGirl + $TorsoSkirt + $LegsSkirt) 3 "$out\girl.png" $mapGirl

# 报摊贩（草帽+绿衣+围裙）
$mapVendor = CharMap '#3a2c1e' '#3a7a3a' '#f0e0c0' '#8a5a2c' '#4a3626' '#f4c430' '#f0e0c0'
Render-Rows ($HeadHat + $TorsoPlain + $LegsIdle) 3 "$out\vendor.png" $mapVendor

# 警员（蓝制服+大檐帽）
$mapPolice = CharMap '#3a2c1e' '#2a4d9b' '#f4f4f4' '#22263a' '#1a1c2c' '#2a4d9b' '#f4c430'
Render-Rows ($HeadHat + $TorsoPlain + $LegsIdle) 3 "$out\police.png" $mapPolice

# 馆长（灰发+眼镜+灰开衫）
$mapCurator = CharMap '#8a8f98' '#8a8f98' '#f4f4f4' '#22263a' '#4a3626' '#8a8f98' '#f4f4f4'
Render-Rows ($HeadGlasses + $TorsoPlain + $LegsIdle) 3 "$out\curator.png" $mapCurator

# 人群（12x20网格 x3 = 36x60）三色变体
$CrowdRows = @(
"...kkkkkk...",
"..khhhhhhk..",
"..kssssssk..",
"..kskssksk..",
"..kssssssk..",
"...kssssk...",
"..kttttttk..",
".kttttttttk.",
".kttttttttk.",
".kttttttttk.",
".kttttttttk.",
"..kttttttk..",
"..kddddddk..",
"..kdd..ddk..",
"..kdd..ddk..",
"..kdd..ddk..",
"..kdd..ddk..",
"..kdd..ddk..",
"..kee..eek..",
"..kkk..kkk..")
foreach ($cv in @(@('1','#404860'), @('2','#2a4d9b'), @('3','#a02828'))) {
  $mc = CharMap '#3a2c1e' $cv[1] '#f0c090' '#22263a' '#1a1c2c' $cv[1] '#f0c090'
  Render-Rows $CrowdRows 3 "$out\crowd$($cv[0]).png" $mc
}

# ---------- 道具图标（32x32） ----------
function New-Icon($path, $draw) {
  $bmp = New-Object System.Drawing.Bitmap 32,32
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.Clear([System.Drawing.Color]::Transparent)
  $g.SmoothingMode = 'None'
  & $draw $g
  $g.Dispose()
  $bmp.Save($path, [System.Drawing.Imaging.ImageFormat]::Png)
  $bmp.Dispose()
  Write-Host "OK $path"
}
function B($g,$x,$y,$w,$h,$c){ $br=New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml($c)); $g.FillRectangle($br,$x,$y,$w,$h); $br.Dispose() }

# 老相机
New-Icon "$out\camera_old.png" { param($g)
  B $g 2 8 28 18 '#4a4f58'; B $g 4 10 24 14 '#8a8f98'
  B $g 10 4 12 6 '#4a4f58'; B $g 12 12 8 8 '#1a1c2c'; B $g 14 14 4 4 '#6cd4d4'
  B $g 24 10 4 4 '#f4c430'; B $g 2 8 28 2 '#1a1c2c'
}
# 记者证
New-Icon "$out\press_pass.png" { param($g)
  B $g 14 0 4 6 '#d43b3b'; B $g 6 6 20 24 '#f4f4f4'; B $g 6 6 20 6 '#3b6fd4'
  B $g 9 15 6 6 '#f0c090'; B $g 17 15 8 2 '#8a8f98'; B $g 17 19 8 2 '#8a8f98'
  B $g 9 24 14 2 '#d43b3b'
}
# 号外报纸
New-Icon "$out\newspaper.png" { param($g)
  B $g 4 4 24 26 '#f0e0c0'; B $g 4 4 24 6 '#d43b3b'
  B $g 6 12 20 2 '#4a4f58'; B $g 6 16 20 2 '#8a8f98'; B $g 6 20 12 2 '#8a8f98'
  B $g 6 24 20 2 '#8a8f98'
}
# 照片图标
New-Icon "$out\photo_icon.png" { param($g)
  B $g 4 4 24 24 '#f4f4f4'; B $g 6 6 20 16 '#22263a'
  B $g 12 10 4 10 '#8a8f98'; B $g 10 8 8 4 '#d43b3b'; B $g 18 8 6 4 '#f4f4f4'
}

# ---------- 旗帜 ----------
# 五星红旗 60x40
$bmp = New-Object System.Drawing.Bitmap 60,40
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.ColorTranslator]::FromHtml('#de2910'))
function Star($g,$cx,$cy,$r,$rot){
  $pts = New-Object 'System.Drawing.PointF[]' 10
  for($i=0;$i -lt 10;$i++){
    $ang = $rot + $i*[Math]::PI/5
    $rr = if($i%2 -eq 0){$r}else{$r*0.4}
    $pts[$i] = New-Object System.Drawing.PointF ($cx+$rr*[Math]::Cos($ang)), ($cy+$rr*[Math]::Sin($ang))
  }
  $br=New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#ffde00'))
  $g.FillPolygon($br,$pts); $br.Dispose()
}
Star $g 12 12 7 (-[Math]::PI/2)
Star $g 24 5 2.5 (-[Math]::PI/2+0.4)
Star $g 28 10 2.5 (-[Math]::PI/2+0.7)
Star $g 28 16 2.5 (-[Math]::PI/2+1.0)
Star $g 24 21 2.5 (-[Math]::PI/2+1.3)
$g.Dispose(); $bmp.Save("$out\flag_cn.png",[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "OK flag_cn.png"

# 紫荆花旗 60x40（红底白色五瓣紫荆花）
$bmp = New-Object System.Drawing.Bitmap 60,40
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.ColorTranslator]::FromHtml('#de2910'))
$g.SmoothingMode='AntiAlias'
$br=New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::White)
for($i=0;$i -lt 5;$i++){
  $ang = $i*2*[Math]::PI/5 - [Math]::PI/2
  $px = 30 + 8*[Math]::Cos($ang); $py = 20 + 8*[Math]::Sin($ang)
  $path = New-Object System.Drawing.Drawing2D.GraphicsPath
  $path.AddEllipse(-5,-9,10,18)
  $mx = New-Object System.Drawing.Drawing2D.Matrix
  $mx.RotateAt($ang*180/[Math]::PI+90, (New-Object System.Drawing.PointF 0,0))
  $path.Transform($mx)
  $mx2 = New-Object System.Drawing.Drawing2D.Matrix
  $mx2.Translate($px,$py)
  $path.Transform($mx2)
  $g.FillPath($br,$path)
  $path.Dispose(); $mx.Dispose(); $mx2.Dispose()
}
$br.Dispose()
# 花心与五颗红星
$br=New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#de2910'))
for($i=0;$i -lt 5;$i++){
  $ang = $i*2*[Math]::PI/5 - [Math]::PI/2
  $px = 30 + 8*[Math]::Cos($ang); $py = 20 + 8*[Math]::Sin($ang)
  $g.FillEllipse($br,$px-1.5,$py-1.5,3,3)
}
$br.Dispose(); $g.Dispose()
$bmp.Save("$out\flag_hk.png",[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "OK flag_hk.png"

# 旗杆 16x320
$bmp = New-Object System.Drawing.Bitmap 16,320
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::Transparent)
B $g 6 8 4 312 '#8a8f98'; B $g 6 8 1 312 '#c8c8d0'
$br=New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#f4c430'))
$g.FillEllipse($br,3,0,10,10); $br.Dispose()
$g.Dispose(); $bmp.Save("$out\flag_pole.png",[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "OK flag_pole.png"

# ---------- 场景道具 ----------
# 报摊 160x128
$bmp = New-Object System.Drawing.Bitmap 160,128
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::Transparent)
B $g 8 24 144 100 '#2a5a2a'; B $g 8 24 144 8 '#3a7a3a'
B $g 0 8 160 20 '#d43b3b'; B $g 0 8 160 4 '#a02828'
for($i=0;$i -lt 5;$i++){ B $g (16+$i*28) 40 22 30 '#f0e0c0'; B $g (16+$i*28) 40 22 6 (@('#3b6fd4','#d43b3b','#f4c430','#6cd4d4','#e8863b')[$i]) }
B $g 16 80 128 36 '#8a5a2c'
$f=New-Object System.Drawing.Font('Microsoft YaHei',14,[System.Drawing.FontStyle]::Bold)
$br=New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::White)
$g.DrawString('报摊',$f,$br,58,9)
$br.Dispose(); $f.Dispose(); $g.Dispose()
$bmp.Save("$out\newsstand.png",[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "OK newsstand.png"

# 倒计时钟外框 96x96（数字运行时绘制）
$bmp = New-Object System.Drawing.Bitmap 96,96
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::Transparent)
B $g 40 64 16 32 '#4a4f58'; B $g 8 8 80 60 '#1a1c2c'; B $g 12 12 72 52 '#22263a'
B $g 8 8 80 4 '#f4c430'
$f=New-Object System.Drawing.Font('Microsoft YaHei',9)
$br=New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#f4c430'))
$g.DrawString('回归倒计时',$f,$br,16,44)
$br.Dispose(); $f.Dispose(); $g.Dispose()
$bmp.Save("$out\countdown_clock.png",[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "OK countdown_clock.png"

# 雨伞架 64x80
$bmp = New-Object System.Drawing.Bitmap 64,80
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::Transparent)
B $g 12 48 40 28 '#4a4f58'; B $g 12 48 40 4 '#8a8f98'
$cols=@('#d43b3b','#3b6fd4','#f4c430')
for($i=0;$i -lt 3;$i++){
  $x=18+$i*12
  B $g $x 16 3 36 '#8a5a2c'
  $br=New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml($cols[$i]))
  $g.FillPie($br,$x-6,6,15,16,180,180); $br.Dispose()
}
$g.Dispose(); $bmp.Save("$out\umbrella_stand.png",[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "OK umbrella_stand.png"

# 电视墙 128x96
$bmp = New-Object System.Drawing.Bitmap 128,96
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::Transparent)
B $g 0 0 128 96 '#1a1c2c'
for($r=0;$r -lt 2;$r++){ for($c=0;$c -lt 3;$c++){
  B $g (4+$c*42) (4+$r*46) 38 42 '#22263a'
  B $g (8+$c*42) (8+$r*46) 30 20 '#de2910'
  B $g (14+$c*42) (12+$r*46) 6 6 '#ffde00'
}}
$g.Dispose(); $bmp.Save("$out\tv_wall.png",[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "OK tv_wall.png"

# 博物馆展台 64x80
$bmp = New-Object System.Drawing.Bitmap 64,80
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::Transparent)
B $g 8 24 48 56 '#404860'; B $g 4 16 56 10 '#8a8f98'; B $g 8 24 48 4 '#6a7090'
$g.Dispose(); $bmp.Save("$out\pedestal.png",[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "OK pedestal.png"

# 褪色画卷 320x128（7段，第一段微光）
$bmp = New-Object System.Drawing.Bitmap 320,128
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::Transparent)
B $g 0 0 320 128 '#8a5a2c'; B $g 8 8 304 112 '#f0e0c0'
for($i=0;$i -lt 7;$i++){
  $x=12+$i*43
  $c = if($i -eq 0){'#c8b898'}else{'#e8e0d0'}
  B $g $x 16 39 96 $c
  B $g $x 16 39 2 '#8a8f98'
}
$f=New-Object System.Drawing.Font('Microsoft YaHei',9)
$br=New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#8a8f98'))
$g.DrawString('紫荆记忆画卷（褪色）',$f,$br,96,100)
$br.Dispose(); $f.Dispose(); $g.Dispose()
$bmp.Save("$out\scroll_painting.png",[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "OK scroll_painting.png"

# 机位标记 48x16
$bmp = New-Object System.Drawing.Bitmap 48,16
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::Transparent)
for($i=0;$i -lt 6;$i++){ B $g ($i*8) 4 6 8 '#f4c430' }
$g.Dispose(); $bmp.Save("$out\spot_marker.png",[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "OK spot_marker.png"

# ---------- 背景 ----------
# 标题背景 1280x720（维港夜色+紫荆花）
$bmp = New-Object System.Drawing.Bitmap 1280,720
$g = [System.Drawing.Graphics]::FromImage($bmp)
$sky=New-Object System.Drawing.Drawing2D.LinearGradientBrush (New-Object System.Drawing.Point 0,0),(New-Object System.Drawing.Point 0,720),([System.Drawing.ColorTranslator]::FromHtml('#0a0e2a')),([System.Drawing.ColorTranslator]::FromHtml('#2a1a4a'))
$g.FillRectangle($sky,0,0,1280,720); $sky.Dispose()
$rnd = New-Object System.Random 7
# 天际线
for($i=0;$i -lt 26;$i++){
  $x=$i*50+$rnd.Next(-8,8); $w=36+$rnd.Next(0,20); $h=120+$rnd.Next(0,260)
  B $g $x (560-$h) $w $h '#141830'
  for($wy=560-$h+10;$wy -lt 550;$wy+=16){ for($wx=$x+5;$wx -lt $x+$w-6;$wx+=12){
    if($rnd.Next(0,3) -eq 0){ B $g $wx $wy 5 7 '#f4c430' }
  }}
}
# 海面
B $g 0 560 1280 160 '#0a1228'
for($i=0;$i -lt 60;$i++){ B $g ($rnd.Next(0,1280)) (570+$rnd.Next(0,140)) ($rnd.Next(10,50)) 2 '#1a2a4a' }
# 紫荆花（中央偏右）
$g.SmoothingMode='AntiAlias'
$br=New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#e88ab0'))
for($i=0;$i -lt 5;$i++){
  $ang=$i*2*[Math]::PI/5-[Math]::PI/2
  $px=980+70*[Math]::Cos($ang); $py=300+70*[Math]::Sin($ang)
  $path=New-Object System.Drawing.Drawing2D.GraphicsPath
  $path.AddEllipse(-42,-80,84,160)
  $mx=New-Object System.Drawing.Drawing2D.Matrix; $mx.RotateAt($ang*180/[Math]::PI+90,(New-Object System.Drawing.PointF 0,0)); $path.Transform($mx); $mx.Dispose()
  $mx2=New-Object System.Drawing.Drawing2D.Matrix; $mx2.Translate($px,$py); $path.Transform($mx2); $mx2.Dispose()
  $g.FillPath($br,$path); $path.Dispose()
}
$br.Dispose()
$br=New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#f4c430'))
$g.FillEllipse($br,960,280,40,40); $br.Dispose()
$g.Dispose(); $bmp.Save("$out\title_bg.png",[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "OK title_bg.png"

# 博物馆背景 1280x720
$bmp = New-Object System.Drawing.Bitmap 1280,720
$g = [System.Drawing.Graphics]::FromImage($bmp)
B $g 0 0 1280 720 '#1a1e30'
B $g 0 0 1280 480 '#242a44'
B $g 0 480 1280 240 '#3a2c1e'
for($i=0;$i -lt 20;$i++){ B $g ($i*64) 480 2 240 '#2a1c10' }
B $g 0 476 1280 6 '#8a5a2c'
# 射灯
for($i=0;$i -lt 4;$i++){
  $x=160+$i*320
  B $g $x 0 40 16 '#4a4f58'
  $br=New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(28,244,196,48))
  $pts=@((New-Object System.Drawing.Point ($x+20),16),(New-Object System.Drawing.Point ($x-80),480),(New-Object System.Drawing.Point ($x+120),480))
  $g.FillPolygon($br,$pts); $br.Dispose()
}
$f=New-Object System.Drawing.Font('Microsoft YaHei',16,[System.Drawing.FontStyle]::Bold)
$br=New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#f4c430'))
$g.DrawString('紫荆记忆博物馆 · 2027',$f,$br,440,60)
$br.Dispose(); $f.Dispose(); $g.Dispose()
$bmp.Save("$out\museum_bg.png",[System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
Write-Host "OK museum_bg.png"

Write-Host '全部资产生成完毕'
