using BracketHouse.FontExtension;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Globalization;
using System.Runtime.InteropServices;
using static NullSpace.NullSpace;

namespace NullSpace
{
    public partial class NullSpace : Game
    {
        public static GraphicsDevice graphics;
        public static SpriteBatch spriteBatch;
        public static GraphicsDeviceManager graphicsManager;
        public static ContentManager content;
        public static ContentManager _content;
        public static GameWindow GameWindow;

        public static GameTime Time = new GameTime();
        // public static long MsEllapsed;
        public static bool isActive;
        // public static Dictionary<string, Animation> Animations = new Dictionary<string, Animation>();

        public static string Version = "0.0.0.1";

        public NullSpace()
        {
            graphicsManager = new GraphicsDeviceManager(this);
            _content = Content;
            content = new ContentManager(_content.ServiceProvider);
            content.RootDirectory = "Content";
            NullSpace.GameWindow = this.Window;

            IsFixedTimeStep = true;
            TargetElapsedTime = TimeSpan.FromSeconds(1 / 60.0);
        }

        protected override void Initialize()
        {
            // load the config/key bindings
            LoadSettingsAndKeys();
            LoadFlags();

            graphics = GraphicsDevice;
            TextRenderer.Initialize(graphicsManager, Window, content);
            Text.TextCanvas = new RenderTarget2D(graphics, Setting.MAXWIDTH, Setting.MAXHEIGHT);

            Activated += ActivateMyGame;
            Deactivated += DeactivateMyGame;

            // set the initial keyboard states
            PreviousKeyboardState = Keyboard.GetState();
            CurrentKeyboardState = Keyboard.GetState();

            ApplySettings();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);
            
            LoadTextures(); 
            PreBakeBoxes();

            InitCursors();

            LoadEffects();
            LoadFonts();

            InitScreens();

            Text helloJosh = new Text("hello, joshua.", Spritefonts.RobotoSlabBold40, 32);
            helloJosh.CenterX(WIDTH / 2);
            helloJosh.CenterY(HEIGHT / 2.5f);
            Root.Add("helloJosh", helloJosh);

            SaveFlags();
        }

        protected override void UnloadContent()
        {

        }

        public static List<int> UpdateStack = new List<int>();
        public static List<int> DrawStack = new List<int>();
        protected override void Update(GameTime gameTime)
        {
            UpdateStack.Add(gameTime.ElapsedGameTime.Milliseconds);
            while (UpdateStack.Count > 5)
                UpdateStack.RemoveAt(0);

            Time = gameTime;
            float delta = gameTime.ElapsedGameTime.Milliseconds;
            // MsEllapsed += (long)delta;

            CurrentKeyboardState = Keyboard.GetState();
            CurrentMouseState = new DTMouseState(Mouse.GetState());

            // dispose any sounds that have finished running
            foreach (var sound in Sounds)
            {
                if (sound.Value.Instance != null && sound.Value.Instance.State == SoundState.Stopped)
                    sound.Value.Stop();
            }

            // check input interactions
            KeyboardHandler();
            MouseHandler();

            PreviousKeyboardState = CurrentKeyboardState;
            PreviousMouseState = CurrentMouseState;

            Root.Update(delta);

            if (CurrentMouseState.LeftButton == ButtonState.Pressed && TargetCursor == CursorType.Pointer)
                TargetCursor = CursorType.PointerClick;
            if (CurrentMouseState.LeftButton == ButtonState.Pressed && TargetCursor == CursorType.Arrow)
                TargetCursor = CursorType.ArrowClick;
            if (CurrentMouseState.LeftButton == ButtonState.Pressed && TargetCursor == CursorType.Build)
                TargetCursor = CursorType.BuildClick;
            if (CurrentMouseState.LeftButton == ButtonState.Pressed && TargetCursor == CursorType.Plant)
                TargetCursor = CursorType.PlantClick;
            if (CurrentMouseState.LeftButton == ButtonState.Pressed && TargetCursor == CursorType.Axe)
                TargetCursor = CursorType.AxeClick;
            if (CurrentMouseState.LeftButton == ButtonState.Pressed && TargetCursor == CursorType.Sickle)
                TargetCursor = CursorType.SickleClick;

            if (GlobalFlags[Flag.HideCursor])
                TargetCursor = CursorType.Hidden;

            Mouse.SetCursor(Cursors[TargetCursor]);

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            DrawStack.Add(gameTime.ElapsedGameTime.Milliseconds);
            while (DrawStack.Count > 5)
                DrawStack.RemoveAt(0);

            Root.Render();
            
            if (DraggingElement != null)
                DraggingElement.Render(true);
            
            Root.Draw(false);

            // hack for dragging something
            if (DraggingElement != null)
                DraggingElement.Draw(true);
            else
                IsMouseVisible = true;

            base.Draw(gameTime);
        }

        public void OnResize(Object sender, EventArgs e)
        {
            // scale based on 1920 x 1080. Scale up and down by biggest relative 16:9 window to a 1920 x 1080.

            // find the biggest 16:9 window we can fit
        }

        public void ActivateMyGame(object sendet, EventArgs args)
        {
            isActive = true;

            if (Setting.MUTEGAMEINBACKGROUND)
            {
                foreach (var soundEntry in Sounds)
                {
                    if (soundEntry.Value.Instance != null)
                    {
                        soundEntry.Value.Instance.Volume = soundEntry.Value.Volume;
                    }
                }
            }

            Root.RemoveAllEffects();
        }

        public void DeactivateMyGame(object sendet, EventArgs args)
        {
            isActive = false;

            if (Setting.MUTEGAMEINBACKGROUND)
            {
                foreach (var soundEntry in Sounds)
                {
                    if (soundEntry.Value.Instance != null)
                    {
                        soundEntry.Value.Instance.Volume = 0;
                    }
                }
            }

            Root.AddBlur(EffectType.Blur, 4);
            EffectAgent color = Root.AddEffect(EffectType.CombatColor);
            color.Parameters["Saturation"] = 0.2f;
        }
    }

    public static class Program
    {
        public static NullSpace Game;

        [STAThread]
        static void Main()
        {
            using (Game = new NullSpace())
                Game.Run();
        }
    }
}
