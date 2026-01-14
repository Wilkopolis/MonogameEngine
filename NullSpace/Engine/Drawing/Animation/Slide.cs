namespace NullSpace
{
    public partial class NullSpace
    {
        public class SlideAnimation : Animation
        {
            public float Duration;

            public SlideAnimation(Element target, float duration, float percentX, float percentY, Action callback = null)
            {
                Target = target;
                GoalOffset = new Vector2(percentX, percentY);
                Duration = duration;

                Callback = callback;

                target.Animations.Add(this);
            }

            public SlideAnimation(Element target, float duration, int pixelX, int pixelY, Action callback = null)
            {
                Target = target;
                // convert pixels to %
                GoalOffset = new Vector2(pixelX, pixelY);
                Duration = duration;

                Callback = callback;
                
                target.Animations.Add(this);
            }

            public override void Tick(float timeStep)
            {
                double dt = timeStep;
                Elapsed += dt;
                
                float percentComplete = (float)Elapsed / Duration;

                if (percentComplete >= 1)
                {
                    Complete();
                    return;
                }

                // Linear
                float factor = EasingFunc(percentComplete, Easing);

                Vector2 adjustedOffset = GoalOffset * factor;
                Offset = adjustedOffset;
            }

            public override void Complete()
            {
                Target.Position += GoalOffset;
                Over = true;
                Running = false;
                Target.Animations.Remove(this);
            }
        }
    }
}
