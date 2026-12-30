using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Hk30Game.Core
{
    /// <summary>场景抽象基类</summary>
    public abstract class Scene
    {
        protected Game1 G;
        protected Scene(Game1 g) { G = g; }
        public virtual void OnEnter() { }
        public virtual void OnExit() { }
        public abstract void Update(GameTime gt);
        public abstract void Draw(GameTime gt, SpriteBatch sb);
    }

    /// <summary>场景管理：淡入淡出 / 闪光转场</summary>
    public class SceneManager
    {
        private readonly Game1 _g;
        public Scene Current { get; private set; }
        private Scene _next;
        private float _fade;          // 0=无遮罩 1=全黑
        private int _phase;           // 0无 1淡出 2淡入
        private bool _flash;          // 相机闪光转场（白）
        private const float FadeSpeed = 3.2f;

        public SceneManager(Game1 g) { _g = g; }

        public void Switch(Scene scene, bool fade = true, bool flash = false)
        {
            _g.Dialogue.Close();
            if (!fade)
            {
                Current?.OnExit();
                Current = scene;
                Current.OnEnter();
                _phase = 0; _fade = 0;
                return;
            }
            _next = scene;
            _flash = flash;
            _phase = 1;
        }

        public void Update(GameTime gt)
        {
            float dt = (float)gt.ElapsedGameTime.TotalSeconds;
            if (_phase == 1)
            {
                _fade += dt * FadeSpeed;
                if (_fade >= 1)
                {
                    _fade = 1;
                    Current?.OnExit();
                    Current = _next;
                    _next = null;
                    Current.OnEnter();
                    _phase = 2;
                }
            }
            else if (_phase == 2)
            {
                _fade -= dt * FadeSpeed;
                if (_fade <= 0) { _fade = 0; _phase = 0; }
            }
            Current?.Update(gt);
        }

        public void Draw(GameTime gt, SpriteBatch sb)
        {
            Current?.Draw(gt, sb);
            if (_fade > 0)
            {
                sb.Begin();
                var c = _flash ? new Color(255, 255, 255) : new Color(5, 6, 14);
                sb.Draw(_g.Pixel, new Rectangle(0, 0, Game1.ScreenW, Game1.ScreenH), c * _fade);
                sb.End();
            }
        }
    }
}