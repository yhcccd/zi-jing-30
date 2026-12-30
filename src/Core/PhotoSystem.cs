using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Hk30Game.Core
{
    /// <summary>照片系统：截图生成照片 / 三维评价 / 相册=碎片</summary>
    public class PhotoSystem
    {
        private readonly Game1 _g;
        public readonly System.Collections.Generic.Dictionary<string, Texture2D> Thumbnails = new();

        public PhotoSystem(Game1 g) { _g = g; }

        /// <summary>三维评价：位置+对准+时机</summary>
        public string Evaluate(float position, float align, float timing, out float total)
        {
            var w = _g.Data.Photos.Weights;
            total = position * w.Position + align * w.Align + timing * w.Timing;
            if (total >= _g.Data.Photos.PerfectThreshold) return "完美";
            if (total >= _g.Data.Photos.NormalThreshold) return "普通";
            return "普通";
        }

        /// <summary>
        /// 把当前世界画面渲染到离屏目标并保存为照片PNG，加入相册（碎片）。
        /// drawWorld 回调负责以常规方式绘制世界（含相机偏移）。
        /// </summary>
        public PhotoRecord Capture(string rating, string spotId, Action<SpriteBatch> drawWorld)
        {
            var gd = _g.GraphicsDevice;
            using var rt = new RenderTarget2D(gd, Game1.ScreenW, Game1.ScreenH);
            gd.SetRenderTarget(rt);
            gd.Clear(new Color(10, 12, 26));
            drawWorld(_g.SpriteBatch);
            gd.SetRenderTarget(null);

            var fileName = "photo_" + DateTime.Now.ToString("yyyyMMdd_HHmmss_fff") + ".png";
            var path = Path.Combine(_g.Save.PhotoDir, fileName);
            using (var fs = File.Create(path))
                rt.SaveAsPng(fs, Game1.ScreenW, Game1.ScreenH);

            var rec = new PhotoRecord
            {
                Id = "fragment1_" + ( _g.State.Photos.Count + 1),
                Rating = rating,
                Caption = _g.Data.Photos.Caption,
                SpotId = spotId,
                ImageFile = fileName,
                Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
            _g.State.Photos.Add(rec);
            _g.State.SetFlag("photo_taken");
            _g.State.SetFlag("fragment1");

            // 生成缩略图纹理
            try
            {
                using var fs2 = File.OpenRead(path);
                var tex = Texture2D.FromStream(gd, fs2);
                Thumbnails[rec.Id] = tex;
            }
            catch { }
            return rec;
        }

        /// <summary>从存档恢复照片缩略图</summary>
        public void RestoreThumbnails()
        {
            foreach (var p in _g.State.Photos)
            {
                var path = Path.Combine(_g.Save.PhotoDir, p.ImageFile ?? "");
                if (!File.Exists(path)) continue;
                try
                {
                    using var fs = File.OpenRead(path);
                    Thumbnails[p.Id] = Texture2D.FromStream(_g.GraphicsDevice, fs);
                }
                catch { }
            }
        }
    }
}