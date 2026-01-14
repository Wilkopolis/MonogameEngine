namespace NullSpace
{
    public partial class NullSpace
    {
        public class FrameAnimation : Animation
        {
            public int CurrentStageIndex;
            public List<AnimationStage> Stages;
            public bool Loop = false;
            public int LoopIndex = 0;
            public bool AddOffset = false;
            public bool Mute = false;
            public Vector2 ElapsedOffset;

            public FrameAnimation() { }
            public FrameAnimation(Sprite target, List<AnimationStage> stages, Action callback = null)
            {
                Target = target;

                Stages = stages;

                Callback = callback;

                foreach (AnimationStage stage in Stages)
                    Textures[stage.SpriteKey].Load();

                target.Animations.Add(this);
            }

            public override void Begin(Screen screen)
            {
                this.CurrentStageIndex = 0;
                
                base.Begin(screen);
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
                while (CurrentStage.Elapsed > CurrentStage.Duration)
                {
                    dt = CurrentStage.Elapsed - CurrentStage.Duration;
                    CurrentStage.Elapsed = 0;

                    ElapsedOffset += CurrentStage.FrameOffset * Target.Scale;

                    // get the new animation stage
                    CurrentStageIndex++;

                    if (CurrentStageIndex >= Stages.Count)
                    {
                        if (Loop)
                        {
                            CurrentStageIndex = LoopIndex;
                        }                            
                        else
                        {
                            Complete();
                            return;
                        }
                    }

                    CurrentStage = Stages[CurrentStageIndex];

                    if (!Mute && CurrentStage.SFXPath != "")
                        Sounds[CurrentStage.SFXPath].Play();
                    if (CurrentStage.Callback != null)
                        CurrentStage.Callback();

                    // reset this if we come back
                    CurrentStage.Elapsed = dt;
                }

                // set the texture
                if (Target.Texture != Textures[CurrentStage.SpriteKey].Texture)
                {
                    Textures[CurrentStage.SpriteKey].Load();
                    Target.Texture = Textures[CurrentStage.SpriteKey].Texture;
                    Target.Resize();
                }

                Target.FlipHorizontal = Flipped;

                // set its offset from the idle animation
                Vector2 CurrentOffset = CurrentStage.GetOffset(CurrentStage) * Target.Scale;
                Vector2 TotalOffset = ElapsedOffset + CurrentOffset;

                Offset = TotalOffset + CurrentStage.IdleOffset * Target.Scale;
                if (Flipped)
                {
                    Offset.X = (CurrentStage.SpriteDimensions.X - Target.Texture.Width) * Target.Scale + TotalOffset.X - CurrentStage.IdleOffset.X * Target.Scale;
                }
            }

            public override void Complete()
            {
                // set us to the final frame
                AnimationStage CurrentStage = Stages[Stages.Count - 1];
                if (Target.Texture != Textures[CurrentStage.SpriteKey].Texture)
                {
                    Target.Texture = Textures[CurrentStage.SpriteKey].Texture;
                    Target.Resize();
                }

                base.Complete();

                Over = true;
                Running = false;
                Target.Animations.Remove(this);
            }
        }
    }
}
