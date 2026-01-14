namespace NullSpace
{
    public partial class NullSpace
    {
        public class BounceAnimation : Animation
        {
            float Stage1Length;
            float Stage2Length;

            double PeakTime;

            Action PeakCallback;

            public BounceAnimation(Element target, float stage1Length, int pixelX, int pixelY, float stage2Length, Action callback = null, Action peakCallback = null)
            {
                Target = target;
                // convert pixels to %
                GoalOffset = new Vector2(pixelX, pixelY);
                Stage1Length = stage1Length;
                Stage2Length = stage2Length;

                Callback = callback;
                PeakCallback = peakCallback;

                Target.Animations.Add(this);
            }

            public override void Tick(float timeStep)
            {
                double dt = timeStep;

                Elapsed += dt;
                
                // animate towards peak
                if (Stage == 0)
                {
                    float percentComplete = (float)Elapsed / Stage1Length;

                    // because we don't want a linear animation, process the percent complete to a value between 0 - 1
                    float factor = (float)Math.Pow(percentComplete, 2);

                    if (percentComplete > 1)
                        percentComplete = 1;

                    if (percentComplete == 1)
                    {
                        PeakCallback?.Invoke();

                        PeakTime = Elapsed;
                        Stage++;
                    }

                    Vector2 adjustedOffset = GoalOffset * factor;
                    Offset = adjustedOffset;
                }
                // animate back towards starting position
                else if (Stage == 1)
                {
                    float percentComplete = (float)(Elapsed - PeakTime) / Stage2Length;

                    // because we don't want a linear animation, process the percent complete to a value between 0 - 1
                    float factor = (float)Math.Pow(percentComplete - 1, 2);

                    if (percentComplete > 1)
                        percentComplete = 1;

                    if (percentComplete == 1)
                        Complete();
                    else
                    {
                        Vector2 adjustedOffset = Offset * factor;
                        Offset = adjustedOffset;
                    }
                }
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
