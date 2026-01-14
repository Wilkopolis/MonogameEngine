namespace NullSpace
{
    public partial class NullSpace
    { 
        public enum Easing { Linear, Exponential, Cubic, Quadradic, Quint, EaseInQuint, Sin, Ln2, Ln5 }

        public abstract class Animation
        {
            public Element Target;

            public Easing Easing = Easing.Sin;

            public bool Began = false;
            public bool Running = true;
            public bool Stoppable = true;
            public bool Over;
            public bool Flipped = false;
            public int Stage = 0;
            public double StartTime;
            public double Elapsed;

            // if not null, get this guys speed ratio to prorate our update
            public Character SpeedSource = null;

            // for framerate stuff
            public double FrameLength = 0;
            public double LastFrame;

            public long Id = 0;

            public Action Callback;

            public string Key = "";

            // instead of tracking animation offsets, 
            // we just pass up an offset
            public Vector2 Offset;
            // used for tracking how much we want to move something
            public Vector2 GoalOffset;

            public abstract void Tick(float timeStep);

            public void Pause()
            {
                if (Stoppable)
                    Running = false;
            }

            public void Unpause()
            {
                Running = true;
            }

            public virtual void Complete()
            {
                Over = true;
                Running = false;
                Target.Animations.Remove(this);
            }

            public virtual void Begin(Screen screen)
            {
                this.StartTime = screen.MSElapsed;
                this.Running = true;
                this.Began = true;
                this.LastFrame = this.StartTime;
            }
        }

        public class TimeBuffer : Animation
        {
            float Duration;

            public TimeBuffer(int duration, Action callback = null)
            {
                Duration = duration;
                Callback = callback;
            }
            
            public override void Tick(float timeStep)
            {
                double dt = timeStep;

                Elapsed += dt;
                
                float percentComplete = (float)Elapsed / Duration;

                if (percentComplete >= 1)
                    Complete();
            }

            public override void Complete()
            {
                Over = true;
                Running = false;
            }
        }

        // x has to be between 0 and 1
        public static float EasingFunc(float x, Easing style)
        {
            float factor = Math.Min(1, Math.Max(x, 0));
            switch (style)
            {   
                case Easing.Linear:
                    factor = x;
                    break;
                case Easing.Exponential:
                    factor = x < 0.5 ? 2 * x * x : 1 - (float)Math.Pow(-2 * x + 2, 2) / 2f;
                    break;
                case Easing.Cubic:
                    factor = x < 0.5 ? 4 * x * x * x : 1 - (float)Math.Pow(-2 * x + 2, 3) / 2f;
                    break;
                case Easing.Quadradic:
                    factor = x < 0.5 ? 8 * x * x * x * x : 1 - (float)Math.Pow(-2 * x + 2, 4) / 2f;
                    break;
                case Easing.Quint:
                    factor = x < 0.5 ? 16 * x * x * x * x * x : 1 - (float)Math.Pow(-2 * x + 2, 5) / 2f;
                    break;
                case Easing.Sin:
                    factor = (float)Math.Sin(x * Math.PI / 2);
                    break;
                case Easing.Ln2:
                    factor = 1 - (float)Math.Pow(1 - x, 2);
                    break;
                case Easing.Ln5:
                    factor = 1 - (float)Math.Pow(1 - x, 5);
                    break;
                case Easing.EaseInQuint:
                    factor = x * x * x * x * x;
                    break;
            }
            return factor;
        }
    }
}
