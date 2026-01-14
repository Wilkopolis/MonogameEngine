namespace NullSpace
{
    public partial class NullSpace
    {
        static void WalkAnimationComplete(WalkAnimation walkAnimation)
        {
            // no logic required, just complete
            walkAnimation.Complete();
        }

        public class WalkAnimation : FrameAnimation
        {
            public Direction Direction;
            public Vector2 LocalOffset;

            public float SideShift = 0;
            public double TotalDuration;
            public float StartingScale = 1f;
            public float EndingScale = 1f;
            public Action HalfTimeCallback;
            public bool PastHalf;
            public Action<WalkAnimation> CompletionCheck;
            public string SoundLoop = "";

            public WalkAnimation(Element target, Direction direction, float percentX, float percentY, List<AnimationStage> stages, Action handler = null, Action<WalkAnimation> checkComplete = null)
            {
                Target = target;
                GoalOffset = new Vector2(percentX, percentY);

                Direction = direction;

                Stages = stages;
                // calculate the total duration of all stages
                foreach (AnimationStage s in Stages)
                    TotalDuration += s.Duration;

                Callback = handler;

                StartingScale = target.Scale;
                EndingScale = target.Scale;

                target.Animations.Add(this);

                if (checkComplete == null)
                    CompletionCheck = WalkAnimationComplete;
                else
                    CompletionCheck = checkComplete;
            }

            public override void Tick(float timeStep)
            {
                // get the delta since last tick call
                double dt = timeStep;

                if (SpeedSource != null)
                    dt *= SpeedSource.AnimationSystem.SpeedFactor;

                Elapsed += dt;

                // get our current animation stage and add the delta
                AnimationStage CurrentStage = Stages[CurrentStageIndex];
                CurrentStage.Elapsed += dt;

                // if we finished our stage, move the sprite to the correct position
                // and make the next stage our new stage
                while (CurrentStage.Elapsed >= CurrentStage.Duration)
                {
                    dt = CurrentStage.Elapsed - CurrentStage.Duration;
                    CurrentStage.Elapsed = 0;

                    // add the max offset to the elapsed offset
                    ElapsedOffset += CurrentStage.FrameOffset * Target.Scale + CurrentStage.TempOffset;

                    if (!Mute && CurrentStage.SFXPath != "")
                        Sounds[CurrentStage.SFXPath].Play();

                    // get the new animation stage
                    CurrentStageIndex++;
                    if (CurrentStageIndex >= Stages.Count)
                        CurrentStageIndex = LoopIndex;

                    CurrentStage = Stages[CurrentStageIndex];

                    // reset this if we come back
                    CurrentStage.Elapsed = dt;

                    // set this here for this stage
                    CurrentStage.TempOffset = Vector2.Zero;
                }

                // set the texture
                if (Target.Texture != Textures[CurrentStage.SpriteKey].Texture)
                {
                    Textures[CurrentStage.SpriteKey].Load();
                    Target.Texture = Textures[CurrentStage.SpriteKey].Texture;
                    Target.FlipHorizontal = Flipped;
                }

                // get the final current offset by adding the elapsed offset to the 
                // current stage offset
                Vector2 CurrentOffset = CurrentStage.GetOffset(CurrentStage) * Target.Scale;
                LocalOffset = ElapsedOffset + CurrentOffset;

                Offset = LocalOffset + CurrentStage.IdleOffset * Target.Scale;
                if (Flipped)
                {
                    Offset.X = (CurrentStage.SpriteDimensions.X - Target.Texture.Width) * Target.Scale + LocalOffset.X - CurrentStage.IdleOffset.X * Target.Scale;
                }

                CurrentStage.Elapsed += dt;
                Vector2 nextFrameOffset = ElapsedOffset + CurrentStage.GetOffset(CurrentStage) * Target.Scale;
                CurrentStage.Elapsed -= dt;

                double percentComplete = 0;
                switch(Direction)
                {
                    case Direction.N:

                        percentComplete = nextFrameOffset.Y / GoalOffset.Y;

                        Offset.X += SideShift * (float)percentComplete;

                        break;
                    case Direction.S:

                        percentComplete = nextFrameOffset.Y / GoalOffset.Y;

                        Offset.X += SideShift * (float)percentComplete;

                        break;
                    case Direction.E:

                        percentComplete = nextFrameOffset.X / GoalOffset.X;

                        break;
                    case Direction.W:

                        percentComplete = nextFrameOffset.X / GoalOffset.X;

                        break;
                }

                // if we are also scaling
                float dscale = EndingScale - StartingScale;
                Target.Scale = dscale * (float)percentComplete + StartingScale;
                Target.Resize();

                // if we cross half, do any half time animation
                if (HalfTimeCallback != null && !PastHalf && percentComplete >= .5)
                {                    
                    HalfTimeCallback?.Invoke();
                    PastHalf = true;
                }

                // play any sounds
                if (SoundLoop != "")
                {
                    if (Sounds[SoundLoop].Instance == null)
                        Sounds[SoundLoop].Play();
                }

                // if we finish, complete
                if (percentComplete >= 1)
                    CheckComplete();
            }

            public void CheckComplete()
            {
                CompletionCheck(this);
            }

            public override void Complete()
            {
                base.Complete();

                Target.Scale = EndingScale;
                Target.Resize();
                Target.Position += GoalOffset;
                Target.Position.X += SideShift;
                Over = true;
                Running = false;
                Target.Animations.Remove(this);
            }
        }
    }
}
