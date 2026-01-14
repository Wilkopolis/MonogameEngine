#pragma warning disable IDE0017 // Simplify object initialization
#pragma warning disable IDE0019 // Use pattern matching
#pragma warning disable IDE0028 // 

using Microsoft.Xna.Framework.Input;

namespace NullSpace
{
    public partial class NullSpace
    {
        public static long Hash = 0;
        public static long AnimationId = 0;
        
        public static class ScreenLayer
        {
            public static float Epsilon = .000001f;

            public static float Floor = 0;
            public static float TileObject = 1;
            public static float Character = 2;
            public static float UI = 3;
        }

        public static bool INCUTSCENE = false;
        public static bool WASINCUTSCENE = false;

        public static int WIDTH = 704;
        public static int HEIGHT = 704;

        void Game_Begin()
        {
            //bool stateExists = State_DoesStateExists();

            //if (stateExists)
            //{
            //    State_LoadState();
            //}
            //else
            //{
            //    Game_CreateNewGame();
            //}

            //Journal_CreateInitialEntries();

            //Screens.Game.Game_Redraw();
            //Screens.Game.Enable();
        }
    }
}
