using Newtonsoft.Json;

namespace NullSpace
{
    public partial class NullSpace
    {
        public enum Direction { N, S, E, W, NE, NW, SE, SW, None }

        public partial class Character
        {
            [JsonIgnore]
            public Sprite Sprite;
            public AnimationSystem AnimationSystem;
            
            public string HashId;
            public string Name;
            
            // for outburst item mod but why not more things
            public SerializableDictionary<string, float> Flags = new SerializableDictionary<string, float>() {
                
            };

            public Direction Direction = Direction.E;
            public Direction MovingDirection = Direction.E;

            public bool Moving = false;
            public bool Attacking = false;

            public Vector2 GetSpriteEmitterCenter()
            {
                Vector2 result = this.GetSpriteCenter();

                Vector2 centerOffset = this.AnimationSystem.EmitterOffset * this.Sprite.Scale;
                if (this.Direction == Direction.W)
                    centerOffset.X *= -1;

                result += centerOffset;

                result.X = (int)Math.Round(result.X);
                result.Y = (int)Math.Round(result.Y);

                return result;
            }

            public Vector2 GetSpriteShadowCenter()
            {
                Vector2 result = this.GetSpriteBottomCenter() + this.AnimationSystem.ShadowOffset * this.Sprite.Scale;

                result.X = (int)Math.Round(result.X);
                result.Y = (int)Math.Round(result.Y);

                return result;
            }

            public Vector2 GetDamageTextCenter()
            {
                Vector2 result = this.GetSpriteBottomCenter() + this.AnimationSystem.DamageTextOffset * this.Sprite.Scale;

                result.X = (int)Math.Round(result.X);
                result.Y = (int)Math.Round(result.Y);

                return result;
            }

            public Vector2 GetSpriteBottomCenter()
            {
                Vector2 result = new Vector2(GetSpriteCenter().X, Sprite.Bot());

                return result;
            }

            public Vector2 GetSpriteCenter()
            {
                Vector2 result = new Vector2(Sprite.GetCenterX(), Sprite.Bot() + AnimationSystem.CenterOffset.Y * Sprite.Scale);

                return result;
            }

            public FrameAnimation AnimateAttack(Direction dir = Direction.None, Action callback = null, float speed = 1)
            {
                FrameAnimation result = null;

                this.Moving = false;
                this.Attacking = true;

                this.Sprite.Animations.Clear();

                if (this.AnimationSystem.Orthogonal)
                {
                    if (dir != Direction.None)
                        this.Direction = dir;

                    switch (this.Direction)
                    {
                        case Direction.N:
                            result = (FrameAnimation)this.AnimationSystem.Animations["attack_up"].Play(speed, callback);
                            break;
                        case Direction.S:
                            result = (FrameAnimation)this.AnimationSystem.Animations["attack_down"].Play(speed, callback);
                            break;
                        case Direction.E:
                            result = (FrameAnimation)this.AnimationSystem.Animations["attack_right"].Play(speed, callback);
                            break;
                        case Direction.W:
                            result = (FrameAnimation)this.AnimationSystem.Animations["attack_left"].Play(speed, callback);
                            break;
                        case Direction.NE:
                            result = (FrameAnimation)this.AnimationSystem.Animations["attack_up_right"].Play(speed, callback);
                            break;
                        case Direction.NW:
                            result = (FrameAnimation)this.AnimationSystem.Animations["attack_up_left"].Play(speed, callback);
                            break;
                        case Direction.SE:
                            result = (FrameAnimation)this.AnimationSystem.Animations["attack_down_right"].Play(speed, callback);
                            break;
                        case Direction.SW:
                            result = (FrameAnimation)this.AnimationSystem.Animations["attack_down_left"].Play(speed, callback);
                            break;
                    }
                }
                else
                {
                    if (dir == Direction.E || dir == Direction.W)
                        this.Direction = dir;

                    if (dir == Direction.N && this.AnimationSystem.Animations.ContainsKey("attack_up"))
                    {
                        if (this.Direction == Direction.E)
                        {
                            this.AnimationSystem.Animations["attack_up"].Flipped = true;
                            result = (FrameAnimation)this.AnimationSystem.Animations["attack_up"].Play(speed, callback);
                        }
                        else
                        {
                            this.AnimationSystem.Animations["attack_up"].Flipped = false;
                            result = (FrameAnimation)this.AnimationSystem.Animations["attack_up"].Play(speed, callback);
                        }
                    }
                    else if (dir == Direction.S && this.AnimationSystem.Animations.ContainsKey("attack_down"))
                    {
                        if (this.Direction == Direction.E)
                        {
                            this.AnimationSystem.Animations["attack_down"].Flipped = true;
                            result = (FrameAnimation)this.AnimationSystem.Animations["attack_down"].Play(speed, callback);
                        }
                        else
                        {
                            this.AnimationSystem.Animations["attack_down"].Flipped = false;
                            result = (FrameAnimation)this.AnimationSystem.Animations["attack_down"].Play(speed, callback);
                        }
                    }
                    else if (this.AnimationSystem.Animations.ContainsKey("attack_left"))
                    {
                        AnimationSequence AttackLeft = this.AnimationSystem.Animations["attack_left"];
                        AnimationSequence AttackRight = this.AnimationSystem.Animations["attack_right"];

                        switch (this.Direction)
                        {
                            case Direction.E:
                                result = (FrameAnimation)AttackRight.Play(speed, callback);
                                break;
                            case Direction.W:
                                result = (FrameAnimation)AttackLeft.Play(speed, callback);
                                break;
                        }
                    }
                    else if (this.AnimationSystem.Animations.ContainsKey("cast_left"))
                    {
                        AnimationSequence AttackLeft = this.AnimationSystem.Animations["cast_left"];
                        AnimationSequence AttackRight = this.AnimationSystem.Animations["cast_right"];

                        switch (this.Direction)
                        {
                            case Direction.E:
                                result = (FrameAnimation)AttackRight.Play(speed, callback);
                                break;
                            case Direction.W:
                                result = (FrameAnimation)AttackLeft.Play(speed, callback);
                                break;
                        }
                    }
                }

                result.Tick(0);
                return result;
            }

            public FrameAnimation AnimateRangedAttack(Direction dir = Direction.None, Action callback = null, float speed = 1)
            {
                FrameAnimation result = null;

                this.Moving = false;
                this.Attacking = true;

                this.Sprite.Animations.Clear();

                if (dir == Direction.E || dir == Direction.W)
                    this.Direction = dir;

                AnimationSequence ShootLeft = this.AnimationSystem.Animations["attack_left"];
                if (this.AnimationSystem.Animations.ContainsKey("shoot_left"))
                    ShootLeft = this.AnimationSystem.Animations["shoot_left"];
                AnimationSequence ShootRight = this.AnimationSystem.Animations["attack_right"];
                if (this.AnimationSystem.Animations.ContainsKey("shoot_right"))
                    ShootRight = this.AnimationSystem.Animations["shoot_right"];

                switch (this.Direction)
                {
                    case Direction.E:
                        result = (FrameAnimation)ShootRight.Play(speed, callback);
                        break;
                    case Direction.W:
                        result = (FrameAnimation)ShootLeft.Play(speed, callback);
                        break;
                    default: Oops(); break;
                }

                result.Tick(0);
                return result;
            }

            public FrameAnimation AnimateCasting(Direction dir = Direction.None, Action callback = null, float speed = 1)
            {
                this.Moving = false;
                this.Attacking = false;

                this.Sprite.Animations.Clear();

                if (dir == Direction.E || dir == Direction.W)
                    this.Direction = dir;

                if (!this.AnimationSystem.Animations.ContainsKey("casting_left"))
                    return null;
                if (!this.AnimationSystem.Animations.ContainsKey("casting_right"))
                    return null;

                FrameAnimation result = null;
                switch (this.Direction)
                {
                    case Direction.E:
                        result = (FrameAnimation)this.AnimationSystem.Animations["casting_right"].Play(speed, callback);
                        break;
                    case Direction.W:
                        result = (FrameAnimation)this.AnimationSystem.Animations["casting_left"].Play(speed, callback);
                        break;
                }

                result.Tick(0);
                return result;
            }

            public FrameAnimation AnimateCast(Direction dir = Direction.None, Action callback = null, float speed = 1)
            {
                this.Moving = false;
                this.Attacking = false;

                this.Sprite.Animations.Clear();

                if (dir == Direction.E || dir == Direction.W)
                    this.Direction = dir;

                FrameAnimation result = null;
                if (this.AnimationSystem.Animations.ContainsKey("cast_left"))
                {
                    AnimationSequence CastLeft = this.AnimationSystem.Animations["cast_left"];
                    AnimationSequence CastRight = this.AnimationSystem.Animations["cast_right"];
                    switch (this.Direction)
                    {
                        case Direction.E:
                            result = (FrameAnimation)CastRight.Play(speed, callback);
                            break;
                        case Direction.W:
                            result = (FrameAnimation)CastLeft.Play(speed, callback);
                            break;
                        default: Oops(); break;
                    }
                }
                else if (this.AnimationSystem.Animations.ContainsKey("attack_left"))
                {
                    AnimationSequence CastLeft = this.AnimationSystem.Animations["attack_left"];
                    AnimationSequence CastRight = this.AnimationSystem.Animations["attack_right"];
                    switch (this.Direction)
                    {
                        case Direction.E:
                            result = (FrameAnimation)CastRight.Play(speed, callback);
                            break;
                        case Direction.W:
                            result = (FrameAnimation)CastLeft.Play(speed, callback);
                            break;
                        default: Oops(); break;
                    }
                }

                result.Tick(0);
                return result;
            }

            public FrameAnimation AnimateCastEnding(Direction dir = Direction.None, Action callback = null, float speed = 1)
            {
                this.Moving = false;
                this.Attacking = false;

                this.Sprite.Animations.Clear();

                if (dir == Direction.E || dir == Direction.W)
                    this.Direction = dir;

                if (!this.AnimationSystem.Animations.ContainsKey("end_cast_left"))
                    return null;
                if (!this.AnimationSystem.Animations.ContainsKey("end_cast_right"))
                    return null;

                FrameAnimation result = null;
                switch (this.Direction)
                {
                    case Direction.E:
                        result = (FrameAnimation)this.AnimationSystem.Animations["end_cast_right"].Play(speed, callback);
                        break;
                    case Direction.W:
                        result = (FrameAnimation)this.AnimationSystem.Animations["end_cast_left"].Play(speed, callback);
                        break;
                }

                result.Tick(0);
                return result;
            }

            public FrameAnimation AnimateIdle(Direction dir = Direction.None, float speed = 1)
            {
                this.Moving = false;
                this.Attacking = false;

                this.Sprite.Animations.Clear();

                FrameAnimation result = null;
                if (this.AnimationSystem.Orthogonal)
                {
                    if (dir != Direction.None)
                        this.Direction = dir;

                    switch (this.Direction)
                    {
                        case Direction.N:
                            result = (FrameAnimation)this.AnimationSystem.Animations["idle_up"].Play(speed, null);
                            break;
                        case Direction.S:
                            result = (FrameAnimation)this.AnimationSystem.Animations["idle_down"].Play(speed, null);
                            break;
                        case Direction.E:
                            result = (FrameAnimation)this.AnimationSystem.Animations["idle_right"].Play(speed, null);
                            break;
                        case Direction.W:
                            result = (FrameAnimation)this.AnimationSystem.Animations["idle_left"].Play(speed, null);
                            break;
                        case Direction.NE:
                            result = (FrameAnimation)this.AnimationSystem.Animations["idle_up_right"].Play(speed, null);
                            break;
                        case Direction.NW:
                            result = (FrameAnimation)this.AnimationSystem.Animations["idle_up_left"].Play(speed, null);
                            break;
                        case Direction.SE:
                            result = (FrameAnimation)this.AnimationSystem.Animations["idle_down_right"].Play(speed, null);
                            break;
                        case Direction.SW:
                            result = (FrameAnimation)this.AnimationSystem.Animations["idle_down_left"].Play(speed, null);
                            break;
                    }
                }
                else
                {
                    if (dir == Direction.E || dir == Direction.W)
                        this.Direction = dir;

                    switch (this.Direction)
                    {
                        case Direction.E:
                            result = (FrameAnimation)this.AnimationSystem.Animations["idle_right"].Play(speed, null);
                            break;
                        case Direction.W:
                            result = (FrameAnimation)this.AnimationSystem.Animations["idle_left"].Play(speed, null);
                            break;
                        default:
                            result = (FrameAnimation)this.AnimationSystem.Animations["idle_left"].Play(speed, null);
                            break;
                    }
                }

                // add a starting offset to desync characters
                result.Stages[0].Elapsed = Random.Next(1000);

                result.Tick(0);
                return result;
            }

            public FrameAnimation AnimateDeath(Direction dir = Direction.None, Action callback = null, float speed = 1f)
            {
                Screen screen = this.Sprite.GetScreen();

                this.Moving = false;
                this.Attacking = false;

                this.Sprite.Animations.Clear();

                if (dir == Direction.E || dir == Direction.W)
                    this.Direction = dir;

                if (!this.AnimationSystem.Animations.ContainsKey("die_left"))
                {
                    // set our frame to our idle frame
                    //this.AnimateIdle();
                    // then clear the animation
                    this.Sprite.Animations.Clear();
                    screen.Animations.Remove(this.HashId);

                    // do the handler
                    if (callback != null)
                        callback();

                    return null;
                }

                FrameAnimation result = null;
                switch (this.Direction)
                {
                    case Direction.E:
                        result = (FrameAnimation)this.AnimationSystem.Animations["die_right"].Play(speed, callback);
                        break;
                    case Direction.W:
                        result = (FrameAnimation)this.AnimationSystem.Animations["die_left"].Play(speed, callback);
                        break;
                }

                // remove stroke
                foreach (var stage in result.Stages)
                {
                    if (stage.Key == "removeStroke")
                    {
                        stage.Callback = delegate
                        {
                            this.Sprite.RemoveEffect(EffectType.Stroke);
                        };
                    }
                }

                result.Tick(0);
                return result;
            }

            public FrameAnimation AnimateEntrance(Direction dir = Direction.None, Action callback = null, float speed = 1f)
            {
                Screen screen = this.Sprite.GetScreen();

                this.Moving = false;
                this.Attacking = false;

                this.Sprite.Animations.Clear();

                if (dir == Direction.E || dir == Direction.W)
                    this.Direction = dir;

                if (!this.AnimationSystem.Animations.ContainsKey("entrance_left"))
                {
                    // then clear the animation
                    this.Sprite.Animations.Clear();
                    screen.Animations.Remove(this.HashId);

                    // do the handler
                    if (callback != null)
                        callback();

                    return null;
                }

                FrameAnimation result = null;
                switch (this.Direction)
                {
                    case Direction.E:
                        result = (FrameAnimation)this.AnimationSystem.Animations["entrance_right"].Play(speed, callback);
                        break;
                    case Direction.W:
                        result = (FrameAnimation)this.AnimationSystem.Animations["entrance_left"].Play(speed, callback);
                        break;
                }

                result.Tick(0);
                return result;
            }

            public FrameAnimation AnimatePeer(Direction dir = Direction.None, Action callback = null, float speed = 1f)
            {
                Screen screen = this.Sprite.GetScreen();

                this.Moving = false;
                this.Attacking = false;

                this.Sprite.Animations.Clear();

                if (dir == Direction.E || dir == Direction.W)
                    this.Direction = dir;

                if (!this.AnimationSystem.Animations.ContainsKey("peer_left"))
                {
                    // then clear the animation
                    this.Sprite.Animations.Clear();
                    screen.Animations.Remove(this.HashId);

                    // do the handler
                    if (callback != null)
                        callback();

                    return null;
                }

                FrameAnimation result = null;
                switch (this.Direction)
                {
                    case Direction.E:
                        result = (FrameAnimation)this.AnimationSystem.Animations["peer_right"].Play(speed, callback);
                        break;
                    case Direction.W:
                        result = (FrameAnimation)this.AnimationSystem.Animations["peer_left"].Play(speed, callback);
                        break;
                }

                result.Tick(0);
                return result;
            }

            public FrameAnimation AnimateExit(Direction dir = Direction.None, Action callback = null, float speed = 1f)
            {
                Screen screen = this.Sprite.GetScreen();

                this.Moving = false;
                this.Attacking = false;

                this.Sprite.Animations.Clear();

                if (dir == Direction.E || dir == Direction.W)
                    this.Direction = dir;

                if (!this.AnimationSystem.Animations.ContainsKey("exit_left"))
                {
                    // then clear the animation
                    this.Sprite.Animations.Clear();
                    screen.Animations.Remove(this.HashId);

                    // do the handler
                    if (callback != null)
                        callback();

                    return null;
                }

                FrameAnimation result = null;
                switch (this.Direction)
                {
                    case Direction.E:
                        result = (FrameAnimation)this.AnimationSystem.Animations["exit_right"].Play(speed, callback);
                        break;
                    case Direction.W:
                        result = (FrameAnimation)this.AnimationSystem.Animations["exit_left"].Play(speed, callback);
                        break;
                }

                result.Tick(0);
                return result;
            }

            public FrameAnimation AnimateDamage(Direction dir = Direction.None, Action callback = null, float speed = 1f)
            {
                Screen screen = this.Sprite.GetScreen();

                this.Moving = false;
                this.Attacking = false;

                this.Sprite.Animations.Clear();

                if (dir == Direction.E || dir == Direction.W)
                    this.Direction = dir;

                if (!this.AnimationSystem.Animations.ContainsKey("damage_left"))
                {
                    // set our frame to our idle frame
                    this.AnimateIdle();
                    // then clear the animation
                    this.Sprite.Animations.Clear();
                    screen.Animations.Remove(this.HashId);

                    // do the handler
                    callback();
                    return null;
                }

                FrameAnimation result = null;
                switch (this.Direction)
                {
                    case Direction.E:
                        result = (FrameAnimation)this.AnimationSystem.Animations["damage_right"].Play(speed, callback);
                        break;
                    case Direction.W:
                        result = (FrameAnimation)this.AnimationSystem.Animations["damage_left"].Play(speed, callback);
                        break;
                }

                result.Tick(0);
                return result;
            }

            public WalkAnimation AnimateWalking(Direction dir, float delta, Action callback = null, float speed = 1f, Action<WalkAnimation> checkComplete = null, float sideShift = 0, bool silent = false)
            {
                this.Sprite.Animations.Clear();

                // set for healthbar positioning
                this.MovingDirection = dir;

                if (dir == Direction.E || dir == Direction.W)
                    this.Direction = dir;

                this.Moving = true;
                this.Attacking = false;

                WalkAnimation result = null;
                switch (dir)
                {
                    case Direction.N:

                        if (this.Direction == Direction.E)
                            this.AnimationSystem.Animations["walk_up"].Flipped = false;
                        else
                            this.AnimationSystem.Animations["walk_up"].Flipped = true;

                        if (this.AnimationSystem.FlipVerticalWalk)
                            this.AnimationSystem.Animations["walk_up"].Flipped = !this.AnimationSystem.Animations["walk_up"].Flipped;

                        result = (WalkAnimation)this.AnimationSystem.Animations["walk_up"].Play(delta, speed, callback, checkComplete, sideShift, silent);
                        break;

                    case Direction.S:

                        if (this.Direction == Direction.E)
                            this.AnimationSystem.Animations["walk_down"].Flipped = false;
                        else
                            this.AnimationSystem.Animations["walk_down"].Flipped = true;

                        if (this.AnimationSystem.FlipVerticalWalk)
                            this.AnimationSystem.Animations["walk_down"].Flipped = !this.AnimationSystem.Animations["walk_down"].Flipped;

                        result = (WalkAnimation)this.AnimationSystem.Animations["walk_down"].Play(delta, speed, callback, checkComplete, sideShift, silent);
                        break;

                    case Direction.E:

                        result = (WalkAnimation)this.AnimationSystem.Animations["walk_right"].Play(delta, speed, callback, checkComplete, sideShift, silent);
                        break;

                    case Direction.W:

                        result = (WalkAnimation)this.AnimationSystem.Animations["walk_left"].Play(delta, speed, callback, checkComplete, sideShift, silent);
                        break;
                }

                return result;
            }
        }
    }
}
