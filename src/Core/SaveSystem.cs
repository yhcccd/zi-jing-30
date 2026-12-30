using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Hk30Game.Core
{
    /// <summary>存档系统：save.json（进度/照片/道具/旗标）</summary>
    public class SaveSystem
    {
        public string SaveDir { get; }
        public string SavePath => Path.Combine(SaveDir, "save.json");
        public string PhotoDir => Path.Combine(SaveDir, "photos");

        private class SaveData
        {
            public bool PrologueDone { get; set; }
            public bool Chapter1Completed { get; set; }
            public string GirlSpot { get; set; }
            public float PlaySeconds { get; set; }
            public List<string> Flags { get; set; } = new();
            public List<string> Items { get; set; } = new();
            public List<PhotoRecord> Photos { get; set; } = new();
        }

        public SaveSystem()
        {
            SaveDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Hk30Game");
            Directory.CreateDirectory(SaveDir);
            Directory.CreateDirectory(PhotoDir);
        }

        public bool HasSave() => File.Exists(SavePath);

        public void Save(GameState s)
        {
            var d = new SaveData
            {
                PrologueDone = s.PrologueDone,
                Chapter1Completed = s.Chapter1Completed,
                GirlSpot = s.GirlSpot,
                PlaySeconds = s.PlaySeconds,
                Flags = new List<string>(s.Flags),
                Items = new List<string>(s.Items),
                Photos = s.Photos
            };
            File.WriteAllText(SavePath, JsonSerializer.Serialize(d, new JsonSerializerOptions { WriteIndented = true }));
        }

        public bool TryLoad(GameState s)
        {
            if (!HasSave()) return false;
            try
            {
                var d = JsonSerializer.Deserialize<SaveData>(File.ReadAllText(SavePath));
                if (d == null) return false;
                s.Reset();
                s.PrologueDone = d.PrologueDone;
                s.Chapter1Completed = d.Chapter1Completed;
                s.GirlSpot = d.GirlSpot;
                s.PlaySeconds = d.PlaySeconds;
                s.SetFlags(d.Flags);
                foreach (var i in d.Items) s.Items.Add(i);
                foreach (var p in d.Photos) s.Photos.Add(p);
                return true;
            }
            catch { return false; }
        }
    }
}