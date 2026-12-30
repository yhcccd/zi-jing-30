# 真实按键冒烟：验证上下左右四向移动（↑跳 / ↓蹲 / ←→走）
$ErrorActionPreference = 'Stop'
Get-Process Hk30Game -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 600
$saveDir = "$env:APPDATA\Hk30Game"
Remove-Item "$saveDir\autocmd.txt" -ErrorAction SilentlyContinue
Remove-Item "$saveDir\debug.log" -ErrorAction SilentlyContinue
$shots = 'C:\Users\HW\Desktop\youx\.screenshots'
New-Item -ItemType Directory -Force -Path $shots | Out-Null

$bat = Start-Process -FilePath 'C:\Users\HW\Desktop\youx\启动游戏.bat' -PassThru
Start-Sleep -Seconds 6
$gp = Get-Process Hk30Game -ErrorAction SilentlyContinue
if (-not $gp) { Write-Host 'FAIL no game process'; exit 1 }
$hwnd = $gp.MainWindowHandle
Write-Host "GAME pid=$($gp.Id) hwnd=$hwnd"

Add-Type @"
using System;
using System.Runtime.InteropServices;
public class K {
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
[K]::ShowWindow($hwnd, 9) | Out-Null
[K]::SetForegroundWindow($hwnd) | Out-Null
[K]::ClickCenter($hwnd)
Start-Sleep -Milliseconds 700

function Shot($name){ [K]::Tap(0x7B,160); Start-Sleep -Milliseconds 700; Copy-Item "$saveDir\shot.png" "$shots\$name.png" -Force; Write-Host "SHOT $name" }

# 标题→序章→第1关
[K]::Tap(0x0D, 180); Start-Sleep -Seconds 2
1..6 | ForEach-Object { [K]::Tap(0x45, 140); Start-Sleep -Milliseconds 500 }
[K]::Tap(0x70, 180); Start-Sleep -Seconds 2.5   # F1 跳关

# 走到场景中段
[K]::Hold(0x27, 1800); Start-Sleep -Milliseconds 400   # Right
Shot 'M0_idle'

# ↑ 跳跃：按下后在上升段截图
[K]::Tap(0x26, 160); Start-Sleep -Milliseconds 260      # Up
Shot 'M1_jump_up'
Start-Sleep -Milliseconds 1400   # 等落地

# ↓ 下蹲：按住期间截图（Hold会阻塞到抬起才返回，故分步：按下→截→抬起）
[K]::keybd_event(0x28,0,0,[IntPtr]::Zero)   # 按下↓
Start-Sleep -Milliseconds 600
Shot 'M2_crouch_down'
Start-Sleep -Milliseconds 1200
[K]::keybd_event(0x28,0,2,[IntPtr]::Zero)   # 抬起↓

# 向左走
[K]::Hold(0x25, 1800); Start-Sleep -Milliseconds 300   # Left
Shot 'M3_walk_left'

Stop-Process -Name Hk30Game -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2
Write-Host '--- debug.log tail ---'
Get-Content "$saveDir\debug.log" -Tail 15
Write-Host 'SMOKE7 DONE'
