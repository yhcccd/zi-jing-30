# Smoke test 10: inventory/album panel with pixel font. ASCII-only for PS5.
$ErrorActionPreference = 'Stop'
Get-Process Hk30Game -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 600
$saveDir = "$env:APPDATA\Hk30Game"
Remove-Item "$saveDir\autocmd.txt" -ErrorAction SilentlyContinue
Remove-Item "$saveDir\debug.log" -ErrorAction SilentlyContinue
$shots = 'C:\Users\HW\Desktop\youx\.screenshots'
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
public class K10 {
  [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
  [DllImport("user32.dll")] public static extern bool ShowWindow(IntPtr h, int n);
  [DllImport("user32.dll")] public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, IntPtr extra);
  public const uint KEYUP = 0x0002;
  public static void Tap(byte vk, int holdMs=150){
    keybd_event(vk, 0, 0, IntPtr.Zero);
    System.Threading.Thread.Sleep(holdMs);
    keybd_event(vk, 0, KEYUP, IntPtr.Zero);
  }
}
"@
[K10]::ShowWindow($hwnd, 9) | Out-Null
[K10]::SetForegroundWindow($hwnd) | Out-Null
Start-Sleep -Milliseconds 500
function Shot($name){ [K10]::Tap(0x7B,160); Start-Sleep -Milliseconds 700; Copy-Item "$saveDir\shot.png" "$shots\$name.png" -Force; Write-Host "SHOT $name" }

[K10]::Tap(0x28, 150); Start-Sleep -Milliseconds 400
[K10]::Tap(0x0D, 180); Start-Sleep -Seconds 3
[K10]::Tap(0x49, 160); Start-Sleep -Milliseconds 900
Shot 'U4_inventory'
Stop-Process -Name Hk30Game -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 1
Write-Host 'SMOKE10 DONE'
