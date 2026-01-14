using Microsoft.Xna.Framework.Graphics;
using System.ComponentModel;
using static NullSpace.NullSpace;

namespace NullSpace
{
    public partial class NullSpace
    {
        public partial class GameScreen : Screen
        {
            public GameScreen(int width, int height) : base(width, height)
            {
                this.UpdateHandler = GameUpdate;
            }

            public void GameUpdate(float delta)
            {
                // game screen update logic here
            }
        }
    }
}
