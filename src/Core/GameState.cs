using System.Collections.Generic;

namespace Hk30Game.Core
{
    /// <summary>照片记录 = 记忆碎片</summary>
    public class PhotoRecord
    {
        public string Id { get; set; }
        public string Rating { get; set; }      // 完美 / 普通 / 错过
        public string Caption { get; set; }
        public string SpotId { get; set; }
        public string ImageFile { get; set; }   // 相对存档目录的照片文件名
        public string Time { get; set; }
    }

    /// <summary>全局游戏状态：旗标/道具/照片/进度</summary>
    public class GameState
    {
        public HashSet<string> Flags { get; } = new();
        public List<string> Items { get; } = new();
        public List<PhotoRecord> Photos { get; } = new();
        public bool PrologueDone { get; set; }
        public bool Chapter1Completed { get; set; }
        public string GirlSpot { get; set; }
        public float PlaySeconds { get; set; }

        public bool HasFlag(string f) => Flags.Contains(f);
        public void SetFlag(string f) => Flags.Add(f);
        public void SetFlags(IEnumerable<string> fs) { if (fs != null) foreach (var f in fs) Flags.Add(f); }

        public void Reset()
        {
            Flags.Clear(); Items.Clear(); Photos.Clear();
            PrologueDone = false; Chapter1Completed = false; GirlSpot = null; PlaySeconds = 0;
        }
    }
}