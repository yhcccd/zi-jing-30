# Smoke test 9: font/UI compatibility check (dialogue, pause menu, inventory) after pixel-font swap. ASCII-only for PS5.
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
for ($i = 0; $i -lt 30; $i++) { Start-Sleep -Milliseconds 500; $gp = Get-Process Hk30Game -ErrorAction SilentlyContinue; if ($gp) { break } }
if (-not $gp) { Write-Host 'FAIL no game process'; exit 1 }
$hwnd = [IntPtr]::Zero
for ($i = 0; $i -lt 30; $i++) { Start-Sleep -Milliseconds 300; $gp.Refresh(); $hwnd = $gp.MainWindowHandle; if ($hwnd -ne [IntPtr]::Zero) { break } }
Write-Host "GAME pid=$($gp.Id) hwnd=$hwnd"
Start-Sleep -Seconds 3

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class K9 {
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
[K9]::ShowWindow($hwnd, 9) | Out-Null
[K9]::SetForegroundWindow($hwnd) | Out-Null
[K9]::ClickCenter($hwnd)
Start-Sleep -Milliseconds 700

function Shot($name){ [K9]::Tap(0x7B,160); Start-Sleep -Milliseconds 700; Copy-Item "$saveDir\shot.png" "$shots\$name.png" -Force; Write-Host "SHOT $name" }

# Title -> continue -> Chapter1
[K9]::Tap(0x28, 150); Start-Sleep -Milliseconds 400
[K9]::Tap(0x0D, 180); Start-Sleep -Seconds 3

# walk right to the newsstand vendor (x~480), then Up to the far lane (footY 610..624)
[K9]::Hold(0x27, 1700); Start-Sleep -Milliseconds 400
[K9]::Hold(0x26, 500); Start-Sleep -Milliseconds 400
# talk (E) -> dialogue box
[K9]::Tap(0x45, 160); Start-Sleep -Milliseconds 900
Shot 'U1_dialogue'
[K9]::Tap(0x45, 160); Start-Sleep -Milliseconds 500
[K9]::Tap(0x45, 160); Start-Sleep -Milliseconds 500
[K9]::Tap(0x45, 160); Start-Sleep -Milliseconds 700
Shot 'U2_after_dialogue'

# pause menu
[K9]::Tap(0x1B, 160); Start-Sleep -Milliseconds 800
Shot 'U3_pause'
[K9]::Tap(0x1B, 160); Start-Sleep -Milliseconds 600

# inventory / album
[K9]::Tap(0x49, 160); Start-Sleep -Milliseconds 800
Shot 'U4_inventory'
[K9]::Tap(0x49, 160); Start-Sleep -Milliseconds 500

Stop-Process -Name Hk30Game -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2
Write-Host '--- debug.log tail ---'
Get-Content "$saveDir\debug.log" -Tail 10
Write-Host 'SMOKE9 DONE'
