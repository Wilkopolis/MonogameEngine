namespace NullSpace
{
    public partial class NullSpace
    {
        public class Rotation : Animation
        {
            float Duration;
            float TargetRotation;
            float StartingRotation;

            float Delta;

            public Rotation(Element target, int duration, float targetRotation, Action callback = null)
            {
                Target = target;
                Duration = duration;
                TargetRotation = targetRotation;

                Callback = callback;

                target.Animations.Add(this);
            }

            public Rotation(Element target, float delta, Action callback = null)
            {
                Target = target;
                Delta = delta;

                Callback = callback;

                target.Animations.Add(this);
            }

            public override void Begin(Screen screen)
            {
                StartingRotation = Target.Rotation;

                base.Begin(screen);
            }

            public override void Tick(float timeStep)
            {
                double dt = timeStep;
                Elapsed += dt;
                
                if (Duration > 0)
                {
                    float percentComplete = (float)Elapsed / Duration;

                    Target.Rotation = percentComplete * (TargetRotation - StartingRotation) + StartingRotation;

                    if (percentComplete >= 1)
                        Complete();
                }
                else
                {
                    Target.Rotation += Delta;
                }
            }

            public override void Complete()
            {
                if (Duration > 0)
                    Target.Rotation = TargetRotation;

                Over = true;
                Running = false;
                Target.Animations.Remove(this);
            }
        }
    }
}
