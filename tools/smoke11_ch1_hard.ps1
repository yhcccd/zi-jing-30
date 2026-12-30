# Smoke test 11: Chapter1 hard/expanded run (barriers, press pass gate, spot2, aiming, timing) - ASCII only.
$ErrorActionPreference = 'Stop'
Get-Process Hk30Game -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 600
$saveDir = "$env:APPDATA\Hk30Game"
Remove-Item "$saveDir\autocmd.txt" -ErrorAction SilentlyContinue
Remove-Item "$saveDir\debug.log" -ErrorAction SilentlyContinue
$shots = 'C:\Users\HW\Desktop\youx\.screenshots'
New-Item -ItemType Directory -Force -Path $shots | Out-Null

# backup real save, then write a clean chapter1 start save (prologue done, camera owned)
$savePath = "$saveDir\save.json"
if (Test-Path $savePath) { Copy-Item $savePath "$saveDir\save_backup.json" -Force }
$json = '{"PrologueDone":true,"Chapter1Completed":false,"GirlSpot":null,"PlaySeconds":0,"Flags":[],"Items":["camera_old"],"Photos":[]}'
[System.IO.File]::WriteAllText($savePath, $json, (New-Object System.Text.UTF8Encoding($false)))

$exe = 'C:\Users\HW\Desktop\youx\publish\Hk30Game.exe'
Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe) | Out-Null
$gp = $null
for ($i = 0; $i -lt 30; $i++) { Start-Sleep -Milliseconds 500; $gp = Get-Process Hk30Game -ErrorAction SilentlyContinue; if ($gp) { break } }
if (-not $gp) { Write-Host 'FAIL no game process'; exit 1 }
$hwnd = [IntPtr]::Zero
for ($i = 0; $i -lt 30; $i++) { Start-Sleep -Milliseconds 300; $gp.Refresh(); $hwnd = $gp.MainWindowHandle; if ($hwnd -ne [IntPtr]::Zero) { break } }
Write-Host "GAME pid=$($gp.Id) hwnd=$hwnd"
Start-Sleep -Seconds 3

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class K11 {
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int n);
  [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RECT r);
  [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y);
  [DllImport("user32.dll")] public static extern void mouse_event(uint f, int x, int y, uint d, IntPtr e);
  [DllImport("user32.dll")] public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, IntPtr extra);
  [StructLayout(LayoutKind.Sequential)] public struct RECT { public int L,T,R,B; }
  public const uint KEYUP = 0x0002;
  public static void ClickCenter(IntPtr h){
    RECT r; GetWindowRect(h, out r);
    int cx=(r.L+r.R)/2, cy=(r.T+r.B)/2;
    SetCursorPos(cx,cy); System.Threading.Thread.Sleep(100);
    mouse_event(0x0002,0,0,0,IntPtr.Zero);
    System.Threading.Thread.Sleep(60);
    mouse_event(0x0004,0,0,0,IntPtr.Zero);
  }
  public static void Tap(byte vk, int holdMs=150){
    keybd_event(vk, 0, 0, IntPtr.Zero);
    System.Threading.Thread.Sleep(holdMs);
    keybd_event(vk, 0, KEYUP, IntPtr.Zero);
  }
  public static void Hold(byte vk, int ms){
    keybd_event(vk, 0, 0, IntPtr.Zero);
    System.Threading.Thread.Sleep(ms);
    keybd_event(vk, 0, KEYUP, IntPtr.Zero);
  }
}
"@
[K11]::ShowWindow($hwnd, 9) | Out-Null
[K11]::SetForegroundWindow($hwnd) | Out-Null
[K11]::ClickCenter($hwnd)
Start-Sleep -Milliseconds 700

function Shot($name){ [K11]::Tap(0x7B,160); Start-Sleep -Milliseconds 700; Copy-Item "$saveDir\shot.png" "$shots\$name.png" -Force; Write-Host "SHOT $name" }

# Title -> 继续游戏 -> Chapter1 (poll debug.log until the chapter scene is active)
[K11]::Tap(0x28, 150); Start-Sleep -Milliseconds 500
[K11]::Tap(0x0D, 180)
$entered = $false
for ($i = 0; $i -lt 12; $i++) {
  Start-Sleep -Milliseconds 800
  if ((Test-Path "$saveDir\debug.log") -and (Select-String -Path "$saveDir\debug.log" -Pattern 'scene=Chapter1997Scene' -Quiet)) { $entered = $true; break }
  if ((Test-Path "$saveDir\debug.log") -and -not (Select-String -Path "$saveDir\debug.log" -Pattern 'scene=TitleScene' -Quiet)) { $entered = $true; break }
  if ($i -eq 5 -or $i -eq 9) { [K11]::Tap(0x0D, 200) }
}
Write-Host "ENTERED_CHAPTER=$entered"
Start-Sleep -Milliseconds 1200

# (1) near lane, right past barrier B1 (x1150), stop around x~1207
[K11]::Hold(0x28, 400); Start-Sleep -Milliseconds 250
[K11]::Hold(0x27, 4900); Start-Sleep -Milliseconds 350
Shot 'H1_past_barrier1'

# (2) up to far lane, run right to grandfather (x~2081), step down a bit to align depth
[K11]::Hold(0x26, 1200); Start-Sleep -Milliseconds 250
[K11]::Hold(0x27, 3800); Start-Sleep -Milliseconds 300
[K11]::Hold(0x28, 220); Start-Sleep -Milliseconds 300
Shot 'H2_grandfather_prompt'

# (3) talk to grandfather -> press pass. Typewriter 28cps: wait ~2s per line before next E.
[K11]::Tap(0x45, 180); Start-Sleep -Milliseconds 1000
Shot 'H3_pass_dialogue'
Start-Sleep -Milliseconds 1400
[K11]::Tap(0x45, 180); Start-Sleep -Milliseconds 2000
[K11]::Tap(0x45, 180); Start-Sleep -Milliseconds 2400
[K11]::Tap(0x45, 180); Start-Sleep -Milliseconds 900

# (4) up to far lane, right to locked gate (blocked at x~2640)
[K11]::Hold(0x26, 350); Start-Sleep -Milliseconds 200
[K11]::Hold(0x27, 3000); Start-Sleep -Milliseconds 400
Shot 'H4_gate_locked'

# (5) E with press pass -> unlock
[K11]::Tap(0x45, 160); Start-Sleep -Milliseconds 700
Shot 'H5_gate_unlocked'

# (6) down to near lane, right to spot2 (x~3300)
[K11]::Hold(0x28, 350); Start-Sleep -Milliseconds 250
[K11]::Hold(0x27, 2700); Start-Sleep -Milliseconds 400
Shot 'H6_spot_prompt'

# (7) enter spot -> aiming (30s countdown, drifting crosshair)
[K11]::Tap(0x45, 160); Start-Sleep -Milliseconds 900
Shot 'H7_aiming'

# (8) F3 fast-forward countdown -> timing bar
[K11]::Tap(0x72, 150); Start-Sleep -Milliseconds 2600
Shot 'H8_timing'

# (9) press shutter somewhere in the timing bar -> result / cutscene
[K11]::Tap(0x45, 150); Start-Sleep -Milliseconds 500
Shot 'H9_result'

Stop-Process -Name Hk30Game -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2
# restore original save
if (Test-Path "$saveDir\save_backup.json") { Move-Item "$saveDir\save_backup.json" $savePath -Force }
Write-Host '--- debug.log tail ---'
Get-Content "$saveDir\debug.log" -Tail 10
Write-Host 'SMOKE11 DONE'
