using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Hk30Game.Core;
using Hk30Game.Scenes;

namespace Hk30Game
{
    /// <summary>
    /// 主游戏类：1280×720 像素风，目标60FPS。
    /// 持有全部全局系统（场景/输入/对话/存档/身份/后果/照片/锚点/提示）。
    /// </summary>
    public class Game1 : Game
    {
        public GraphicsDeviceManager Graphics;
        public SpriteBatch SpriteBatch;
        public Texture2D Pixel;           // 1x1白像素，用于程序化绘制

        public AssetManager Assets;
        public FontService Font;
        public InputManager Input;
        public SceneManager Scenes;
        public GameState State;
        public SaveSystem Save;
        public DialogueSystem Dialogue;
        public Inventory Inventory;
        public RoleSystem Role;
        public HintSystem Hints;
        public ConsequenceSystem Consequence;
        public PhotoSystem Photos;
        public AnchorSystem Anchors;
        public Camera2D Camera;
        public DataStore Data;

        public const int ScreenW = 1280;
        public const int ScreenH = 720;

        public Game1(string[] args)
        {
            Graphics = new GraphicsDeviceManager(this);
            Graphics.PreferredBackBufferWidth = ScreenW;
            Graphics.PreferredBackBufferHeight = ScreenH;
            Graphics.SynchronizeWithVerticalRetrace = true;
            Graphics.ApplyChanges();
            Content.RootDirectory = "Assets";
            IsFixedTimeStep = true;
            TargetElapsedTime = System.TimeSpan.FromSeconds(1.0 / 60.0);
            IsMouseVisible = true;
            Window.AllowUserResizing = false;
            Window.Title = "紫荆三十载 · 庆祝香港回归祖国30周年";
        }

        protected override void Initialize()
        {
            Program.Log("Initialize begin");
            State = new GameState();
            Data = new DataStore();
            Data.LoadAll(System.IO.Path.Combine(System.AppContext.BaseDirectory, "Data"));
            Save = new SaveSystem();
            Input = new InputManager();
            Camera = new Camera2D();
            Role = new RoleSystem();
            Consequence = new ConsequenceSystem();
            Anchors = new AnchorSystem();
            Inventory = new Inventory(this);
            Hints = new HintSystem();
            Dialogue = new DialogueSystem(this);
            Photos = new PhotoSystem(this);
            Scenes = new SceneManager(this);
            Program.Log("Initialize end");
            base.Initialize();
        }

        protected override void LoadContent()
        {
            Program.Log("LoadContent begin");
            SpriteBatch = new SpriteBatch(GraphicsDevice);
            Pixel = new Texture2D(GraphicsDevice, 1, 1);
            Pixel.SetData(new[] { Color.White });
            Assets = new AssetManager();
            Assets.LoadAll(GraphicsDevice, System.IO.Path.Combine(System.AppContext.BaseDirectory, "Assets", "Sprites"));
            Font = new FontService();
            Font.Init(GraphicsDevice, Content);
            Program.Log("Font ready, usingSpriteFont=" + Font.UsingSpriteFont);
            Scenes.Switch(new TitleScene(this), false);
            Program.Log("LoadContent end");
        }

        private int _frame;
        protected override void Update(GameTime gameTime)
        {
            Input.Update();
            Scenes.Update(gameTime);
            if (++_frame % 300 == 1) Program.Log("frame " + _frame + " scene=" + Scenes.Current?.GetType().Name);
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(new Color(10, 12, 26));
            Scenes.Draw(gameTime, SpriteBatch);
            if (_frame % 300 == 1) Program.Log("draw " + _frame);
            if (_frame == 300 || Input.Pressed(Microsoft.Xna.Framework.Input.Keys.F12))
            {
                try
                {
                    var data = new Color[Game1.ScreenW * Game1.ScreenH];
                    GraphicsDevice.GetBackBufferData(data);
                    using var tex = new Texture2D(GraphicsDevice, Game1.ScreenW, Game1.ScreenH);
                    tex.SetData(data);
                    using var fs = System.IO.File.Create(System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Hk30Game", "shot.png"));
                    tex.SaveAsPng(fs, Game1.ScreenW, Game1.ScreenH);
                    Program.Log("backbuffer captured");
                }
                catch (Exception ex) { Program.Log("backbuffer fail: " + ex.Message); }
            }
            base.Draw(gameTime);
        }
    }
}