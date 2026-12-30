﻿﻿﻿# 真实按键冒烟：用 SendInput 注入真实键盘事件（强制走 Keyboard.GetState 路径），不写 autocmd.txt
# 目的：验证用户物理键盘按下 E/Enter 是否真的能被游戏接收。
$ErrorActionPreference = 'Stop'
Get-Process Hk30Game -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 600
$saveDir = "$env:APPDATA\Hk30Game"
Remove-Item "$saveDir\autocmd.txt" -ErrorAction SilentlyContinue   # 关键：禁用注入路径，逼真实键盘
$shots = 'C:\Users\HW\Desktop\youx\.screenshots'
New-Item -ItemType Directory -Force -Path $shots | Out-Null

Remove-Item "$saveDir\debug.log" -ErrorAction SilentlyContinue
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
  // 真实按键注入：按下→保持→抬起。保持足够长时间让游戏多帧捕获到边沿。
  public static void Tap(byte vk, int holdMs=140){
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
[K]::ShowWindow($hwnd, 9) | Out-Null   # SW_RESTORE
[K]::SetForegroundWindow($hwnd) | Out-Null
[K]::ClickCenter($hwnd)               # 点击窗口中心确保获得键盘焦点
Start-Sleep -Milliseconds 700

# 标题 → 回车开始（真实 Enter 0x0D）
[K]::Tap(0x0D, 180); Start-Sleep -Seconds 2
# 序章对话 → 连按真实 E 推进（0x45='E'）
1..8 | ForEach-Object { [K]::Tap(0x45, 140); Start-Sleep -Milliseconds 600 }
# F1 调试跳关到第1关（0x70=F1）
[K]::Tap(0x70, 180); Start-Sleep -Seconds 2.5
[K]::Hold(0x27, 2200) | Out-Null; Start-Sleep -Milliseconds 300   # 真实 Right 走路
Start-Sleep -Seconds 1
# F12 截图（0x7B=F12）
[K]::Tap(0x7B, 180); Start-Sleep -Milliseconds 800
Copy-Item "$saveDir\shot.png" "$shots\R0_realkeys.png" -Force

Stop-Process -Name Hk30Game -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2
Write-Host '--- debug.log tail ---'
Get-Content "$saveDir\debug.log" -Tail 25
Write-Host 'SMOKE6 DONE'
