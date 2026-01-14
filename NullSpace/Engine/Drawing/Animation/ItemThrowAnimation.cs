namespace NullSpace
{
    public partial class NullSpace
    {
        public class ItemThrowAnimation : Animation
        {
            // target is a character
            Character Victim;
            // target is a tile
            Vector2 Destination;
            // scales based on distance
            public float Duration;
            public double LastRun;
            // scales 
            public float Height = -.05f * HEIGHT;
            public float RotStep = -.4f;

            public ItemThrowAnimation(Element target, Character victim, Action handler = null)
            {
                Target = target;
                Victim = victim;

                Callback = handler;

                target.Animations.Add(this);

                // make this scale based on distance
                Duration = 1000;
            }

            public ItemThrowAnimation(Element target, Vector2 destination, Action handler = null)
            {
                Target = target;
                Destination = destination;

                Callback = handler;

                target.Animations.Add(this);

                // make this scale based on distance
                Duration = 1000;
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
                
                float percentComplete = (float)Elapsed / Duration;

                // handle position
                Vector2 dest = Vector2.Zero;
                if (Victim != null)
                    dest = Victim.GetDamageTextCenter();
                else
                    dest = Destination;

                // set the offset as a fraction of the cast time
                float xOffset = percentComplete * (dest.X - Target.Position.X - Target.Width / 2);
                float yOffset = Height * (float)Math.Sin(percentComplete * Math.PI) + percentComplete * (dest.Y - Target.Position.Y);
                Offset = new Vector2(xOffset, yOffset);

                // handle roation
                if (xOffset < 0)
                    Target.Rotation -= RotStep;
                else
                    Target.Rotation += RotStep;

                if (percentComplete >= 1)
                    Complete();
            }

            public override void Complete()
            {
                Over = true;
                Running = false;
                Target.Position += Offset;
                Target.Animations.Remove(this);
            }
        }
    }
}
