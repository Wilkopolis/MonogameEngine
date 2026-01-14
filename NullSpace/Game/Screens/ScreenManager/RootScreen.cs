namespace NullSpace;

public partial class NullSpace
{
    public class RootScreen : Screen
    {
        public RootScreen(int width, int height) : base(width, height)
        {
            this.UpdateHandler = RootUpdate;
        }

        public void RootUpdate(float delta)
        {
            if (INCUTSCENE)
            {
                // if (!Elements.ContainsKey("UI_cutscene"))
                // {
                //     Sprite incutscene = new Sprite(0, 0, Textures["ui_incutscene"], 1f, 100f);
                //     incutscene.Alpha = .2f;
                //     incutscene.Position.X = WIDTH - 20 - incutscene.Width;
                //     incutscene.Position.Y = HEIGHT - 20 - incutscene.Height;
                //     incutscene.Key = "UI_cutscene";
                //     Elements[incutscene.Key] = incutscene;
                // }
            }
            else
            {
                // if (Elements.ContainsKey("UI_cutscene"))
                //     Remove("UI_cutscene");
            }
        }
        
        public override void Keyboard_HandleInputPress(InputEvent inputEvent)
        {
            if (inputEvent.Consumed)
                return;
            
            if (inputEvent.InputType == InputType.Quit)
                Program.Game.Exit();
            
            if (!this.KeyboardInteractive)
                return;
                
            foreach (Element element in this.Elements.Values)
            {
                if (element is Screen screen)
                    screen.Keyboard_HandleInputPress(inputEvent);
            }
        }
    }
}