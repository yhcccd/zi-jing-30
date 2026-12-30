# 补充验证：相册标签页 / H提示 / 存档反馈（利用已有存档继续）
$ErrorActionPreference = 'Stop'
$env:DOTNET_ROOT='C:\Users\HW\.dotnet'
$env:PATH="C:\Users\HW\.dotnet;$env:PATH"
Get-Process Hk30Game -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 600
$shots = 'C:\Users\HW\Desktop\youx\.screenshots'
$saveDir = "$env:APPDATA\Hk30Game"
Remove-Item "$saveDir\shot.png" -ErrorAction SilentlyContinue
$proc = Start-Process 'C:\Users\HW\Desktop\youx\src\bin\Debug\net8.0\Hk30Game.exe' -PassThru
Start-Sleep -Seconds 5
function Cmd($s) { Set-Content -Path "$saveDir\autocmd.txt" -Value $s -Encoding ASCII }
function Tap($k) { Cmd "tap $k"; Start-Sleep -Milliseconds 400 }
function Shot($name) { Cmd 'tap F12'; Start-Sleep -Milliseconds 500; Copy-Item "$saveDir\shot.png" "$shots\$name.png" -Force; Write-Host "SHOT $name" }

Tap 'Down'; Tap 'Enter'      # 继续游戏 → 第1关
Start-Sleep -Seconds 2.5
Shot 'A0_continue'
Tap 'I'; Start-Sleep -Milliseconds 300
Tap 'Down'                    # 切到相册标签
Start-Sleep -Milliseconds 300
Shot 'A1_album'
Tap 'I'
Tap 'H'; Start-Sleep -Milliseconds 300
Shot 'A2_hint'
Tap 'Escape'; Start-Sleep -Milliseconds 300
Tap 'Down'; Tap 'Enter'       # 存档
Start-Sleep -Milliseconds 400
Shot 'A3_savetoast'
Tap 'Up'; Tap 'E'             # 继续游戏
Tap 'Escape'; 1..4 | ForEach-Object { Tap 'Down' }; Tap 'Enter'
Start-Sleep -Seconds 1.5
if ($proc.HasExited) { Write-Host 'EXIT OK' } else { Stop-Process -Id $proc.Id -Force; Write-Host 'FORCED' }