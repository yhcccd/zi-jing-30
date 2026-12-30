using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Hk30Game.Core
{
    // ---------- 数据POCO（碰撞/互动盒独立定义，与sprite尺寸解耦） ----------
    public class RectDef { public int X { get; set; } public int Y { get; set; } public int W { get; set; } public int H { get; set; } }
    public class NpcDef
    {
        public string Id { get; set; } public string Name { get; set; }
        public int X { get; set; } public string Sprite { get; set; }
        public string Dialogue { get; set; } public int W { get; set; } = 48; public int H { get; set; } = 64;
        /// <summary>脚底 Y（街道纵深）：空=默认站在地平线 GroundY，且不参与纵深互动判定</summary>
        public int? FootY { get; set; }
    }
    public class InteractDef
    {
        public string Id { get; set; } public string Type { get; set; }
        public int X { get; set; } public int Y { get; set; } public int W { get; set; } public int H { get; set; }
        public string Sprite { get; set; } public string Dialogue { get; set; }
        public string Item { get; set; } public string Prompt { get; set; }
    }
    public class CollectDef
    {
        public string Id { get; set; } public string Item { get; set; }
        public int X { get; set; } public int Y { get; set; } public string Sprite { get; set; } public string Dialogue { get; set; }
        /// <summary>可选：拾取物所在纵深（脚底 Y）；空=只看横向距离</summary>
        public int? FootY { get; set; }
    }
    public class SpotDef
    {
        public string Id { get; set; } public string Name { get; set; }
        public int X { get; set; } public float Quality { get; set; }
        /// <summary>机位在街道上的纵深位置（脚底 Y）</summary>
        public int? FootY { get; set; }
    }
    public class CrowdDef { public int X { get; set; } public string Sprite { get; set; } public int? FootY { get; set; } }
    /// <summary>路障（铁马）：既有碰撞体积也会被绘制，用于制造纵深绕行</summary>
    public class ObstacleDef { public int X { get; set; } public int Y { get; set; } public int W { get; set; } public int H { get; set; } }
    public class ChapterDef
    {
        public string Id { get; set; } public string Name { get; set; }
        public int Width { get; set; } public int GroundY { get; set; }
        public string Role { get; set; } public string RoleTitle { get; set; }
        public List<NpcDef> Npcs { get; set; } = new();
        public List<InteractDef> Interactables { get; set; } = new();
        public List<CollectDef> Collectibles { get; set; } = new();
        public List<SpotDef> Spots { get; set; } = new();
        public List<RectDef> Colliders { get; set; } = new();
        public List<ObstacleDef> Obstacles { get; set; } = new();
        public List<CrowdDef> Crowd { get; set; } = new();
    }
    public class ChaptersData { public List<ChapterDef> Chapters { get; set; } = new(); }

    public class DialogueOption
    {
        public string Text { get; set; } public string Next { get; set; }
        public List<string> Flags { get; set; } public string Action { get; set; }
    }
    public class DialogueNode
    {
        public string Speaker { get; set; } public string Text { get; set; }
        public string Next { get; set; } public string Action { get; set; }
        public List<string> Flags { get; set; }
        public List<DialogueOption> Options { get; set; }
    }
    public class DialoguesData { public Dictionary<string, DialogueNode> Nodes { get; set; } = new(); }

    public class FactEntry { public string Date { get; set; } public string Event { get; set; } public string Source { get; set; } }
    public class CutsceneDef { public string Title { get; set; } public List<string> Lines { get; set; } = new(); public string Caption { get; set; } }
    public class FactsData
    {
        public CutsceneDef Cutscene1 { get; set; }
        public List<FactEntry> Timeline { get; set; } = new();
    }

    public class AnchorDef
    {
        public string NpcId { get; set; } public string MeetDialogue { get; set; }
        public string AfterDialogue { get; set; } public List<string> SpotFlags { get; set; } = new();
    }
    public class AnchorsData { public AnchorDef Girl { get; set; } }

    public class PhotoWeights { public float Position { get; set; } = 0.3f; public float Align { get; set; } = 0.3f; public float Timing { get; set; } = 0.4f; }
    public class PhotosData
    {
        public float PerfectThreshold { get; set; } = 0.82f;
        public float NormalThreshold { get; set; } = 0.5f;
        public PhotoWeights Weights { get; set; } = new();
        public string Caption { get; set; } = "这一刻，游子归家。";
    }

    /// <summary>数据仓库：加载 Data/*.json</summary>
    public class DataStore
    {
        public ChaptersData Chapters { get; private set; } = new();
        public DialoguesData Dialogues { get; private set; } = new();
        public FactsData Facts { get; private set; } = new();
        public AnchorsData Anchors { get; private set; } = new();
        public PhotosData Photos { get; private set; } = new();

        private static readonly JsonSerializerOptions Opt = new() { PropertyNameCaseInsensitive = true };

        public void LoadAll(string dir)
        {
            Chapters = Load<ChaptersData>(dir, "chapters.json") ?? new();
            Dialogues = Load<DialoguesData>(dir, "dialogues.json") ?? new();
            Facts = Load<FactsData>(dir, "facts.json") ?? new();
            Anchors = Load<AnchorsData>(dir, "anchors.json") ?? new();
            Photos = Load<PhotosData>(dir, "photos.json") ?? new();
        }

        private static T Load<T>(string dir, string name) where T : class
        {
            var p = Path.Combine(dir, name);
            if (!File.Exists(p)) return null;
            return JsonSerializer.Deserialize<T>(File.ReadAllText(p), Opt);
        }

        public ChapterDef GetChapter(string id) => Chapters.Chapters.Find(c => c.Id == id);
        public DialogueNode GetNode(string id) => Dialogues.Nodes.TryGetValue(id, out var n) ? n : null;
    }
}