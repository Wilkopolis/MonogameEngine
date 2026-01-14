namespace NullSpace
{
    public partial class NullSpace
    {
        public class Fade : Animation
        {
            float Duration;
            public float TargetAlpha;
            float StartingAlpha;
            string AlphaKey = "";

            public Fade(Element target, int duration, float targetAlpha, Action callback = null, string alphaKey = "")
            {
                Target = target;
                Duration = duration;
                TargetAlpha = targetAlpha;
                AlphaKey = alphaKey;

                Callback = callback;

                Target.Animations.Add(this);
            }

            public override void Begin(Screen screen)
            {
                if (AlphaKey != "")
                    StartingAlpha = Target.AlphaStack[AlphaKey];
                else
                    StartingAlpha = Target.Alpha;

                base.Begin(screen);
            }

            public override void Tick(float timeStep)
            {
                double dt = timeStep;

                Elapsed += dt;

                float percentComplete = (float)Elapsed / Duration;
                
                float factor = EasingFunc(percentComplete, Easing);

                if (AlphaKey != "")
                    Target.AlphaStack[AlphaKey] = factor * (TargetAlpha - StartingAlpha) + StartingAlpha;
                else
                    Target.Alpha = factor * (TargetAlpha - StartingAlpha) + StartingAlpha;

                if (percentComplete >= 1)
                    Complete();
            }

            public override void Complete()
            {
                if (AlphaKey != "")
                    Target.AlphaStack[AlphaKey] = TargetAlpha;
                else
                    Target.Alpha = TargetAlpha;

                Over = true;
                Running = false;
                Target.Animations.Remove(this);
            }
        }
    }
}
