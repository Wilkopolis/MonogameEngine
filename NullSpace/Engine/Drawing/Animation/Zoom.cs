namespace NullSpace
{
    public partial class NullSpace
    {
        public class Zoom : Animation
        {
            float Duration;
            float TargetScale;
            float StartingScale;

            public Zoom(Element target, int duration, float targetScale, Action callback = null)
            {
                Target = target;
                Duration = duration;
                TargetScale = targetScale;

                Callback = callback;

                target.Animations.Remove(this);
            }

            public override void Begin(Screen screen)
            {
                StartingScale = Target.Scale;

                base.Begin(screen);
            }

            public override void Tick(float timeStep)
            {
                double dt = timeStep;
                Elapsed += dt;
                
                float percentComplete = (float)Elapsed / Duration;

                Target.Scale = percentComplete * (TargetScale - StartingScale) + StartingScale;

                if (percentComplete >= 1)
                    Complete();
            }

            public override void Complete()
            {
                Target.Scale = TargetScale;

                Over = true;
                Running = false;
                Target.Animations.Remove(this);
            }
        }
    }
}
