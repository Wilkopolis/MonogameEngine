namespace NullSpace
{
    public partial class NullSpace
    {
        public class WaveAnimation : Animation
        {
            float Period;

            public WaveAnimation(Element target, float period, Vector2 offset, Action callback = null)
            {
                Target = target;
                // convert pixels to %
                GoalOffset = new Vector2(offset.X, offset.Y);
                Period = period;

                Callback = callback;

                target.Animations.Add(this);
            }
            
            public override void Tick(float timeStep)
            {
                double dt = timeStep;

                Elapsed += dt;
                
                float percentComplete = (float)Elapsed / Period;

                Offset = GoalOffset * (float)Math.Sin(percentComplete * 2 * Math.PI);
            }

            public override void Complete()
            {                
                Over = true;
                Running = false;
                Target.Animations.Remove(this);
            }
        }
    }
}
