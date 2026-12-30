using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework.Graphics;

namespace Hk30Game.Core
{
    /// <summary>
    /// 资产管理：运行时从 Assets/Sprites 加载PNG。
    /// 后期替换正式美术只需替换同名PNG文件，无需改代码。
    /// </summary>
    public class AssetManager
    {
        private readonly Dictionary<string, Texture2D> _textures = new();

        public void LoadAll(GraphicsDevice gd, string dir)
        {
            if (!Directory.Exists(dir)) return;
            foreach (var file in Directory.GetFiles(dir, "*.png"))
            {
                var name = Path.GetFileNameWithoutExtension(file);
                using var fs = File.OpenRead(file);
                _textures[name] = Texture2D.FromStream(gd, fs);
            }
        }

        public Texture2D Get(string name)
        {
            return _textures.TryGetValue(name, out var t) ? t : null;
        }

        public void Set(string name, Texture2D tex) => _textures[name] = tex;
    }
}