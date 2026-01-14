namespace NullSpace
{
    public partial class NullSpace
    {
        public class DecayAnimation : Animation
        {
            float Duration;

            public DecayAnimation(Element target, float duration, float x, float y, Action handler = null)
            {
                Target = target;
                GoalOffset = new Vector2(x, y);
                Duration = duration;

                Callback = handler;

                Target.Animations.Add(this);
            }

            public DecayAnimation(Element target, float stage1Length, Vector2 offset, Action handler = null)
            {
                Target = target;
                // convert pixels to %
                GoalOffset = new Vector2(offset.X, offset.Y);
                Duration = stage1Length;

                Callback = handler;

                Target.Animations.Add(this);
            }
            
            public override void Tick(float timeStep)
            {
                double dt = timeStep;

                Elapsed += dt;
                
                float percentComplete = (float)Elapsed / Duration;

                float factor = (float)(Math.Pow(percentComplete, 3) * -1 / 3 + percentComplete) * 3 / 2;

                if (percentComplete >= 1)
                {
                    Complete();
                }
                else
                {
                    Vector2 adjustedOffset = GoalOffset * factor;
                    Offset = adjustedOffset;
                }
            }

            public override void Complete()
            {
                Target.Position += Offset;
                Over = true;
                Running = false;
                Target.Animations.Remove(this);
            }
        }
    }
}
