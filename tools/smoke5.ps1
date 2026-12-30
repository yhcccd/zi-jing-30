# 验证：启动bat直连publish exe + 新像素小人走路动画截图
$ErrorActionPreference = 'Stop'
Get-Process Hk30Game -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 600
$shots = 'C:\Users\HW\Desktop\youx\.screenshots'
New-Item -ItemType Directory -Force -Path $shots | Out-Null
$saveDir = "$env:APPDATA\Hk30Game"
Remove-Item "$saveDir\shot.png" -ErrorAction SilentlyContinue
Remove-Item "$saveDir\autocmd.txt" -ErrorAction SilentlyContinue

# 1) 通过启动bat拉起游戏（验证双击bat路径）
$bat = Start-Process -FilePath 'C:\Users\HW\Desktop\youx\启动游戏.bat' -PassThru
Start-Sleep -Seconds 6
$gp = Get-Process Hk30Game -ErrorAction SilentlyContinue
if (-not $gp) { Write-Host 'FAIL bat did not launch game'; exit 1 }
Write-Host "BAT LAUNCH OK pid=$($gp.Id)"

function Cmd($s) { Set-Content -Path "$saveDir\autocmd.txt" -Value $s -Encoding ASCII }
function Tap($k) { Cmd "tap $k"; Start-Sleep -Milliseconds 400 }
function Shot($name) { Cmd 'tap F12'; Start-Sleep -Milliseconds 600; Copy-Item "$saveDir\shot.png" "$shots\$name.png" -Force; Write-Host "SHOT $name" }

Tap 'Enter'                  # 开始游戏（新档）
Start-Sleep -Seconds 2
1..6 | ForEach-Object { Tap 'E' }   # 关闭序章对话
Tap 'F1'                     # 调试跳关 → 第1关1997
Start-Sleep -Seconds 2.5
Shot 'B0_chapter_idle'
Cmd 'hold Right 2200'; Start-Sleep -Milliseconds 1000
Shot 'B1_walk_right'         # 走路中截帧
Start-Sleep -Milliseconds 1400
Shot 'B2_idle_after'
Cmd 'hold Left 1600'; Start-Sleep -Milliseconds 800
Shot 'B3_walk_left'          # 反向翻转
Start-Sleep -Milliseconds 1000

Stop-Process -Name Hk30Game -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2
if ($bat.HasExited) { Write-Host "BAT EXIT OK code=$($bat.ExitCode)" } else { Write-Host 'BAT STILL RUNNING'; Stop-Process -Id $bat.Id -Force }
Write-Host 'SMOKE5 DONE'
