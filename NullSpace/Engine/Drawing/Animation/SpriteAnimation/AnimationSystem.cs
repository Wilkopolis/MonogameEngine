#pragma warning disable IDE0017 // Simplify object initialization

namespace NullSpace
{
    public partial class NullSpace
    {
        public class AnimationSystem
        {
            public Dictionary<string, AnimationSequence> Animations = new Dictionary<string, AnimationSequence>();

            public string PortraitPath = "empty";

            // we have all the hero animation systems backwards
            // doing this instead of normalizing them in files
            public bool FlipVerticalWalk = false;
            //public bool Stroke = true;
            public int StrokeSize = 2;
            public float PencilIntensity = 1.0f;
            
            // for animations that we don't want to use character speed
            public float SpeedOverride = 0;

            // sprite specific height measurement
            public Vector2 SpriteDimensions = Vector2.Zero;

            // if the animation system supports NW/NE/SW/SE
            public bool Orthogonal;
            // if the death should call PlayArmorDeath
            public bool PlayArmorDeath;
            // if the death should call PlayGolemDeath
            public bool PlayGolemDeath;
            // if the death should call PlaySentryDeath
            public bool PlaySentryDeath; 
            // if character spawns boulder sprite
            public bool SpawnBoulder = true;

            // sprite specific offset for damage numbers
            public Vector2 DamageTextOffset = new Vector2(0, 90);
            public Vector2 CenterOffset = new Vector2(0, 0);
            public Vector2 EmitterOffset = new Vector2(0, 0); 
            public Vector2 SmokeOffset = new Vector2(0, 0);
            public Vector2 ShadowOffset = new Vector2(0, 0);
            public Vector2 SpectralOffset = new Vector2(0, 0);
            public Vector2 FadeSpritesOffset = new Vector2(0, 0);
            public Vector2 BottomOffset = new Vector2(0, 0); 
            public Vector2 ExplosionOffset = new Vector2(0, 0);

            public float BoardScale = .3f;
            public float MapScale = .3f;
            public float ShadowScale = 1f;
            public float StunScale = .7f;
            // with our new speed/animation method, all the animations got slower
            public float SpeedFactor = 1.0f;
            public float HitTime = 400;
            public int DeathFadeDelay = 800;
            public float RangedHitTime = 400;
            public float CastCompleteTime = 600;

            public string WalkSound = "";
            public string MeleeAttackSound = "";
            public string MeleeHitSound = "";
            public string RangedAttackSound = "";
            public string RangedHitSound = "";

            // state stuff
            public AnimationSequence CurrentSequence;

            public AnimationSystem Clone()
            {
                AnimationSystem result = new AnimationSystem();

                foreach (var pair in Animations)
                {
                    result.Animations[pair.Key] = pair.Value.Clone();
                }

                result.SpriteDimensions = SpriteDimensions;
                result.DamageTextOffset = DamageTextOffset;
                result.CenterOffset = CenterOffset;
                result.EmitterOffset = EmitterOffset;
                result.SmokeOffset = SmokeOffset;
                result.ShadowOffset = ShadowOffset;
                result.SpectralOffset = SpectralOffset;
                result.BoardScale = BoardScale;
                result.MapScale = MapScale;
                result.ShadowScale = ShadowScale;
                result.StunScale = StunScale;
                result.WalkSound = WalkSound;
                result.MeleeAttackSound = MeleeAttackSound;
                result.MeleeHitSound = MeleeHitSound;
                result.RangedAttackSound = RangedAttackSound;
                result.RangedHitSound = RangedHitSound;
                result.PortraitPath = PortraitPath;
                result.PlayArmorDeath = PlayArmorDeath;
                result.PlayGolemDeath = PlayGolemDeath;
                result.PlaySentryDeath = PlaySentryDeath;
                result.SpawnBoulder = SpawnBoulder;
                result.SpeedFactor = SpeedFactor;
                result.StrokeSize = StrokeSize;
                result.Orthogonal = Orthogonal;
                result.PencilIntensity = PencilIntensity;
                result.DeathFadeDelay = DeathFadeDelay;
                result.FadeSpritesOffset = FadeSpritesOffset;
                result.BottomOffset = BottomOffset;
                result.ExplosionOffset = ExplosionOffset;
                result.SpeedOverride = SpeedOverride;

                return result;
            }

            public void SetSource(Character character)
            {
                foreach (var pair in Animations)
                {
                    Animations[pair.Key].CharacterSource = character;
                }
            }

            public void Load()
            {
                foreach (var pair in Animations)
                {
                    var sequence = pair.Value;
                    foreach (AnimationFrame frame in sequence.Frames)
                        Textures[frame.FrameKey].Load();
                }

                Textures[PortraitPath].Load();
            }
        }

        public abstract class AnimationSequence
        {
            public Character CharacterSource;
            public Element ElementSource;
            public Sound Sound;
            public List<AnimationFrame> Frames = new List<AnimationFrame>();
            // for certain moving animation
            public Direction Direction;
            // for idle animation
            public bool Loop;
            // flipped or not
            public bool Flipped;
            // loop re-enters on this frame
            public int LoopIndex;
            // for death animations
            public bool AddOffset = false;

            public abstract Animation Play(float speed = 1, Action callback = null);
            public abstract Animation Play(float delta, float speed = 1, Action callback = null, Action<WalkAnimation> checkComplete = null, float sideShift = 0, bool silent = false);
            public abstract AnimationSequence Clone();
        }

        public class AnimationStage
        {
            public string SpriteKey;
            public double Duration;
            public double Elapsed;
            public Vector2 IdleOffset;
            public Vector2 FrameOffset;
            public Vector2 TempOffset;
            // for flipping
            public Vector2 SpriteDimensions;
            public Func<AnimationStage, Vector2> GetOffset;
            // for sfx
            public string SFXPath = "";
            // for working in callbacks
            public string Key = "";
            public Action Callback;

            // for walking/running
            public AnimationStage(string spriteKey, double duration, Vector2 idleOffset = new Vector2(), Vector2 frameOffset = new Vector2(), Vector2 spriteDimensions = new Vector2(), Func<AnimationStage, Vector2> offsetFunction = null)
            {
                SpriteKey = spriteKey;
                Duration = duration;
                IdleOffset = idleOffset;
                FrameOffset = frameOffset;
                SpriteDimensions = spriteDimensions;
                GetOffset = offsetFunction;

                if (GetOffset == null)
                {
                    Vector2 stage1Func(AnimationStage a)
                    {
                        return new Vector2((float)(a.Elapsed / a.Duration) * a.FrameOffset.X, (float)(a.Elapsed / a.Duration) * a.FrameOffset.Y);
                    }

                    GetOffset = stage1Func;
                }
            }

            public override string ToString()
            {
                return SpriteKey;
            }
        }

        public class AnimationFrame
        {
            public string FrameKey;
            // for walk/run animations
            public Vector2 FrameOffset;
            // how offset the animation is from the idle
            public Vector2 IdleOffset;
            public int Length;
            public string SFXPath = "";
            public string Key = "";

            // idle
            public AnimationFrame(string frameKey, int length)
            {
                FrameKey = frameKey;
                IdleOffset = Vector2.Zero;
                FrameOffset = Vector2.Zero;
                Length = length;
            }

            // attack/death/casting
            public AnimationFrame(string frameKey, Vector2 idleOffset, int length)
            {
                FrameKey = frameKey;
                IdleOffset = idleOffset;
                Length = length;
            }

            // walk/run
            public AnimationFrame(string frameKey, Vector2 idleOffset, Vector2 frameOffset, int length)
            {
                FrameKey = frameKey;
                IdleOffset = idleOffset;
                FrameOffset = frameOffset;
                Length = length;
            }
        }

        public class StaticAnimationSequence : AnimationSequence
        {
            public override AnimationSequence Clone()
            {
                StaticAnimationSequence result = new StaticAnimationSequence();
                if (Sound != null)
                    result.Sound = Sound.Clone();
                result.Direction = Direction;
                result.Frames = Frames;
                result.Loop = Loop;
                result.LoopIndex = LoopIndex;
                result.Flipped = Flipped;
                return result;
            }

            public override Animation Play(float speed, Action callback = null)
            {
                if (CharacterSource == null && ElementSource == null)
                {
                    callback?.Invoke();
                    return null;
                }

                Screen screen = CharacterSource.Sprite.GetScreen();
                CharacterSource.AnimationSystem.CurrentSequence = this;

                List<AnimationStage> stages = new List<AnimationStage>();

                Vector2 dimensions = ElementSource != null ? new Vector2(ElementSource.Texture.Width, ElementSource.Texture.Height) : CharacterSource.AnimationSystem.SpriteDimensions;

                foreach (AnimationFrame key in Frames)
                    stages.Add(new AnimationStage(key.FrameKey, key.Length / speed, key.IdleOffset, key.FrameOffset, dimensions) { SFXPath = key.SFXPath, Key = key.Key });

                Animation result = null;
                if (ElementSource != null)
                {
                    result = new FrameAnimation((Sprite)ElementSource, stages, callback)
                    {
                        Loop = Loop,
                        LoopIndex = LoopIndex,
                        Flipped = Flipped,
                        AddOffset = AddOffset,
                        SpeedSource = CharacterSource
                    };
                    screen.Animations[ElementSource.Key] = result;

                    // do this once to set the sprite and resize it and add the offsets and stuff
                    result.Tick(0);
                }
                else
                {
                    result = new FrameAnimation(CharacterSource.Sprite, stages, callback)
                    {
                        Loop = Loop,
                        LoopIndex = LoopIndex,
                        Flipped = Flipped,
                        AddOffset = AddOffset,
                        SpeedSource = CharacterSource
                    };
                    screen.Animations[CharacterSource.HashId] = result;

                    // do this once to set the sprite and resize it and add the offsets and stuff
                    result.Tick(0);
                }

                return result;
            }

            public override Animation Play(float delta, float speed, Action callback = null, Action<WalkAnimation> checkComplete = null, float sideShift = 0, bool silent = false)
            {
                throw new NotImplementedException();
            }
        }

        public class MovingAnimationSequence : AnimationSequence
        {
            public override AnimationSequence Clone()
            {
                MovingAnimationSequence result = new MovingAnimationSequence();
                if (Sound != null)
                    result.Sound = Sound.Clone();
                result.Frames = Frames;
                result.Direction = Direction;
                result.Loop = Loop;
                result.LoopIndex = LoopIndex;
                result.Flipped = Flipped;
                return result;
            }

            public override Animation Play(float speed, Action callback = null)
            {
                throw new NotImplementedException();
            }

            public override Animation Play(float delta, float speed, Action callback = null, Action<WalkAnimation> checkComplete = null, float sideShift = 0, bool silent = false)
            {
                if (CharacterSource == null)
                {
                    callback();
                    return null;
                }

                Screen screen = CharacterSource.Sprite.GetScreen();
                CharacterSource.AnimationSystem.CurrentSequence = this;

                List<AnimationStage> stages = new List<AnimationStage>();

                Vector2 stage1Func(AnimationStage a)
                {
                    Vector2 result = new Vector2((float)(a.Elapsed / a.Duration) * a.FrameOffset.X, (float)(a.Elapsed / a.Duration) * a.FrameOffset.Y);
                    result += a.TempOffset;
                    return result;
                }

                foreach (AnimationFrame key in Frames)
                    stages.Add(new AnimationStage(key.FrameKey, key.Length / speed, key.IdleOffset, key.FrameOffset, CharacterSource.AnimationSystem.SpriteDimensions, stage1Func) { SFXPath = key.SFXPath, Key = key.Key });

                WalkAnimation result = null;
                switch (Direction)
                {
                    case Direction.N:
                        result = new WalkAnimation(CharacterSource.Sprite, Direction, 0, delta, stages, callback, checkComplete) { Flipped = Flipped };
                        break;
                    case Direction.S:
                        result = new WalkAnimation(CharacterSource.Sprite, Direction, 0, delta, stages, callback, checkComplete) { Flipped = Flipped };
                        break;
                    case Direction.E:
                        result = new WalkAnimation(CharacterSource.Sprite, Direction, delta, 0, stages, callback, checkComplete) { Flipped = Flipped };
                        break;
                    case Direction.W:
                        result = new WalkAnimation(CharacterSource.Sprite, Direction, delta, 0, stages, callback, checkComplete) { Flipped = Flipped };
                        break;
                }
                result.SpeedSource = CharacterSource;
                result.LoopIndex = LoopIndex;

                result.Mute = silent;

                result.SideShift = sideShift;
                
                screen.Animations[CharacterSource.HashId] = result;

                // do this once to set the sprite and resize it and add the offsets and stuff
                result.Tick(0);

                return result;
            }
        }
    }
}
