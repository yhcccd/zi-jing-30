# Smoke test 8: 4-dir street map depth lanes (far/mid/near), depth-gated interaction, spot entry. ASCII-only for PS5.
$ErrorActionPreference = 'Stop'
Get-Process Hk30Game -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 600
$saveDir = "$env:APPDATA\Hk30Game"
Remove-Item "$saveDir\autocmd.txt" -ErrorAction SilentlyContinue
Remove-Item "$saveDir\debug.log" -ErrorAction SilentlyContinue
$shots = 'C:\Users\HW\Desktop\youx\.screenshots'
New-Item -ItemType Directory -Force -Path $shots | Out-Null

$exe = 'C:\Users\HW\Desktop\youx\publish\Hk30Game.exe'
Start-Process -FilePath $exe -WorkingDirectory (Split-Path $exe) | Out-Null
$gp = $null
for ($i = 0; $i -lt 30; $i++) {
  Start-Sleep -Milliseconds 500
  $gp = Get-Process Hk30Game -ErrorAction SilentlyContinue
  if ($gp) { break }
}
if (-not $gp) { Write-Host 'FAIL no game process'; exit 1 }
$hwnd = [IntPtr]::Zero
for ($i = 0; $i -lt 30; $i++) {
  Start-Sleep -Milliseconds 300
  $gp.Refresh()
  $hwnd = $gp.MainWindowHandle
  if ($hwnd -ne [IntPtr]::Zero) { break }
}
Write-Host "GAME pid=$($gp.Id) hwnd=$hwnd"
Start-Sleep -Seconds 3

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class K2 {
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
[K2]::ShowWindow($hwnd, 9) | Out-Null
[K2]::SetForegroundWindow($hwnd) | Out-Null
[K2]::ClickCenter($hwnd)
Start-Sleep -Milliseconds 700

function Shot($name){ [K2]::Tap(0x7B,160); Start-Sleep -Milliseconds 700; Copy-Item "$saveDir\shot.png" "$shots\$name.png" -Force; Write-Host "SHOT $name" }

Shot 'T0_title'

# Title -> Down to "继续游戏" (save has PrologueDone) -> Enter -> Chapter1 directly
[K2]::Tap(0x28, 150); Start-Sleep -Milliseconds 400
[K2]::Tap(0x0D, 180); Start-Sleep -Seconds 3

# (1) Walk right on the MID lane (footY=660) to the newsstand; depth gap 38>30 -> no prompt
[K2]::Hold(0x27, 1200); Start-Sleep -Milliseconds 500   # Right
Shot 'D0_mid_no_prompt'

# (2) Press Up toward the shopfront (far lane): blocked by newsstand footprint, prompt should appear
[K2]::Hold(0x26, 900); Start-Sleep -Milliseconds 400    # Up
Shot 'D1_far_newsstand_prompt'

# (3) Press Down to the road (near lane): prompt gone, sprite larger (perspective)
[K2]::Hold(0x28, 900); Start-Sleep -Milliseconds 400    # Down
Shot 'D2_near_no_prompt'

# (4) Walk right on the near lane to the plaza spot (x~1700)
[K2]::Hold(0x27, 5800); Start-Sleep -Milliseconds 500   # Right
Shot 'D3_near_spot_prompt'

# (5) E to enter the shot spot: viewfinder should appear
[K2]::Tap(0x45, 160); Start-Sleep -Milliseconds 1000
Shot 'D4_spot_enter'

Stop-Process -Name Hk30Game -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2
Write-Host '--- debug.log tail ---'
Get-Content "$saveDir\debug.log" -Tail 12
Write-Host 'SMOKE8 DONE'
