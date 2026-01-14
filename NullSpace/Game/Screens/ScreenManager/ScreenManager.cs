namespace NullSpace
{
    public partial class NullSpace
    {
        private static Screen Root;

        public struct ScreenType
        {
            public const string Root = "Root";
            public const string UI = "UI";
            public const string Game = "Game";
            public const string Journal = "Journal";
            public const string Menu = "Menu";
            public const string Debug = "Debug";
        }

        public struct Screens
        {
            public static DebugScreen Debug;
            public static DescriptionScreen UI;
            public static GameScreen Game;
            public static JournalScreen Journal;
            public static MenuScreen Menu;
        }

        void InitScreens()
        {
            // Root
            Root = new RootScreen(Setting.MAXWIDTH, Setting.MAXHEIGHT);
            Root.Key = ScreenType.Root;

            // Debug
            DebugScreen Debug = new DebugScreen(Setting.MAXWIDTH, Setting.MAXHEIGHT);
            Debug.Key = ScreenType.Debug;
            Root.Add(ScreenType.Debug, Debug);

            // UI
            DescriptionScreen UI = new DescriptionScreen(Setting.MAXWIDTH, Setting.MAXHEIGHT);
            UI.Key = ScreenType.UI;
            Root.Add(ScreenType.UI, UI);

            // Journal
            JournalScreen Journal = new JournalScreen(Setting.MAXWIDTH, Setting.MAXHEIGHT);
            Journal.Key = ScreenType.Journal;
            Root.Add(ScreenType.Journal, Journal);

            // Menu
            MenuScreen Menu = new MenuScreen(Setting.MAXWIDTH, Setting.MAXHEIGHT);
            Menu.Key = ScreenType.Menu;
            Root.Add(ScreenType.Menu, Menu);

            // Game
            GameScreen Game = new GameScreen(Setting.MAXWIDTH, Setting.MAXHEIGHT);
            Game.Key = ScreenType.Game;
            Root.Add(ScreenType.Game, Game);

            // order the screens

            Debug.zIndex = 3;
            UI.zIndex = 2;
            Journal.zIndex = 1;
            Menu.zIndex = 1;
            Game.zIndex = 0;
            
            // assign the screens

            Screens.UI = UI;
            Screens.Game = Game;
            Screens.Journal = Journal;
            Screens.Menu = Menu;
            Screens.Debug = Debug;

            Screen_Reset();
            
            Root.Visible = true;
            Root.Paused = false;
            
            Input_ResetInteractive();
        }
        
        static void Screen_Reset()
        {
            var type = typeof(Screens);
            foreach (var field in type.GetFields())
            {
                Screen value = (Screen)field.GetValue(null);
                if (value != null)
                {
                    value.Disable();
                }
            }
        }
    }
}