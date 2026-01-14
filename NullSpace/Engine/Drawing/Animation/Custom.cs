namespace NullSpace
{
    public partial class NullSpace
    {
        public class CustomAnimation : Animation
        {
            float Duration;
            Action<float> TickHandler;
            
            public double LastRun;

            public CustomAnimation(int duration, Action<float> tick = null, Action callback = null)
            {
                Duration = duration;
                TickHandler = tick;

                Callback = callback;

                // dont stop when a character gets stunned or something
                Stoppable = false;
            }

            public override void Begin(Screen screen)
            {
                base.Begin(screen);

                LastRun = StartTime;
            }

            public override void Tick(float timeStep)
            {
                double dt = timeStep;

                Elapsed += dt;
                
                if (Duration == 0)
                {
                    TickHandler(0);
                }
                else
                {
                    float percentComplete = (float)Elapsed / Duration;

                    float factor = EasingFunc(percentComplete, Easing);

                    TickHandler(factor);

                    if (percentComplete >= 1)
                        Complete();
                }
            }

            public override void Complete()
            {
                Over = true;
                Running = false;
                if (Target != null)
                    Target.Animations.Remove(this);
            }
        }
    }
}
