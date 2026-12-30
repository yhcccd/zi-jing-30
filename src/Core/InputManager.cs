using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace Hk30Game.Core
{
    /// <summary>
    /// 输入管理：键盘+鼠标，支持"本帧刚按下"检测。
    /// 物理键兜底：除 MonoGame 的 Keyboard.GetState()（依赖窗口键盘焦点）外，
    /// 额外用 Win32 GetAsyncKeyState 读取全局物理键状态，确保窗口未获得焦点时
    /// （如 bat 启动后焦点未切过来）玩家按 E/方向键 仍有响应。
    /// 隐藏自动化调试接口：轮询 %APPDATA%/Hk30Game/autocmd.txt
    /// 命令格式：tap &lt;Key&gt; / hold &lt;Key&gt; &lt;毫秒&gt;（用于冒烟测试，不影响正常游玩）
    /// </summary>
    public class InputManager
    {
        [DllImport("user32.dll")] private static extern short GetAsyncKeyState(int vKey);

        private KeyboardState _cur, _prev;
        private MouseState _mcur, _mprev;
        private readonly Dictionary<Keys, DateTime> _virtual = new();
        private readonly List<Keys> _taps = new();   // tap=单帧按下事件，消费一次即清除
        private static readonly Keys[] AllKeys = (Keys[])Enum.GetValues(typeof(Keys));
        private DateTime _lastPoll;

        public Point MousePos => new Point(_mcur.X, _mcur.Y);
        public bool MouseLeftPressed => _mcur.LeftButton == ButtonState.Pressed && _mprev.LeftButton == ButtonState.Released;

        private void PollAutomation()
        {
            if ((DateTime.Now - _lastPoll).TotalMilliseconds < 60) return;
            _lastPoll = DateTime.Now;
            var path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Hk30Game", "autocmd.txt");
            if (!File.Exists(path)) return;
            string[] lines;
            try { lines = File.ReadAllLines(path); File.Delete(path); }
            catch { return; }
            foreach (var line in lines)
            {
                var parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 2) continue;
                if (!Enum.TryParse<Keys>(parts[1], true, out var k)) continue;
                if (parts[0] == "tap") _taps.Add(k);
                else if (parts[0] == "hold" && parts.Length > 2 && int.TryParse(parts[2], out var ms))
                    _virtual[k] = DateTime.Now.AddMilliseconds(ms);
            }
        }

        public void Update()
        {
            PollAutomation();
            _prev = _cur;
            _mprev = _mcur;
            var kb = Keyboard.GetState();
            var raw = kb.GetPressedKeys();
            var down = new List<Keys>(raw);
            // 兜底：全局物理键状态（不依赖窗口焦点）。MonoGame DesktopGL 在窗口
            // 未获键盘焦点时 Keyboard.GetState() 会返回空，导致玩家按键无响应
            // （表现：鼠标能点菜单进游戏，但按 E/方向键没反应）。
            foreach (var k in AllKeys)
            {
                if ((GetAsyncKeyState((int)k) & 0x8000) != 0 && !down.Contains(k))
                    down.Add(k);
            }
            var expired = new List<Keys>();
            foreach (var kv in _virtual)
            {
                if (kv.Value > DateTime.Now) down.Add(kv.Key);
                else expired.Add(kv.Key);
            }
            foreach (var k in expired) _virtual.Remove(k);
            down.AddRange(_taps);
            _taps.Clear();
            _cur = new KeyboardState(down.ToArray());
            _mcur = Mouse.GetState();
        }

        public bool IsDown(Keys k) => _cur.IsKeyDown(k);
        public bool Pressed(Keys k) => _cur.IsKeyDown(k) && _prev.IsKeyUp(k);
        public bool AnyPressed(params Keys[] keys)
        {
            foreach (var k in keys) if (Pressed(k)) return true;
            return false;
        }
        public bool ConfirmPressed() => AnyPressed(Keys.E, Keys.Enter, Keys.Space);
        public bool Left => IsDown(Keys.Left) || IsDown(Keys.A);
        public bool Right => IsDown(Keys.Right) || IsDown(Keys.D);
        public bool Up => IsDown(Keys.Up) || IsDown(Keys.W);
        public bool Down => IsDown(Keys.Down) || IsDown(Keys.S);
    }
}