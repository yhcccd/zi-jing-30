# 冒烟测试v3：游戏内自动化调试接口（autocmd.txt）驱动完整核心循环
$ErrorActionPreference = 'Stop'
$env:DOTNET_ROOT='C:\Users\HW\.dotnet'
$env:PATH="C:\Users\HW\.dotnet;$env:PATH"
Get-Process Hk30Game -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 600
$shots = 'C:\Users\HW\Desktop\youx\.screenshots'
New-Item -ItemType Directory -Force -Path $shots | Out-Null
$saveDir = "$env:APPDATA\Hk30Game"
New-Item -ItemType Directory -Force -Path $saveDir | Out-Null
if (Test-Path "$saveDir\save.json") { Remove-Item "$saveDir\save.json" -Force }
if (Test-Path "$saveDir\photos") { Remove-Item "$saveDir\photos" -Recurse -Force }
Remove-Item "$saveDir\shot.png" -ErrorAction SilentlyContinue
Remove-Item "$saveDir\autocmd.txt" -ErrorAction SilentlyContinue
Remove-Item "$saveDir\debug.log" -ErrorAction SilentlyContinue

$exe = 'C:\Users\HW\Desktop\youx\src\bin\Debug\net8.0\Hk30Game.exe'
$proc = Start-Process $exe -PassThru
Start-Sleep -Seconds 5

function Cmd($s) { Set-Content -Path "$saveDir\autocmd.txt" -Value $s -Encoding ASCII }
function Tap($k) { Cmd "tap $k"; Start-Sleep -Milliseconds 400 }
function Hold($k, $ms) { Cmd "hold $k $ms"; Start-Sleep -Milliseconds ($ms + 200) }
function Shot($name) {
  Cmd 'tap F12'
  Start-Sleep -Milliseconds 500
  if (Test-Path "$saveDir\shot.png") { Copy-Item "$saveDir\shot.png" "$shots\$name.png" -Force; Write-Host "SHOT $name" }
  else { Write-Host "SHOT MISSING $name" }
}

Shot '01_title'
Tap 'Enter'; Start-Sleep -Seconds 2
Shot '02_prologue'
1..6 | ForEach-Object { Tap 'E' }
Start-Sleep -Milliseconds 500
Shot '03_prologue_free'
Hold 'D' 3200
Shot '04_pedestal'
Tap 'E'; Start-Sleep -Milliseconds 400; Tap 'E'; Start-Sleep -Milliseconds 300; Tap 'E'
Start-Sleep -Seconds 3
Shot '05_chapter1'
Hold 'D' 6200
Shot '06_girl'
Tap 'E'; Start-Sleep -Milliseconds 400
Tap 'E'; Tap 'E'; Start-Sleep -Milliseconds 400
Tap 'E'; Tap 'E'; Start-Sleep -Milliseconds 400
Tap 'E'; Tap 'E'
Start-Sleep -Milliseconds 500
Shot '07_girl_helped'
Hold 'D' 850
Tap 'E'; Start-Sleep -Seconds 1
Shot '08_viewfinder'
Hold 'Left' 500
Hold 'Down' 350
Shot '09_aimed'
Tap 'F3'
Start-Sleep -Milliseconds 2000
Shot '10_timing'
Start-Sleep -Milliseconds 300
Tap 'E'
Start-Sleep -Milliseconds 900
Shot '11_shutter'
Tap 'E'
Start-Sleep -Milliseconds 1200
Shot '12_cutscene'
Tap 'E'
Start-Sleep -Seconds 2
Shot '13_title_completed'

Write-Host '--- save.json ---'
if (Test-Path "$saveDir\save.json") { Get-Content "$saveDir\save.json" -Raw } else { Write-Host 'NO SAVE!' }
Write-Host '--- photos ---'
Get-ChildItem "$saveDir\photos" -ErrorAction SilentlyContinue | Select-Object Name,Length

Tap 'Down'; Tap 'Enter'
Start-Sleep -Seconds 2.5
Shot '14_continue'
Tap 'I'; Start-Sleep -Milliseconds 600
Shot '15_album'
Tap 'I'
Tap 'Escape'; Start-Sleep -Milliseconds 500
Shot '16_pause'
Tap 'E'
Tap 'Escape'; 1..4 | ForEach-Object { Tap 'Down' }; Tap 'Enter'
Start-Sleep -Seconds 1.5
if ($proc.HasExited) { Write-Host 'GAME EXITED OK' } else { Write-Host 'GAME STILL RUNNING'; Stop-Process -Id $proc.Id -Force }
Write-Host 'SMOKE DONE'