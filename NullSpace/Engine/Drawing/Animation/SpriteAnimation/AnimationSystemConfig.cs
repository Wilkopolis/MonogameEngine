namespace NullSpace
{
    partial class NullSpace
    {
        static void AddHero0AnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_idle_right_1", 160),
                    new AnimationFrame("hero0_idle_right_2", 160),
                    new AnimationFrame("hero0_idle_right_3", 160),
                    new AnimationFrame("hero0_idle_right_4", 160)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_idle_right_1", 160),
                    new AnimationFrame("hero0_idle_right_2", 160),
                    new AnimationFrame("hero0_idle_right_3", 160),
                    new AnimationFrame("hero0_idle_right_4", 160)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_walk_right_1", new Vector2(-4, -6), new Vector2(-58, 0), 81) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero0_walk_right_2", new Vector2(-4, -6), new Vector2(-57, 0), 81),
                    new AnimationFrame("hero0_walk_right_3", new Vector2(-4, -6), new Vector2(-38, 0), 131),
                    new AnimationFrame("hero0_walk_right_4", new Vector2(-4, -6), new Vector2(-32, 0), 131) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero0_walk_right_5", new Vector2(-4, -6), new Vector2(-11, 0), 131),
                    new AnimationFrame("hero0_walk_right_6", new Vector2(-4, -6), new Vector2(-8, 0), 81),
                    new AnimationFrame("hero0_walk_right_7", new Vector2(-4, -6), new Vector2(-45, 0), 81),
                    new AnimationFrame("hero0_walk_right_8", new Vector2(-4, -6), new Vector2(-75, 0), 81)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Direction = Direction.E,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_walk_right_1", new Vector2(-4, -6), new Vector2(58, 0), 81) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero0_walk_right_2", new Vector2(-4, -6), new Vector2(57, 0), 81),
                    new AnimationFrame("hero0_walk_right_3", new Vector2(-4, -6), new Vector2(38, 0), 131),
                    new AnimationFrame("hero0_walk_right_4", new Vector2(-4, -6), new Vector2(32, 0), 131) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero0_walk_right_5", new Vector2(-4, -6), new Vector2(11, 0), 131),
                    new AnimationFrame("hero0_walk_right_6", new Vector2(-4, -6), new Vector2(8, 0), 81),
                    new AnimationFrame("hero0_walk_right_7", new Vector2(-4, -6), new Vector2(45, 0), 81),
                    new AnimationFrame("hero0_walk_right_8", new Vector2(-4, -6), new Vector2(75, 0), 81)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_walk_right_1", new Vector2(-4, -6), new Vector2(0, -58), 81) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero0_walk_right_2", new Vector2(-4, -6), new Vector2(0, -57), 81),
                    new AnimationFrame("hero0_walk_right_3", new Vector2(-4, -6), new Vector2(0, -38), 131),
                    new AnimationFrame("hero0_walk_right_4", new Vector2(-4, -6), new Vector2(0, -32), 131) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero0_walk_right_5", new Vector2(-4, -6), new Vector2(0, -11), 131),
                    new AnimationFrame("hero0_walk_right_6", new Vector2(-4, -6), new Vector2(0, -8), 81),
                    new AnimationFrame("hero0_walk_right_7", new Vector2(-4, -6), new Vector2(0, -45), 81),
                    new AnimationFrame("hero0_walk_right_8", new Vector2(-4, -6), new Vector2(0, -75), 81)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_walk_right_1", new Vector2(-4, -6), new Vector2(0, 58), 81) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero0_walk_right_2", new Vector2(-4, -6), new Vector2(0, 57), 81),
                    new AnimationFrame("hero0_walk_right_3", new Vector2(-4, -6), new Vector2(0, 38), 131),
                    new AnimationFrame("hero0_walk_right_4", new Vector2(-4, -6), new Vector2(0, 32), 131) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero0_walk_right_5", new Vector2(-4, -6), new Vector2(0, 11), 131),
                    new AnimationFrame("hero0_walk_right_6", new Vector2(-4, -6), new Vector2(0, 8), 81),
                    new AnimationFrame("hero0_walk_right_7", new Vector2(-4, -6), new Vector2(0, 45), 81),
                    new AnimationFrame("hero0_walk_right_8", new Vector2(-4, -6), new Vector2(0, 75), 81)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_attack_right_1", new Vector2(-254, -185), 81),
                    new AnimationFrame("hero0_attack_right_2", new Vector2(-254, -185), 81) { SFXPath = "sword_attack" },
                    new AnimationFrame("hero0_attack_right_3", new Vector2(-254, -185), 140),
                    new AnimationFrame("hero0_attack_right_4", new Vector2(-254, -185), 81) { Key = "hit" },
                    new AnimationFrame("hero0_attack_right_5", new Vector2(-254, -185), 81),
                    new AnimationFrame("hero0_attack_right_6", new Vector2(-254, -185), 81),
                    new AnimationFrame("hero0_attack_right_7", new Vector2(-254, -185), 81),
                    new AnimationFrame("hero0_attack_right_8", new Vector2(-254, -185), 81)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                Flipped = true,
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_attack_right_1", new Vector2(-254, -185), 81),
                    new AnimationFrame("hero0_attack_right_2", new Vector2(-254, -185), 81) { SFXPath = "sword_attack" },
                    new AnimationFrame("hero0_attack_right_3", new Vector2(-254, -185), 140),
                    new AnimationFrame("hero0_attack_right_4", new Vector2(-254, -185), 81) { Key = "hit" },
                    new AnimationFrame("hero0_attack_right_5", new Vector2(-254, -185), 81),
                    new AnimationFrame("hero0_attack_right_6", new Vector2(-254, -185), 81),
                    new AnimationFrame("hero0_attack_right_7", new Vector2(-254, -185), 81),
                    new AnimationFrame("hero0_attack_right_8", new Vector2(-254, -185), 81)
                }
            };
            // Cast Left
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_attack_right_1", new Vector2(-252, -185), 81),
                    new AnimationFrame("hero0_attack_right_2", new Vector2(-252, -185), 81),
                    new AnimationFrame("hero0_attack_right_3", new Vector2(-252, -185), 140),
                    new AnimationFrame("hero0_attack_right_4", new Vector2(-252, -185), 81) { Key = "hit" },
                    new AnimationFrame("hero0_attack_right_5", new Vector2(-252, -185), 81),
                    new AnimationFrame("hero0_attack_right_6", new Vector2(-252, -185), 81),
                    new AnimationFrame("hero0_attack_right_7", new Vector2(-252, -185), 81),
                    new AnimationFrame("hero0_attack_right_8", new Vector2(-252, -185), 81)
                }
            };
            // Cast Right
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_attack_right_1", new Vector2(-252, -185), 81),
                    new AnimationFrame("hero0_attack_right_2", new Vector2(-252, -185), 81),
                    new AnimationFrame("hero0_attack_right_3", new Vector2(-252, -185), 140),
                    new AnimationFrame("hero0_attack_right_4", new Vector2(-252, -185), 81) { Key = "hit" },
                    new AnimationFrame("hero0_attack_right_5", new Vector2(-252, -185), 81),
                    new AnimationFrame("hero0_attack_right_6", new Vector2(-252, -185), 81),
                    new AnimationFrame("hero0_attack_right_7", new Vector2(-252, -185), 81),
                    new AnimationFrame("hero0_attack_right_8", new Vector2(-252, -185), 81)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_death_right_1", new Vector2(-56, -165), 81),
                    new AnimationFrame("hero0_death_right_2", new Vector2(-56, -165), 81),
                    new AnimationFrame("hero0_death_right_3", new Vector2(-56, -165), 300),
                    new AnimationFrame("hero0_death_right_4", new Vector2(-56, -165), 120),
                    new AnimationFrame("hero0_death_right_5", new Vector2(-56, -165), 120),
                    new AnimationFrame("hero0_death_right_6", new Vector2(-56, -165), 170) { SFXPath = "player_die" },
                    new AnimationFrame("hero0_death_right_7", new Vector2(-56, -165), 155),
                    new AnimationFrame("hero0_death_right_8", new Vector2(-56, -165), 350)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_death_right_1", new Vector2(-56, -165), 81),
                    new AnimationFrame("hero0_death_right_2", new Vector2(-56, -165), 81),
                    new AnimationFrame("hero0_death_right_3", new Vector2(-56, -165), 300),
                    new AnimationFrame("hero0_death_right_4", new Vector2(-56, -165), 120),
                    new AnimationFrame("hero0_death_right_5", new Vector2(-56, -165), 120),
                    new AnimationFrame("hero0_death_right_6", new Vector2(-56, -165), 170) { SFXPath = "player_die" },
                    new AnimationFrame("hero0_death_right_7", new Vector2(-56, -165), 155),
                    new AnimationFrame("hero0_death_right_8", new Vector2(-56, -165), 350)
                }
            };
            // Damage Left
            AnimationSequence DamageLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_damage_right_1", new Vector2(4, 16), 120),
                    new AnimationFrame("hero0_damage_right_2", new Vector2(4, 16), 120),
                    new AnimationFrame("hero0_damage_right_3", new Vector2(4, 16), 120)
                }
            };
            // Damage Right
            AnimationSequence DamageRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero0_damage_right_1", new Vector2(4, 16), 120),
                    new AnimationFrame("hero0_damage_right_2", new Vector2(4, 16), 120),
                    new AnimationFrame("hero0_damage_right_3", new Vector2(4, 16), 120)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "sword_attack",
                MeleeHitSound = "sword_hit",
                WalkSound = "",
                PortraitPath = "hero0_portrait",
                FlipVerticalWalk = true,
                SpriteDimensions = new Vector2(400, 357),
                DamageTextOffset = new Vector2(0, -420),
                EmitterOffset = new Vector2(220, -20),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -170),
                FadeSpritesOffset = new Vector2(0, 0),
                HitTime = 300,
                RangedHitTime = 315,
                MapScale = .28f,
                BoardScale = .32f,
                PencilIntensity = 1.2f
            };
            character.AnimationSystem.DeathFadeDelay -= 800;
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
            character.AnimationSystem.Animations["damage_left"] = DamageLeft;
            character.AnimationSystem.Animations["damage_right"] = DamageRight;
        }

        static void AddHero1AnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero1_idle_right_1", 201),
                    new AnimationFrame("hero1_idle_right_2", 201),
                    new AnimationFrame("hero1_idle_right_3", 201),
                    new AnimationFrame("hero1_idle_right_4", 250)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero1_idle_right_1", 201),
                    new AnimationFrame("hero1_idle_right_2", 201),
                    new AnimationFrame("hero1_idle_right_3", 201),
                    new AnimationFrame("hero1_idle_right_4", 250)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero1_walk_right_1", new Vector2(31, 14), new Vector2(-55, 0), 115) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero1_walk_right_2", new Vector2(31, 14), new Vector2(-53, 0), 100),
                    new AnimationFrame("hero1_walk_right_3", new Vector2(31, 14), new Vector2(-45, 0), 85),
                    new AnimationFrame("hero1_walk_right_4", new Vector2(31, 14), new Vector2(-39, 0), 85),
                    new AnimationFrame("hero1_walk_right_5", new Vector2(31, 14), new Vector2(-81, 0), 120) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero1_walk_right_6", new Vector2(31, 14), new Vector2(-50, 0), 60),
                    new AnimationFrame("hero1_walk_right_7", new Vector2(31, 14), new Vector2(-40, 0), 85),
                    new AnimationFrame("hero1_walk_right_8", new Vector2(31, 14), new Vector2(-46, 0), 115)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Direction = Direction.E,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero1_walk_right_1", new Vector2(31, 14), new Vector2(55, 0), 115) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero1_walk_right_2", new Vector2(31, 14), new Vector2(53, 0), 100),
                    new AnimationFrame("hero1_walk_right_3", new Vector2(31, 14), new Vector2(45, 0), 85),
                    new AnimationFrame("hero1_walk_right_4", new Vector2(31, 14), new Vector2(39, 0), 85),
                    new AnimationFrame("hero1_walk_right_5", new Vector2(31, 14), new Vector2(81, 0), 120) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero1_walk_right_6", new Vector2(31, 14), new Vector2(50, 0), 60),
                    new AnimationFrame("hero1_walk_right_7", new Vector2(31, 14), new Vector2(40, 0), 85),
                    new AnimationFrame("hero1_walk_right_8", new Vector2(31, 14), new Vector2(46, 0), 115)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero1_walk_right_1", new Vector2(31, 14), new Vector2(0, -55), 115) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero1_walk_right_2", new Vector2(31, 14), new Vector2(0, -53), 100),
                    new AnimationFrame("hero1_walk_right_3", new Vector2(31, 14), new Vector2(0, -45), 85),
                    new AnimationFrame("hero1_walk_right_4", new Vector2(31, 14), new Vector2(0, -39), 85),
                    new AnimationFrame("hero1_walk_right_5", new Vector2(31, 14), new Vector2(0, -81), 120) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero1_walk_right_6", new Vector2(31, 14), new Vector2(0, -50), 60),
                    new AnimationFrame("hero1_walk_right_7", new Vector2(31, 14), new Vector2(0, -40), 85),
                    new AnimationFrame("hero1_walk_right_8", new Vector2(31, 14), new Vector2(0, -46), 115)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero1_walk_right_1", new Vector2(31, 14), new Vector2(0, 55), 115) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero1_walk_right_2", new Vector2(31, 14), new Vector2(0, 53), 100),
                    new AnimationFrame("hero1_walk_right_3", new Vector2(31, 14), new Vector2(0, 45), 85),
                    new AnimationFrame("hero1_walk_right_4", new Vector2(31, 14), new Vector2(0, 39), 85),
                    new AnimationFrame("hero1_walk_right_5", new Vector2(31, 14), new Vector2(0, 81), 120) { SFXPath = "walk_stone" },
                    new AnimationFrame("hero1_walk_right_6", new Vector2(31, 14), new Vector2(0, 50), 60),
                    new AnimationFrame("hero1_walk_right_7", new Vector2(31, 14), new Vector2(0, 40), 85),
                    new AnimationFrame("hero1_walk_right_8", new Vector2(31, 14), new Vector2(0, 46), 115)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero1_attack_right_1", new Vector2(-431, -95), 80),
                    new AnimationFrame("hero1_attack_right_2", new Vector2(-431, -95), 120),
                    new AnimationFrame("hero1_attack_right_3", new Vector2(-431, -95), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("hero1_attack_right_4", new Vector2(-431, -95), 80) { Key = "hit" },
                    new AnimationFrame("hero1_attack_right_5", new Vector2(-431, -95), 200),
                    new AnimationFrame("hero1_attack_right_6", new Vector2(-431, -95), 100),
                    new AnimationFrame("hero1_attack_right_7", new Vector2(-431, -95), 100),
                    new AnimationFrame("hero1_attack_right_8", new Vector2(-431, -95), 80)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                Flipped = true,
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero1_attack_right_1", new Vector2(-431, -95), 80),
                    new AnimationFrame("hero1_attack_right_2", new Vector2(-431, -95), 120),
                    new AnimationFrame("hero1_attack_right_3", new Vector2(-431, -95), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("hero1_attack_right_4", new Vector2(-431, -95), 80) { Key = "hit" },
                    new AnimationFrame("hero1_attack_right_5", new Vector2(-431, -95), 200),
                    new AnimationFrame("hero1_attack_right_6", new Vector2(-431, -95), 100),
                    new AnimationFrame("hero1_attack_right_7", new Vector2(-431, -95), 100),
                    new AnimationFrame("hero1_attack_right_8", new Vector2(-431, -95), 80)
                }
            };
            // Cast Left
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero1_attack_right_1", new Vector2(-431, -95), 80),
                    new AnimationFrame("hero1_attack_right_2", new Vector2(-431, -95), 120),
                    new AnimationFrame("hero1_attack_right_3", new Vector2(-431, -95), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("hero1_attack_right_4", new Vector2(-431, -95), 80) { Key = "hit" },
                    new AnimationFrame("hero1_attack_right_5", new Vector2(-431, -95), 200),
                    new AnimationFrame("hero1_attack_right_6", new Vector2(-431, -95), 100),
                    new AnimationFrame("hero1_attack_right_7", new Vector2(-431, -95), 100),
                    new AnimationFrame("hero1_attack_right_8", new Vector2(-431, -95), 80)
                }
            };
            // Cast Right
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                Flipped = true,
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero1_attack_right_1", new Vector2(-431, -95), 80),
                    new AnimationFrame("hero1_attack_right_2", new Vector2(-431, -95), 120),
                    new AnimationFrame("hero1_attack_right_3", new Vector2(-431, -95), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("hero1_attack_right_4", new Vector2(-431, -95), 80) { Key = "hit" },
                    new AnimationFrame("hero1_attack_right_5", new Vector2(-431, -95), 200),
                    new AnimationFrame("hero1_attack_right_6", new Vector2(-431, -95), 100),
                    new AnimationFrame("hero1_attack_right_7", new Vector2(-431, -95), 100),
                    new AnimationFrame("hero1_attack_right_8", new Vector2(-431, -95), 80)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero1_death_right_1", new Vector2(-97, 2), 120),
                    new AnimationFrame("hero1_death_right_2", new Vector2(-97, 2), 120),
                    new AnimationFrame("hero1_death_right_3", new Vector2(-97, 2), 120),
                    new AnimationFrame("hero1_death_right_4", new Vector2(-97, 2), 120),
                    new AnimationFrame("hero1_death_right_5", new Vector2(-97, 2), 180),
                    new AnimationFrame("hero1_death_right_6", new Vector2(-97, 2), 150) { SFXPath = "enemy_die" },
                    new AnimationFrame("hero1_death_right_7", new Vector2(-97, 2), 180),
                    new AnimationFrame("hero1_death_right_8", new Vector2(-97, 2), 450)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("hero1_death_right_1", new Vector2(-97, 2), 120),
                    new AnimationFrame("hero1_death_right_2", new Vector2(-97, 2), 120),
                    new AnimationFrame("hero1_death_right_3", new Vector2(-97, 2), 120),
                    new AnimationFrame("hero1_death_right_4", new Vector2(-97, 2), 120),
                    new AnimationFrame("hero1_death_right_5", new Vector2(-97, 2), 180),
                    new AnimationFrame("hero1_death_right_6", new Vector2(-97, 2), 150) { SFXPath = "enemy_die" },
                    new AnimationFrame("hero1_death_right_7", new Vector2(-97, 2), 180),
                    new AnimationFrame("hero1_death_right_8", new Vector2(-97, 2), 450)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                //IdleLeft = IdleLeft,
                //IdleRight = IdleRight,
                //WalkLeft = WalkLeft,
                //WalkRight = WalkRight,
                //WalkUp = WalkUp,
                //WalkDown = WalkDown,
                //AttackLeft = AttackLeft,
                //AttackRight = AttackRight,
                //CastLeft = CastLeft,
                //CastRight = CastRight,
                //DieLeft = DieLeft,
                //DieRight = DieRight,
                MeleeAttackSound = "sword_attack",
                MeleeHitSound = "sword_hit",
                WalkSound = "",
                PortraitPath = "hero1_portrait",
                FlipVerticalWalk = true,
                SpriteDimensions = new Vector2(416, 429),
                DamageTextOffset = new Vector2(0, -430),
                EmitterOffset = new Vector2(220, -40),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                HitTime = 310,
                MapScale = .28f,
                BoardScale = .32f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddLootGoblinAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_idle1", 151),
                    new AnimationFrame("companion_lg_idle2", 151),
                    new AnimationFrame("companion_lg_idle3", 151),
                    new AnimationFrame("companion_lg_idle4", 151),
                    new AnimationFrame("companion_lg_idle5", 151),
                    new AnimationFrame("companion_lg_idle6", 151),
                    new AnimationFrame("companion_lg_idle7", 151),
                    new AnimationFrame("companion_lg_idle8", 151)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_idle1", 151),
                    new AnimationFrame("companion_lg_idle2", 151),
                    new AnimationFrame("companion_lg_idle3", 151),
                    new AnimationFrame("companion_lg_idle4", 151),
                    new AnimationFrame("companion_lg_idle5", 151),
                    new AnimationFrame("companion_lg_idle6", 151),
                    new AnimationFrame("companion_lg_idle7", 151),
                    new AnimationFrame("companion_lg_idle8", 151)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_walk1", new Vector2(-20, -16), new Vector2(-8, 0), 30),
                    new AnimationFrame("companion_lg_walk2", new Vector2(-20, -16), new Vector2(-6, 0), 30),
                    new AnimationFrame("companion_lg_walk3", new Vector2(-20, -16), new Vector2(-12, 0), 30) { SFXPath = "walk_stone" },
                    new AnimationFrame("companion_lg_walk4", new Vector2(-20, -16), new Vector2(0, 0), 30),
                    new AnimationFrame("companion_lg_walk5", new Vector2(-20, -16), new Vector2(-41, 0), 30),
                    new AnimationFrame("companion_lg_walk6", new Vector2(-20, -16), new Vector2(-11, 0), 30),
                    new AnimationFrame("companion_lg_walk7", new Vector2(-20, -16), new Vector2(-9, 0), 30),
                    new AnimationFrame("companion_lg_walk8", new Vector2(-20, -16), new Vector2(-8, 0), 30) { SFXPath = "walk_stone" }
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_walk1", new Vector2(-20, -16), new Vector2(8, 0), 30),
                    new AnimationFrame("companion_lg_walk2", new Vector2(-20, -16), new Vector2(6, 0), 30),
                    new AnimationFrame("companion_lg_walk3", new Vector2(-20, -16), new Vector2(12, 0), 30) { SFXPath = "walk_stone" },
                    new AnimationFrame("companion_lg_walk4", new Vector2(-20, -16), new Vector2(0, 0), 30),
                    new AnimationFrame("companion_lg_walk5", new Vector2(-20, -16), new Vector2(41, 0), 30),
                    new AnimationFrame("companion_lg_walk6", new Vector2(-20, -16), new Vector2(11, 0), 30),
                    new AnimationFrame("companion_lg_walk7", new Vector2(-20, -16), new Vector2(9, 0), 30),
                    new AnimationFrame("companion_lg_walk8", new Vector2(-20, -16), new Vector2(8, 0), 30) { SFXPath = "walk_stone" }
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_walk1", new Vector2(-20, -16), new Vector2(0, -8), 30),
                    new AnimationFrame("companion_lg_walk2", new Vector2(-20, -16), new Vector2(0, -6), 30),
                    new AnimationFrame("companion_lg_walk3", new Vector2(-20, -16), new Vector2(0, -12), 30) { SFXPath = "walk_stone" },
                    new AnimationFrame("companion_lg_walk4", new Vector2(-20, -16), new Vector2(0, 0), 30),
                    new AnimationFrame("companion_lg_walk5", new Vector2(-20, -16), new Vector2(0, -41), 30),
                    new AnimationFrame("companion_lg_walk6", new Vector2(-20, -16), new Vector2(0, -11), 30),
                    new AnimationFrame("companion_lg_walk7", new Vector2(-20, -16), new Vector2(0, -9), 30),
                    new AnimationFrame("companion_lg_walk8", new Vector2(-20, -16), new Vector2(0, -8), 30) { SFXPath = "walk_stone" }
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_walk1", new Vector2(-20, -16), new Vector2(0, 8), 30),
                    new AnimationFrame("companion_lg_walk2", new Vector2(-20, -16), new Vector2(0, 6), 30),
                    new AnimationFrame("companion_lg_walk3", new Vector2(-20, -16), new Vector2(0, 12), 30) { SFXPath = "walk_stone" },
                    new AnimationFrame("companion_lg_walk4", new Vector2(-20, -16), new Vector2(0, 0), 30),
                    new AnimationFrame("companion_lg_walk5", new Vector2(-20, -16), new Vector2(0, 41), 30),
                    new AnimationFrame("companion_lg_walk6", new Vector2(-20, -16), new Vector2(0, 11), 30),
                    new AnimationFrame("companion_lg_walk7", new Vector2(-20, -16), new Vector2(0, 9), 30),
                    new AnimationFrame("companion_lg_walk8", new Vector2(-20, -16), new Vector2(0, 8), 30) { SFXPath = "walk_stone" }
                }
            };
            // Cast Left
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_find1", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find2", new Vector2(-228, -44), 60) { Key = "hit" },
                    new AnimationFrame("companion_lg_find3", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find4", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find5", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find6", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find7", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find8", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find9", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find10", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find11", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find12", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find13", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find14", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find15", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find16", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find17", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find18", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find19", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find20", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find21", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find22", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find23", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find24", new Vector2(-228, -44), 9999999),
                }
            };
            // Cast Right
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_find1", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find2", new Vector2(-228, -44), 60) { Key = "hit" },
                    new AnimationFrame("companion_lg_find3", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find4", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find5", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find6", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find7", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find8", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find9", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find10", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find11", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find12", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find13", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find14", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find15", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find16", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find17", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find18", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find19", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find20", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find21", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find22", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find23", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find24", new Vector2(-228, -44), 9999999),
                }
            };
            //// Cast Left
            //AnimationSequence CastLeft = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("companion_lg_idle1", new Vector2(0, 0), 80)
            //    }
            //};
            //// Cast Right
            //AnimationSequence CastRight = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Flipped = true,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("companion_lg_idle1", new Vector2(0, 0), 80)
            //    }
            //};
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_idle1", new Vector2(0, 0), 80)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_idle1", new Vector2(0, 0), 80)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                //IdleLeft = IdleLeft,
                //IdleRight = IdleRight,
                //WalkLeft = WalkLeft,
                //WalkRight = WalkRight,
                //WalkUp = WalkUp,
                //WalkDown = WalkDown,
                //AttackLeft = AttackLeft,
                //AttackRight = AttackRight,
                //CastLeft = CastLeft,
                //CastRight = CastRight,
                //DieLeft = DieLeft,
                //DieRight = DieRight,
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                WalkSound = "",
                PortraitPath = "companion_portrait",
                SpriteDimensions = new Vector2(275, 242),
                DamageTextOffset = new Vector2(0, -265),
                EmitterOffset = new Vector2(185, 0),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                BoardScale = .37f,
                MapScale = .3f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["cast_left"] = CastLeft;
            character.AnimationSystem.Animations["cast_right"] = CastRight;
            //character.AnimationSystem.Animations["die_left"] = DieLeft;
            //character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddLootGoblinSummonAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_idle1", 151),
                    new AnimationFrame("companion_lg_idle2", 151),
                    new AnimationFrame("companion_lg_idle3", 151),
                    new AnimationFrame("companion_lg_idle4", 151),
                    new AnimationFrame("companion_lg_idle5", 151),
                    new AnimationFrame("companion_lg_idle6", 151),
                    new AnimationFrame("companion_lg_idle7", 151),
                    new AnimationFrame("companion_lg_idle8", 151)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_idle1", 151),
                    new AnimationFrame("companion_lg_idle2", 151),
                    new AnimationFrame("companion_lg_idle3", 151),
                    new AnimationFrame("companion_lg_idle4", 151),
                    new AnimationFrame("companion_lg_idle5", 151),
                    new AnimationFrame("companion_lg_idle6", 151),
                    new AnimationFrame("companion_lg_idle7", 151),
                    new AnimationFrame("companion_lg_idle8", 151)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_walk1", new Vector2(-20, -16), new Vector2(-8, 0), 30),
                    new AnimationFrame("companion_lg_walk2", new Vector2(-20, -16), new Vector2(-6, 0), 30),
                    new AnimationFrame("companion_lg_walk3", new Vector2(-20, -16), new Vector2(-12, 0), 30) { SFXPath = "walk_stone" },
                    new AnimationFrame("companion_lg_walk4", new Vector2(-20, -16), new Vector2(0, 0), 30),
                    new AnimationFrame("companion_lg_walk5", new Vector2(-20, -16), new Vector2(-41, 0), 30),
                    new AnimationFrame("companion_lg_walk6", new Vector2(-20, -16), new Vector2(-11, 0), 30),
                    new AnimationFrame("companion_lg_walk7", new Vector2(-20, -16), new Vector2(-9, 0), 30),
                    new AnimationFrame("companion_lg_walk8", new Vector2(-20, -16), new Vector2(-8, 0), 30) { SFXPath = "walk_stone" }
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_walk1", new Vector2(-20, -16), new Vector2(8, 0), 30),
                    new AnimationFrame("companion_lg_walk2", new Vector2(-20, -16), new Vector2(6, 0), 30),
                    new AnimationFrame("companion_lg_walk3", new Vector2(-20, -16), new Vector2(12, 0), 30) { SFXPath = "walk_stone" },
                    new AnimationFrame("companion_lg_walk4", new Vector2(-20, -16), new Vector2(0, 0), 30),
                    new AnimationFrame("companion_lg_walk5", new Vector2(-20, -16), new Vector2(41, 0), 30),
                    new AnimationFrame("companion_lg_walk6", new Vector2(-20, -16), new Vector2(11, 0), 30),
                    new AnimationFrame("companion_lg_walk7", new Vector2(-20, -16), new Vector2(9, 0), 30),
                    new AnimationFrame("companion_lg_walk8", new Vector2(-20, -16), new Vector2(8, 0), 30) { SFXPath = "walk_stone" }
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_walk1", new Vector2(-20, -16), new Vector2(0, -8), 30),
                    new AnimationFrame("companion_lg_walk2", new Vector2(-20, -16), new Vector2(0, -6), 30),
                    new AnimationFrame("companion_lg_walk3", new Vector2(-20, -16), new Vector2(0, -12), 30) { SFXPath = "walk_stone" },
                    new AnimationFrame("companion_lg_walk4", new Vector2(-20, -16), new Vector2(0, 0), 30),
                    new AnimationFrame("companion_lg_walk5", new Vector2(-20, -16), new Vector2(0, -41), 30),
                    new AnimationFrame("companion_lg_walk6", new Vector2(-20, -16), new Vector2(0, -11), 30),
                    new AnimationFrame("companion_lg_walk7", new Vector2(-20, -16), new Vector2(0, -9), 30),
                    new AnimationFrame("companion_lg_walk8", new Vector2(-20, -16), new Vector2(0, -8), 30) { SFXPath = "walk_stone" }
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_walk1", new Vector2(-20, -16), new Vector2(0, 8), 30),
                    new AnimationFrame("companion_lg_walk2", new Vector2(-20, -16), new Vector2(0, 6), 30),
                    new AnimationFrame("companion_lg_walk3", new Vector2(-20, -16), new Vector2(0, 12), 30) { SFXPath = "walk_stone" },
                    new AnimationFrame("companion_lg_walk4", new Vector2(-20, -16), new Vector2(0, 0), 30),
                    new AnimationFrame("companion_lg_walk5", new Vector2(-20, -16), new Vector2(0, 41), 30),
                    new AnimationFrame("companion_lg_walk6", new Vector2(-20, -16), new Vector2(0, 11), 30),
                    new AnimationFrame("companion_lg_walk7", new Vector2(-20, -16), new Vector2(0, 9), 30),
                    new AnimationFrame("companion_lg_walk8", new Vector2(-20, -16), new Vector2(0, 8), 30) { SFXPath = "walk_stone" }
                }
            };
            // Cast Left
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_find1", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find2", new Vector2(-228, -44), 60) { Key = "hit" },
                    new AnimationFrame("companion_lg_find3", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find4", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find5", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find6", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find7", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find8", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find9", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find10", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find11", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find12", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find13", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find14", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find15", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find16", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find17", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find18", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find19", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find20", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find21", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find22", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find23", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find24", new Vector2(-228, -44), 1000),
                    new AnimationFrame("companion_lg_find7", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find6", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find5", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find4", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find1", new Vector2(-228, -44), 60),
                }
            };
            // Cast Right
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_find1", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find2", new Vector2(-228, -44), 60) { Key = "hit" },
                    new AnimationFrame("companion_lg_find3", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find4", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find5", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find6", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find7", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find8", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find9", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find10", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find11", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find12", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find13", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find14", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find15", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find16", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find17", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find18", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find19", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find20", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find21", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find22", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find23", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find24", new Vector2(-228, -44), 1000),
                    new AnimationFrame("companion_lg_find7", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find6", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find5", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find4", new Vector2(-228, -44), 60),
                    new AnimationFrame("companion_lg_find1", new Vector2(-228, -44), 60),
                }
            };
            //// Cast Left
            //AnimationSequence CastLeft = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("companion_lg_idle1", new Vector2(0, 0), 80)
            //    }
            //};
            //// Cast Right
            //AnimationSequence CastRight = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Flipped = true,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("companion_lg_idle1", new Vector2(0, 0), 80)
            //    }
            //};
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_idle1", new Vector2(0, 0), 80)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("companion_lg_idle1", new Vector2(0, 0), 80)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                //IdleLeft = IdleLeft,
                //IdleRight = IdleRight,
                //WalkLeft = WalkLeft,
                //WalkRight = WalkRight,
                //WalkUp = WalkUp,
                //WalkDown = WalkDown,
                //AttackLeft = AttackLeft,
                //AttackRight = AttackRight,
                //CastLeft = CastLeft,
                //CastRight = CastRight,
                //DieLeft = DieLeft,
                //DieRight = DieRight,
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                WalkSound = "",
                PortraitPath = "companion_portrait",
                SpriteDimensions = new Vector2(275, 242),
                DamageTextOffset = new Vector2(0, -265),
                EmitterOffset = new Vector2(185, 0),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                BoardScale = .37f,
                MapScale = .3f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["cast_left"] = CastLeft;
            character.AnimationSystem.Animations["cast_right"] = CastRight;
            //character.AnimationSystem.Animations["die_left"] = DieLeft;
            //character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddCloppyAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("clippy_idle_left1", 3551),
                    new AnimationFrame("clippy_idle_left2", 140),
                    new AnimationFrame("clippy_idle_left3", 140),
                    new AnimationFrame("clippy_idle_left4", 140)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("clippy_idle_left1", 3551),
                    new AnimationFrame("clippy_idle_left2", 140),
                    new AnimationFrame("clippy_idle_left3", 140),
                    new AnimationFrame("clippy_idle_left4", 140)
                }
            };
            // Entrance Left
            AnimationSequence EntranceLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("clippy_entrance_left1", 140),
                    new AnimationFrame("clippy_entrance_left2", 140),
                    new AnimationFrame("clippy_entrance_left3", 140),
                    new AnimationFrame("clippy_entrance_left4", 140),
                    new AnimationFrame("clippy_entrance_left5", 140),
                    new AnimationFrame("clippy_entrance_left6", 140),
                    new AnimationFrame("clippy_entrance_left7", 140),
                    new AnimationFrame("clippy_entrance_left8", 140),
                    new AnimationFrame("clippy_entrance_left9", 140),
                    new AnimationFrame("clippy_entrance_left10", 140),
                    new AnimationFrame("clippy_entrance_left11", 140),
                }
            };
            // Entrance Right
            AnimationSequence EntranceRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("clippy_entrance_left1", 140),
                    new AnimationFrame("clippy_entrance_left2", 140),
                    new AnimationFrame("clippy_entrance_left3", 140),
                    new AnimationFrame("clippy_entrance_left4", 140),
                    new AnimationFrame("clippy_entrance_left5", 140),
                    new AnimationFrame("clippy_entrance_left6", 140),
                    new AnimationFrame("clippy_entrance_left7", 140),
                    new AnimationFrame("clippy_entrance_left8", 140),
                    new AnimationFrame("clippy_entrance_left9", 140),
                    new AnimationFrame("clippy_entrance_left10", 140),
                    new AnimationFrame("clippy_entrance_left11", 140),
                }
            };
            // Exit Left
            AnimationSequence ExitLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("clippy_entrance_left11", 140),
                    new AnimationFrame("clippy_entrance_left10", 140),
                    new AnimationFrame("clippy_entrance_left9", 140),
                    new AnimationFrame("clippy_entrance_left8", 140),
                    new AnimationFrame("clippy_entrance_left7", 140),
                    new AnimationFrame("clippy_entrance_left6", 140),
                    new AnimationFrame("clippy_entrance_left5", 140),
                    new AnimationFrame("clippy_entrance_left4", 140),
                    new AnimationFrame("clippy_entrance_left3", 140),
                    new AnimationFrame("clippy_entrance_left2", 140),
                    new AnimationFrame("clippy_entrance_left1", 140),
                    new AnimationFrame("empty", 140),
                }
            };
            // Exit Right
            AnimationSequence ExitRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("clippy_entrance_left11", 140),
                    new AnimationFrame("clippy_entrance_left10", 140),
                    new AnimationFrame("clippy_entrance_left9", 140),
                    new AnimationFrame("clippy_entrance_left8", 140),
                    new AnimationFrame("clippy_entrance_left7", 140),
                    new AnimationFrame("clippy_entrance_left6", 140),
                    new AnimationFrame("clippy_entrance_left5", 140),
                    new AnimationFrame("clippy_entrance_left4", 140),
                    new AnimationFrame("clippy_entrance_left3", 140),
                    new AnimationFrame("clippy_entrance_left2", 140),
                    new AnimationFrame("clippy_entrance_left1", 140),
                    new AnimationFrame("empty", 140),
                }
            };
            // Peer Left
            AnimationSequence PeerLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("clippy_peer_left1", 140),
                    new AnimationFrame("clippy_peer_left2", 140),
                    new AnimationFrame("clippy_peer_left3", 140),
                    new AnimationFrame("clippy_peer_left4", 140),
                    new AnimationFrame("clippy_peer_left5", 140),
                    new AnimationFrame("clippy_peer_left6", 140),
                    new AnimationFrame("clippy_peer_left7", 140),
                    new AnimationFrame("clippy_peer_left8", 140),
                    new AnimationFrame("clippy_peer_left9", 140),
                    new AnimationFrame("clippy_peer_left10", 140),
                    new AnimationFrame("clippy_peer_left11", 140),
                    new AnimationFrame("clippy_peer_left12", 140),
                    new AnimationFrame("clippy_peer_left13", 140),
                    new AnimationFrame("clippy_peer_left14", 140),
                    new AnimationFrame("clippy_peer_left15", 140),
                }
            };
            // Peer Right
            AnimationSequence PeerRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("clippy_peer_left1", 140),
                    new AnimationFrame("clippy_peer_left2", 140),
                    new AnimationFrame("clippy_peer_left3", 140),
                    new AnimationFrame("clippy_peer_left4", 140),
                    new AnimationFrame("clippy_peer_left5", 140),
                    new AnimationFrame("clippy_peer_left6", 140),
                    new AnimationFrame("clippy_peer_left7", 140),
                    new AnimationFrame("clippy_peer_left8", 140),
                    new AnimationFrame("clippy_peer_left9", 140),
                    new AnimationFrame("clippy_peer_left10", 140),
                    new AnimationFrame("clippy_peer_left11", 140),
                    new AnimationFrame("clippy_peer_left12", 140),
                    new AnimationFrame("clippy_peer_left13", 140),
                    new AnimationFrame("clippy_peer_left14", 140),
                    new AnimationFrame("clippy_peer_left15", 140),
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                WalkSound = "",
                PortraitPath = "companion_portrait",
                SpriteDimensions = new Vector2(566, 760),
                DamageTextOffset = new Vector2(0, -265),
                EmitterOffset = new Vector2(185, 0),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                BoardScale = .37f,
                MapScale = .3f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["peer_left"] = PeerLeft;
            character.AnimationSystem.Animations["peer_right"] = PeerRight;
            character.AnimationSystem.Animations["entrance_left"] = EntranceLeft;
            character.AnimationSystem.Animations["entrance_right"] = EntranceRight;
            character.AnimationSystem.Animations["exit_left"] = ExitLeft;
            character.AnimationSystem.Animations["exit_right"] = ExitRight;
        }

        static void AddWolfAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wolf_idle_left_1", 135),
                    new AnimationFrame("wolf_idle_left_2", 135),
                    new AnimationFrame("wolf_idle_left_3", 135),
                    new AnimationFrame("wolf_idle_left_4", 135)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wolf_idle_left_1", 135),
                    new AnimationFrame("wolf_idle_left_2", 135),
                    new AnimationFrame("wolf_idle_left_3", 135),
                    new AnimationFrame("wolf_idle_left_4", 135)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wolf_run_left_1", new Vector2(0, 0), new Vector2(-46, 0), 75),
                    new AnimationFrame("wolf_run_left_2", new Vector2(0, 0), new Vector2(-40, 0), 75),
                    new AnimationFrame("wolf_run_left_3", new Vector2(0, 0), new Vector2(-72, 0), 75) { SFXPath = "walk_stone" },
                    new AnimationFrame("wolf_run_left_4", new Vector2(0, 0), new Vector2(-72, 0), 75) { SFXPath = "walk_stone" },
                    new AnimationFrame("wolf_run_left_5", new Vector2(0, 0), new Vector2(-44, 0), 75),
                    new AnimationFrame("wolf_run_left_6", new Vector2(0, 0), new Vector2(-44, 0), 75),
                    new AnimationFrame("wolf_run_left_7", new Vector2(0, 0), new Vector2(-56, 0), 75),
                    new AnimationFrame("wolf_run_left_8", new Vector2(0, 0), new Vector2(-54, 0), 75)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wolf_run_left_1", new Vector2(0, 0), new Vector2(46, 0), 75),
                    new AnimationFrame("wolf_run_left_2", new Vector2(0, 0), new Vector2(40, 0), 75),
                    new AnimationFrame("wolf_run_left_3", new Vector2(0, 0), new Vector2(72, 0), 75) { SFXPath = "walk_stone" },
                    new AnimationFrame("wolf_run_left_4", new Vector2(0, 0), new Vector2(72, 0), 75) { SFXPath = "walk_stone" },
                    new AnimationFrame("wolf_run_left_5", new Vector2(0, 0), new Vector2(44, 0), 75),
                    new AnimationFrame("wolf_run_left_6", new Vector2(0, 0), new Vector2(44, 0), 75),
                    new AnimationFrame("wolf_run_left_7", new Vector2(0, 0), new Vector2(56, 0), 75),
                    new AnimationFrame("wolf_run_left_8", new Vector2(0, 0), new Vector2(54, 0), 75)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wolf_run_left_1", new Vector2(0, 0), new Vector2(0, -46), 75),
                    new AnimationFrame("wolf_run_left_2", new Vector2(0, 0), new Vector2(0, -40), 75),
                    new AnimationFrame("wolf_run_left_3", new Vector2(0, 0), new Vector2(0, -72), 75) { SFXPath = "walk_stone" },
                    new AnimationFrame("wolf_run_left_4", new Vector2(0, 0), new Vector2(0, -72), 75) { SFXPath = "walk_stone" },
                    new AnimationFrame("wolf_run_left_5", new Vector2(0, 0), new Vector2(0, -44), 75),
                    new AnimationFrame("wolf_run_left_6", new Vector2(0, 0), new Vector2(0, -44), 75),
                    new AnimationFrame("wolf_run_left_7", new Vector2(0, 0), new Vector2(0, -56), 75),
                    new AnimationFrame("wolf_run_left_8", new Vector2(0, 0), new Vector2(0, -54), 75)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wolf_run_left_1", new Vector2(0, 0), new Vector2(0, 46), 75),
                    new AnimationFrame("wolf_run_left_2", new Vector2(0, 0), new Vector2(0, 40), 75),
                    new AnimationFrame("wolf_run_left_3", new Vector2(0, 0), new Vector2(0, 72), 75) { SFXPath = "walk_stone" },
                    new AnimationFrame("wolf_run_left_4", new Vector2(0, 0), new Vector2(0, 72), 75) { SFXPath = "walk_stone" },
                    new AnimationFrame("wolf_run_left_5", new Vector2(0, 0), new Vector2(0, 44), 75),
                    new AnimationFrame("wolf_run_left_6", new Vector2(0, 0), new Vector2(0, 44), 75),
                    new AnimationFrame("wolf_run_left_7", new Vector2(0, 0), new Vector2(0, 56), 75),
                    new AnimationFrame("wolf_run_left_8", new Vector2(0, 0), new Vector2(0, 54), 75)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wolf_attack_left_1", new Vector2(-19, -1), 101),
                    new AnimationFrame("wolf_attack_left_2", new Vector2(-19, -1), 101),
                    new AnimationFrame("wolf_attack_left_3", new Vector2(-19, -1), 101) { Key = "hit" },
                    new AnimationFrame("wolf_attack_left_4", new Vector2(-19, -1), 101)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wolf_attack_left_1", new Vector2(-19, -1), 101),
                    new AnimationFrame("wolf_attack_left_2", new Vector2(-19, -1), 101),
                    new AnimationFrame("wolf_attack_left_3", new Vector2(-19, -1), 101) { Key = "hit" },
                    new AnimationFrame("wolf_attack_left_4", new Vector2(-19, -1), 101)
                }
            };
            // Cast Left
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wolf_attack_left_1", new Vector2(-19, -1), 101),
                    new AnimationFrame("wolf_attack_left_2", new Vector2(-19, -1), 101),
                    new AnimationFrame("wolf_attack_left_3", new Vector2(-19, -1), 101) { Key = "hit" },
                    new AnimationFrame("wolf_attack_left_4", new Vector2(-19, -1), 101)
                }
            };
            // Cast Right
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wolf_attack_left_1", new Vector2(-19, -1), 101),
                    new AnimationFrame("wolf_attack_left_2", new Vector2(-19, -1), 101),
                    new AnimationFrame("wolf_attack_left_3", new Vector2(-19, -1), 101) { Key = "hit" },
                    new AnimationFrame("wolf_attack_left_4", new Vector2(-19, -1), 101)
                }
            };
            //// Die Left
            //AnimationSequence DieLeft = new StaticAnimationSequence
            //{
            //    Source = character,
            //    AddOffset = true,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("wolf_idle_left_1", new Vector2(0, 0), 99)
            //    }
            //};
            //// Die Right
            //AnimationSequence DieRight = new StaticAnimationSequence
            //{
            //    Source = character,
            //    AddOffset = true,
            //    Flipped = true,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("wolf_idle_left_1", new Vector2(0, 0), 99)
            //    }
            //};

            character.AnimationSystem = new AnimationSystem
            {
                //IdleLeft = IdleLeft,
                //IdleRight = IdleRight,
                //WalkLeft = WalkLeft,
                //WalkRight = WalkRight,
                //WalkUp = WalkUp,
                //WalkDown = WalkDown,
                //AttackLeft = AttackLeft,
                //AttackRight = AttackRight,
                //CastLeft = CastLeft,
                //CastRight = CastRight,
                //DieLeft = DieLeft,
                //DieRight = DieRight,
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                WalkSound = "",
                PortraitPath = "wolf_portrait",
                SpriteDimensions = new Vector2(501, 319),
                DamageTextOffset = new Vector2(0, -345),
                EmitterOffset = new Vector2(100, -20),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -120),
                BoardScale = .25f,
                MapScale = .3f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            //character.AnimationSystem.Animations["die_left"] = DieLeft;
            //character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddGhoulMageAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_idle_left_1", 220),
                    new AnimationFrame("ghoul_mage_idle_left_2", 220),
                    new AnimationFrame("ghoul_mage_idle_left_3", 220),
                    new AnimationFrame("ghoul_mage_idle_left_4", 220)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_idle_left_1", 220),
                    new AnimationFrame("ghoul_mage_idle_left_2", 220),
                    new AnimationFrame("ghoul_mage_idle_left_3", 220),
                    new AnimationFrame("ghoul_mage_idle_left_4", 220)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_run_left_1", new Vector2(-44, -23), new Vector2(-17, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_2", new Vector2(-44, -23), new Vector2(-32, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_3", new Vector2(-44, -23), new Vector2(-16, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_4", new Vector2(-44, -23), new Vector2(-6, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_5", new Vector2(-44, -23), new Vector2(-14, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_6", new Vector2(-44, -23), new Vector2(-14, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_7", new Vector2(-44, -23), new Vector2(-14, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_8", new Vector2(-44, -23), new Vector2(-12, 0), 100)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_run_left_1", new Vector2(-44, -23), new Vector2(17, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_2", new Vector2(-44, -23), new Vector2(32, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_3", new Vector2(-44, -23), new Vector2(16, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_4", new Vector2(-44, -23), new Vector2(6, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_5", new Vector2(-44, -23), new Vector2(14, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_6", new Vector2(-44, -23), new Vector2(14, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_7", new Vector2(-44, -23), new Vector2(14, 0), 100),
                    new AnimationFrame("ghoul_mage_run_left_8", new Vector2(-44, -23), new Vector2(12, 0), 100)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_run_left_1", new Vector2(-44, -23), new Vector2(0, -17), 100),
                    new AnimationFrame("ghoul_mage_run_left_2", new Vector2(-44, -23), new Vector2(0, -32), 100),
                    new AnimationFrame("ghoul_mage_run_left_3", new Vector2(-44, -23), new Vector2(0, -16), 100),
                    new AnimationFrame("ghoul_mage_run_left_4", new Vector2(-44, -23), new Vector2(0, -6), 100),
                    new AnimationFrame("ghoul_mage_run_left_5", new Vector2(-44, -23), new Vector2(0, -14), 100),
                    new AnimationFrame("ghoul_mage_run_left_6", new Vector2(-44, -23), new Vector2(0, -14), 100),
                    new AnimationFrame("ghoul_mage_run_left_7", new Vector2(-44, -23), new Vector2(0, -14), 100),
                    new AnimationFrame("ghoul_mage_run_left_8", new Vector2(-44, -23), new Vector2(0, -12), 100)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_run_left_1", new Vector2(-44, -23), new Vector2(0, 17), 100),
                    new AnimationFrame("ghoul_mage_run_left_2", new Vector2(-44, -23), new Vector2(0, 32), 100),
                    new AnimationFrame("ghoul_mage_run_left_3", new Vector2(-44, -23), new Vector2(0, 16), 100),
                    new AnimationFrame("ghoul_mage_run_left_4", new Vector2(-44, -23), new Vector2(0, 6), 100),
                    new AnimationFrame("ghoul_mage_run_left_5", new Vector2(-44, -23), new Vector2(0, 14), 100),
                    new AnimationFrame("ghoul_mage_run_left_6", new Vector2(-44, -23), new Vector2(0, 14), 100),
                    new AnimationFrame("ghoul_mage_run_left_7", new Vector2(-44, -23), new Vector2(0, 14), 100),
                    new AnimationFrame("ghoul_mage_run_left_8", new Vector2(-44, -23), new Vector2(0, 12), 100)
                }
            };
            // Cast Left
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_attack_left_1", new Vector2(-105, -115), 100),
                    new AnimationFrame("ghoul_mage_attack_left_2", new Vector2(-105, -115), 100),
                    new AnimationFrame("ghoul_mage_attack_left_3", new Vector2(-105, -115), 100),
                    new AnimationFrame("ghoul_mage_attack_left_4", new Vector2(-105, -115), 100),
                    new AnimationFrame("ghoul_mage_attack_left_5", new Vector2(-105, -115), 100) { Key = "hit" },
                    new AnimationFrame("ghoul_mage_attack_left_6", new Vector2(-105, -115), 100),
                    new AnimationFrame("ghoul_mage_attack_left_7", new Vector2(-105, -115), 100)
                }
            };
            // Cast Right
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_attack_left_1", new Vector2(-105, -115), 100),
                    new AnimationFrame("ghoul_mage_attack_left_2", new Vector2(-105, -115), 100),
                    new AnimationFrame("ghoul_mage_attack_left_3", new Vector2(-105, -115), 100),
                    new AnimationFrame("ghoul_mage_attack_left_4", new Vector2(-105, -115), 100),
                    new AnimationFrame("ghoul_mage_attack_left_5", new Vector2(-105, -115), 100) { Key = "hit" },
                    new AnimationFrame("ghoul_mage_attack_left_6", new Vector2(-105, -115), 100),
                    new AnimationFrame("ghoul_mage_attack_left_7", new Vector2(-105, -115), 100)
                }
            };
            // Casting Left
            AnimationSequence CastingLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                LoopIndex = 1,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_attack_left_1", new Vector2(-105, -115), 150),
                    new AnimationFrame("ghoul_mage_attack_left_2", new Vector2(-105, -115), 150),
                    new AnimationFrame("ghoul_mage_attack_left_3", new Vector2(-105, -115), 150),
                    new AnimationFrame("ghoul_mage_attack_left_4", new Vector2(-105, -115), 150),
                    new AnimationFrame("ghoul_mage_attack_left_5", new Vector2(-105, -115), 150),
                    new AnimationFrame("ghoul_mage_attack_left_6", new Vector2(-105, -115), 150),
                }
            };
            // Casting Right
            AnimationSequence CastingRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                LoopIndex = 1,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_attack_left_1", new Vector2(-105, -115), 150),
                    new AnimationFrame("ghoul_mage_attack_left_2", new Vector2(-105, -115), 150),
                    new AnimationFrame("ghoul_mage_attack_left_3", new Vector2(-105, -115), 150),
                    new AnimationFrame("ghoul_mage_attack_left_4", new Vector2(-105, -115), 150),
                    new AnimationFrame("ghoul_mage_attack_left_5", new Vector2(-105, -115), 150),
                    new AnimationFrame("ghoul_mage_attack_left_6", new Vector2(-105, -115), 150),
                }
            };
            // Cast Left end
            AnimationSequence CastLeftEnding = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_attack_left_7", new Vector2(-105, -115), 125)
                }
            };
            // Cast Right end
            AnimationSequence CastRightEnding = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_attack_left_7", new Vector2(-105, -115), 125)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_death_left_1", new Vector2(-17, -2), 100),
                    new AnimationFrame("ghoul_mage_death_left_2", new Vector2(-17, -2), 100),
                    new AnimationFrame("ghoul_mage_death_left_3", new Vector2(-17, -2), 120) { SFXPath = "enemy_die" },
                    new AnimationFrame("ghoul_mage_death_left_4", new Vector2(-17, -2), 120),
                    new AnimationFrame("ghoul_mage_death_left_5", new Vector2(-17, -2), 120),
                    new AnimationFrame("ghoul_mage_death_left_6", new Vector2(-17, -2), 120),
                    new AnimationFrame("ghoul_mage_death_left_7", new Vector2(-17, -2), 120)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghoul_mage_death_left_1", new Vector2(-17, -2), 100),
                    new AnimationFrame("ghoul_mage_death_left_2", new Vector2(-17, -2), 100),
                    new AnimationFrame("ghoul_mage_death_left_3", new Vector2(-17, -2), 120) { SFXPath = "enemy_die" },
                    new AnimationFrame("ghoul_mage_death_left_4", new Vector2(-17, -2), 120),
                    new AnimationFrame("ghoul_mage_death_left_5", new Vector2(-17, -2), 120),
                    new AnimationFrame("ghoul_mage_death_left_6", new Vector2(-17, -2), 120),
                    new AnimationFrame("ghoul_mage_death_left_7", new Vector2(-17, -2), 120)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                WalkSound = "",
                PortraitPath = "ghoul_mage_portrait",
                SpriteDimensions = new Vector2(428, 391),
                DamageTextOffset = new Vector2(0, -415),
                EmitterOffset = new Vector2(160, -50),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -170),
                DeathFadeDelay = 800,
                HitTime = 370,
                BoardScale = .34f,
                MapScale = .28f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            //character.AnimationSystem.Animations["casting_left"] = CastingLeft;
            //character.AnimationSystem.Animations["casting_right"] = CastingRight;
            //character.AnimationSystem.Animations["end_cast_left"] = CastLeftEnding;
            //character.AnimationSystem.Animations["end_cast_right"] = CastRightEnding;
            character.AnimationSystem.Animations["cast_left"] = CastLeft;
            character.AnimationSystem.Animations["cast_right"] = CastRight;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddUndeadMageAnimationSystem(Character character)
        {
            AddGhoulMageAnimationSystem(character);
            character.AnimationSystem.BoardScale = .34f;
            character.AnimationSystem.MapScale = .34f;
        }

        static void AddWikiWarriorAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_idle_1", 187),
                    new AnimationFrame("wiki_warrior_idle_2", 187),
                    new AnimationFrame("wiki_warrior_idle_3", 187),
                    new AnimationFrame("wiki_warrior_idle_4", 187)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_idle_1", 187),
                    new AnimationFrame("wiki_warrior_idle_2", 187),
                    new AnimationFrame("wiki_warrior_idle_3", 187),
                    new AnimationFrame("wiki_warrior_idle_4", 187)
                }
            };
            // Casting Left
            AnimationSequence CastingLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_cast_1", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_2", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_3", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_4", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_5", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_6", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_7", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_8", new Vector2(0, 0), 101)
                }
            };
            // Casting Right
            AnimationSequence CastingRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.E,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_cast_1", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_2", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_3", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_4", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_5", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_6", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_7", new Vector2(0, 0), 101),
                    new AnimationFrame("wiki_warrior_cast_8", new Vector2(0, 0), 101)
                }
            };
            // Cast Left Ending
            AnimationSequence CastLeftEnding = new StaticAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_attack_1", new Vector2(-20, 0), 151),
                    new AnimationFrame("wiki_warrior_attack_2", new Vector2(-20, 0), 151),
                    new AnimationFrame("wiki_warrior_attack_3", new Vector2(-20, 0), 200),
                    new AnimationFrame("wiki_warrior_attack_4", new Vector2(-20, 0), 151)
                }
            };
            // Cast Right Ending
            AnimationSequence CastRightEnding = new StaticAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_attack_1", new Vector2(-20, 0), 151),
                    new AnimationFrame("wiki_warrior_attack_2", new Vector2(-20, 0), 151),
                    new AnimationFrame("wiki_warrior_attack_3", new Vector2(-20, 0), 200),
                    new AnimationFrame("wiki_warrior_attack_4", new Vector2(-20, 0), 151)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_walk_1", new Vector2(0, 0), new Vector2(-28, 0), 101),
                    new AnimationFrame("wiki_warrior_walk_2", new Vector2(0, 0), new Vector2(-25, 0), 101),
                    new AnimationFrame("wiki_warrior_walk_3", new Vector2(0, 0), new Vector2(-22, 0), 101),
                    new AnimationFrame("wiki_warrior_walk_4", new Vector2(0, 0), new Vector2(-33, 0), 101) { SFXPath = "walk_stone" },
                    new AnimationFrame("wiki_warrior_walk_5", new Vector2(0, 0), new Vector2(-15, 0), 101),
                    new AnimationFrame("wiki_warrior_walk_6", new Vector2(0, 0), new Vector2(-19, 0), 101),
                    new AnimationFrame("wiki_warrior_walk_7", new Vector2(0, 0), new Vector2(-15, 0), 101),
                    new AnimationFrame("wiki_warrior_walk_8", new Vector2(0, 0), new Vector2(-17, 0), 101) { SFXPath = "walk_stone" }
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_walk_1", new Vector2(0, 0), new Vector2(28, 0), 101),
                    new AnimationFrame("wiki_warrior_walk_2", new Vector2(0, 0), new Vector2(25, 0), 101),
                    new AnimationFrame("wiki_warrior_walk_3", new Vector2(0, 0), new Vector2(22, 0), 101),
                    new AnimationFrame("wiki_warrior_walk_4", new Vector2(0, 0), new Vector2(33, 0), 101) { SFXPath = "walk_stone" },
                    new AnimationFrame("wiki_warrior_walk_5", new Vector2(0, 0), new Vector2(15, 0), 101),
                    new AnimationFrame("wiki_warrior_walk_6", new Vector2(0, 0), new Vector2(19, 0), 101),
                    new AnimationFrame("wiki_warrior_walk_7", new Vector2(0, 0), new Vector2(15, 0), 101),
                    new AnimationFrame("wiki_warrior_walk_8", new Vector2(0, 0), new Vector2(17, 0), 101) { SFXPath = "walk_stone" }
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_walk_1", new Vector2(0, 0), new Vector2(0, -28), 101),
                    new AnimationFrame("wiki_warrior_walk_2", new Vector2(0, 0), new Vector2(0, -25), 101),
                    new AnimationFrame("wiki_warrior_walk_3", new Vector2(0, 0), new Vector2(0, -22), 101),
                    new AnimationFrame("wiki_warrior_walk_4", new Vector2(0, 0), new Vector2(0, -43), 101) { SFXPath = "walk_stone" },
                    new AnimationFrame("wiki_warrior_walk_5", new Vector2(0, 0), new Vector2(0, -15), 101),
                    new AnimationFrame("wiki_warrior_walk_6", new Vector2(0, 0), new Vector2(0, -19), 101),
                    new AnimationFrame("wiki_warrior_walk_7", new Vector2(0, 0), new Vector2(0, -15), 101),
                    new AnimationFrame("wiki_warrior_walk_8", new Vector2(0, 0), new Vector2(0, -17), 101) { SFXPath = "walk_stone" }
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_walk_1", new Vector2(0, 0), new Vector2(0, 28), 101),
                    new AnimationFrame("wiki_warrior_walk_2", new Vector2(0, 0), new Vector2(0, 25), 101),
                    new AnimationFrame("wiki_warrior_walk_3", new Vector2(0, 0), new Vector2(0, 22), 101),
                    new AnimationFrame("wiki_warrior_walk_4", new Vector2(0, 0), new Vector2(0, 43), 101) { SFXPath = "walk_stone" },
                    new AnimationFrame("wiki_warrior_walk_5", new Vector2(0, 0), new Vector2(0, 15), 101),
                    new AnimationFrame("wiki_warrior_walk_6", new Vector2(0, 0), new Vector2(0, 19), 101),
                    new AnimationFrame("wiki_warrior_walk_7", new Vector2(0, 0), new Vector2(0, 15), 101),
                    new AnimationFrame("wiki_warrior_walk_8", new Vector2(0, 0), new Vector2(0, 17), 101) { SFXPath = "walk_stone" }
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_attack_1", new Vector2(-20, 0), 151),
                    new AnimationFrame("wiki_warrior_attack_2", new Vector2(-20, 0), 151) { SFXPath = "sword_attack" },
                    new AnimationFrame("wiki_warrior_attack_3", new Vector2(-20, 0), 200) { Key = "hit" },
                    new AnimationFrame("wiki_warrior_attack_4", new Vector2(-20, 0), 151)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_attack_1", new Vector2(-20, 0), 151),
                    new AnimationFrame("wiki_warrior_attack_2", new Vector2(-20, 0), 151) { SFXPath = "sword_attack" },
                    new AnimationFrame("wiki_warrior_attack_3", new Vector2(-20, 0), 200) { Key = "hit" },
                    new AnimationFrame("wiki_warrior_attack_4", new Vector2(-20, 0), 151)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_death_1", new Vector2(-97, 0), 151),
                    new AnimationFrame("wiki_warrior_death_2", new Vector2(-97, 0), 151),
                    new AnimationFrame("wiki_warrior_death_3", new Vector2(-97, 0), 200),
                    new AnimationFrame("wiki_warrior_death_4", new Vector2(-97, 0), 151) { SFXPath = "enemy_die", Key = "pages" },
                    new AnimationFrame("wiki_warrior_death_5", new Vector2(-97, 0), 151)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("wiki_warrior_death_1", new Vector2(-97, 0), 151),
                    new AnimationFrame("wiki_warrior_death_2", new Vector2(-97, 0), 151),
                    new AnimationFrame("wiki_warrior_death_3", new Vector2(-97, 0), 200),
                    new AnimationFrame("wiki_warrior_death_4", new Vector2(-97, 0), 151) { SFXPath = "enemy_die", Key = "pages" },
                    new AnimationFrame("wiki_warrior_death_5", new Vector2(-97, 0), 151)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "sword_attack",
                MeleeHitSound = "take_hit",
                WalkSound = "",
                PortraitPath = "wiki_warrior_portrait",
                SpriteDimensions = new Vector2(498, 510),
                DamageTextOffset = new Vector2(0, -425),
                EmitterOffset = new Vector2(140, -20),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -170),
                ShadowOffset = new Vector2(5, -10),
                BoardScale = .36f,
                MapScale = .32f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["casting_left"] = CastingLeft;
            character.AnimationSystem.Animations["casting_right"] = CastingRight;
            character.AnimationSystem.Animations["end_cast_left"] = CastLeftEnding;
            character.AnimationSystem.Animations["end_cast_right"] = CastRightEnding;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddHammerdinAnimationSystem(Character character)
        {
            AddWikiWarriorAnimationSystem(character);
            character.AnimationSystem.BoardScale = .37f;
        }

        static void AddDruidAnimationSystem(Character character)
        {
            AddWikiWarriorAnimationSystem(character);
            character.AnimationSystem.BoardScale = .37f;
        }

        static void AddSkeletonAnimationSystem(Character character)
        {
            AddHalfSkeletonAnimationSystem(character);
        }

        static void AddZombieAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("zombie_idle_left_1", 220),
                    new AnimationFrame("zombie_idle_left_2", 220),
                    new AnimationFrame("zombie_idle_left_3", 220),
                    new AnimationFrame("zombie_idle_left_4", 220)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("zombie_idle_left_1", 220),
                    new AnimationFrame("zombie_idle_left_2", 220),
                    new AnimationFrame("zombie_idle_left_3", 220),
                    new AnimationFrame("zombie_idle_left_4", 220)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("zombie_walk_left_1", new Vector2(0, 0), new Vector2(-49, 0), 140),
                    new AnimationFrame("zombie_walk_left_2", new Vector2(0, 0), new Vector2(-31, 0), 140),
                    new AnimationFrame("zombie_walk_left_3", new Vector2(0, 0), new Vector2(-17, 0), 180),
                    new AnimationFrame("zombie_walk_left_4", new Vector2(0, 0), new Vector2(-31, 0), 180) { SFXPath = "walk_stone" },
                    new AnimationFrame("zombie_walk_left_5", new Vector2(0, 0), new Vector2(-20, 0), 180),
                    new AnimationFrame("zombie_walk_left_6", new Vector2(0, 0), new Vector2(-30, 0), 120),
                    new AnimationFrame("zombie_walk_left_7", new Vector2(0, 0), new Vector2(-21, 0), 120),
                    new AnimationFrame("zombie_walk_left_8", new Vector2(0, 0), new Vector2(-24, 0), 120) { SFXPath = "walk_stone" }
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("zombie_walk_left_1", new Vector2(0, 0), new Vector2(49, 0), 140),
                    new AnimationFrame("zombie_walk_left_2", new Vector2(0, 0), new Vector2(31, 0), 140),
                    new AnimationFrame("zombie_walk_left_3", new Vector2(0, 0), new Vector2(17, 0), 180),
                    new AnimationFrame("zombie_walk_left_4", new Vector2(0, 0), new Vector2(31, 0), 180) { SFXPath = "walk_stone" },
                    new AnimationFrame("zombie_walk_left_5", new Vector2(0, 0), new Vector2(20, 0), 180),
                    new AnimationFrame("zombie_walk_left_6", new Vector2(0, 0), new Vector2(30, 0), 120),
                    new AnimationFrame("zombie_walk_left_7", new Vector2(0, 0), new Vector2(21, 0), 120),
                    new AnimationFrame("zombie_walk_left_8", new Vector2(0, 0), new Vector2(24, 0), 120) { SFXPath = "walk_stone" }
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("zombie_walk_left_1", new Vector2(0, 0), new Vector2(0, -49), 140),
                    new AnimationFrame("zombie_walk_left_2", new Vector2(0, 0), new Vector2(0, -31), 140),
                    new AnimationFrame("zombie_walk_left_3", new Vector2(0, 0), new Vector2(0, -17), 180),
                    new AnimationFrame("zombie_walk_left_4", new Vector2(0, 0), new Vector2(0, -31), 180) { SFXPath = "walk_stone" },
                    new AnimationFrame("zombie_walk_left_5", new Vector2(0, 0), new Vector2(0, -20), 180),
                    new AnimationFrame("zombie_walk_left_6", new Vector2(0, 0), new Vector2(0, -30), 120),
                    new AnimationFrame("zombie_walk_left_7", new Vector2(0, 0), new Vector2(0, -21), 120),
                    new AnimationFrame("zombie_walk_left_8", new Vector2(0, 0), new Vector2(0, -24), 120) { SFXPath = "walk_stone" }
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("zombie_walk_left_1", new Vector2(0, 0), new Vector2(0, 49), 140),
                    new AnimationFrame("zombie_walk_left_2", new Vector2(0, 0), new Vector2(0, 31), 140),
                    new AnimationFrame("zombie_walk_left_3", new Vector2(0, 0), new Vector2(0, 17), 180),
                    new AnimationFrame("zombie_walk_left_4", new Vector2(0, 0), new Vector2(0, 31), 180) { SFXPath = "walk_stone" },
                    new AnimationFrame("zombie_walk_left_5", new Vector2(0, 0), new Vector2(0, 20), 180),
                    new AnimationFrame("zombie_walk_left_6", new Vector2(0, 0), new Vector2(0, 30), 120),
                    new AnimationFrame("zombie_walk_left_7", new Vector2(0, 0), new Vector2(0, 21), 120),
                    new AnimationFrame("zombie_walk_left_8", new Vector2(0, 0), new Vector2(0, 24), 120) { SFXPath = "walk_stone" }
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("zombie_attack_left_1", new Vector2(0, 0), 200),
                    new AnimationFrame("zombie_attack_left_2", new Vector2(0, 0), 200),
                    new AnimationFrame("zombie_attack_left_3", new Vector2(0, 0), 260) { Key = "hit" },
                    new AnimationFrame("zombie_attack_left_4", new Vector2(0, 0), 200),
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("zombie_attack_left_1", new Vector2(0, 0), 200),
                    new AnimationFrame("zombie_attack_left_2", new Vector2(0, 0), 200),
                    new AnimationFrame("zombie_attack_left_3", new Vector2(0, 0), 260) { Key = "hit" },
                    new AnimationFrame("zombie_attack_left_4", new Vector2(0, 0), 200),
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("zombie_death_left_1", new Vector2(0, 0), 100),
                    new AnimationFrame("zombie_death_left_2", new Vector2(0, 0), 100),
                    new AnimationFrame("zombie_death_left_3", new Vector2(0, 0), 100),
                    new AnimationFrame("zombie_death_left_4", new Vector2(0, 0), 100),
                    new AnimationFrame("zombie_death_left_5", new Vector2(0, 0), 200),
                    new AnimationFrame("zombie_death_left_6", new Vector2(0, 0), 220) { SFXPath = "enemy_die" },
                    new AnimationFrame("zombie_death_left_7", new Vector2(0, 0), 120),
                    new AnimationFrame("zombie_death_left_8", new Vector2(0, 0), 120)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("zombie_death_left_1", new Vector2(0, 0), 100),
                    new AnimationFrame("zombie_death_left_2", new Vector2(0, 0), 100),
                    new AnimationFrame("zombie_death_left_3", new Vector2(0, 0), 100),
                    new AnimationFrame("zombie_death_left_4", new Vector2(0, 0), 100),
                    new AnimationFrame("zombie_death_left_5", new Vector2(0, 0), 200),
                    new AnimationFrame("zombie_death_left_6", new Vector2(0, 0), 220) { SFXPath = "enemy_die" },
                    new AnimationFrame("zombie_death_left_7", new Vector2(0, 0), 120),
                    new AnimationFrame("zombie_death_left_8", new Vector2(0, 0), 120)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                WalkSound = "",
                PortraitPath = "zombie_portrait",
                SpriteDimensions = new Vector2(751, 421),
                DamageTextOffset = new Vector2(0, -420),
                EmitterOffset = new Vector2(140, -10),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -170),
                HitTime = 300,
                RangedHitTime = 300,
                BoardScale = .34f,
                MapScale = .3f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddBoneHorrorAnimationSystem(Character character)
        {
            AddHalfSkeletonAnimationSystem(character);
        }

        static void AddBoneFiendAnimationSystem(Character character)
        {
            AddHalfSkeletonAnimationSystem(character);
        }

        static void AddVampiricHorrorAnimationSystem(Character character)
        {
            AddHalfSkeletonAnimationSystem(character);
        }

        static void AddFleshGolemAnimationSystem(Character character)
        {
            AddHalfSkeletonAnimationSystem(character);
        }

        static void AddEmberAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ember_idle_left_1", 150),
                    new AnimationFrame("ember_idle_left_2", 150),
                    new AnimationFrame("ember_idle_left_3", 150),
                    new AnimationFrame("ember_idle_left_4", 150),
                    new AnimationFrame("ember_idle_left_5", 150),
                    new AnimationFrame("ember_idle_left_6", 150),
                    new AnimationFrame("ember_idle_left_7", 150),
                    new AnimationFrame("ember_idle_left_8", 150)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ember_idle_left_1", 150),
                    new AnimationFrame("ember_idle_left_2", 150),
                    new AnimationFrame("ember_idle_left_3", 150),
                    new AnimationFrame("ember_idle_left_4", 150),
                    new AnimationFrame("ember_idle_left_5", 150),
                    new AnimationFrame("ember_idle_left_6", 150),
                    new AnimationFrame("ember_idle_left_7", 150),
                    new AnimationFrame("ember_idle_left_8", 150)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ember_run_left_1", new Vector2(0, 0), new Vector2(-32, 0), 120),
                    new AnimationFrame("ember_run_left_2", new Vector2(0, 0), new Vector2(-7 , 0), 120),
                    new AnimationFrame("ember_run_left_3", new Vector2(0, 0), new Vector2(-16, 0), 120),
                    new AnimationFrame("ember_run_left_4", new Vector2(0, 0), new Vector2(-24, 0), 120),
                    new AnimationFrame("ember_run_left_5", new Vector2(0, 0), new Vector2(-30, 0), 120),
                    new AnimationFrame("ember_run_left_6", new Vector2(0, 0), new Vector2(-16, 0), 120),
                    new AnimationFrame("ember_run_left_7", new Vector2(0, 0), new Vector2(-22, 0), 120),
                    new AnimationFrame("ember_run_left_8", new Vector2(0, 0), new Vector2(-28, 0), 120)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ember_run_left_1", new Vector2(0, 0), new Vector2(32, 0), 120),
                    new AnimationFrame("ember_run_left_2", new Vector2(0, 0), new Vector2(7, 0), 120),
                    new AnimationFrame("ember_run_left_3", new Vector2(0, 0), new Vector2(16, 0), 120),
                    new AnimationFrame("ember_run_left_4", new Vector2(0, 0), new Vector2(24, 0), 120),
                    new AnimationFrame("ember_run_left_5", new Vector2(0, 0), new Vector2(30, 0), 120),
                    new AnimationFrame("ember_run_left_6", new Vector2(0, 0), new Vector2(16, 0), 120),
                    new AnimationFrame("ember_run_left_7", new Vector2(0, 0), new Vector2(22, 0), 120),
                    new AnimationFrame("ember_run_left_8", new Vector2(0, 0), new Vector2(28, 0), 120)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ember_run_left_1", new Vector2(0, 0), new Vector2(0, -32), 120),
                    new AnimationFrame("ember_run_left_2", new Vector2(0, 0), new Vector2(0, -7), 120),
                    new AnimationFrame("ember_run_left_3", new Vector2(0, 0), new Vector2(0, -16), 120),
                    new AnimationFrame("ember_run_left_4", new Vector2(0, 0), new Vector2(0, -24), 120),
                    new AnimationFrame("ember_run_left_5", new Vector2(0, 0), new Vector2(0, -30), 120),
                    new AnimationFrame("ember_run_left_6", new Vector2(0, 0), new Vector2(0, -16), 120),
                    new AnimationFrame("ember_run_left_7", new Vector2(0, 0), new Vector2(0, -22), 120),
                    new AnimationFrame("ember_run_left_8", new Vector2(0, 0), new Vector2(0, -28), 120)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ember_run_left_1", new Vector2(0, 0), new Vector2(0, 32), 120),
                    new AnimationFrame("ember_run_left_2", new Vector2(0, 0), new Vector2(0, 7), 120),
                    new AnimationFrame("ember_run_left_3", new Vector2(0, 0), new Vector2(0, 16), 120),
                    new AnimationFrame("ember_run_left_4", new Vector2(0, 0), new Vector2(0, 24), 120),
                    new AnimationFrame("ember_run_left_5", new Vector2(0, 0), new Vector2(0, 30), 120),
                    new AnimationFrame("ember_run_left_6", new Vector2(0, 0), new Vector2(0, 16), 120),
                    new AnimationFrame("ember_run_left_7", new Vector2(0, 0), new Vector2(0, 22), 120),
                    new AnimationFrame("ember_run_left_8", new Vector2(0, 0), new Vector2(0, 28), 120)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ember_attack_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_2", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_3", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_4", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_5", new Vector2(0, 0), 100),
                    new AnimationFrame("ember_attack_left_6", new Vector2(0, 0), 100),
                    new AnimationFrame("ember_attack_left_7", new Vector2(0, 0), 100) { Key = "hit" },
                    new AnimationFrame("ember_attack_left_8", new Vector2(0, 0), 100),
                    new AnimationFrame("ember_attack_left_9", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_10", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_11", new Vector2(0, 0), 120)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ember_attack_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_2", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_3", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_4", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_5", new Vector2(0, 0), 100),
                    new AnimationFrame("ember_attack_left_6", new Vector2(0, 0), 100),
                    new AnimationFrame("ember_attack_left_7", new Vector2(0, 0), 100) { Key = "hit" },
                    new AnimationFrame("ember_attack_left_8", new Vector2(0, 0), 100),
                    new AnimationFrame("ember_attack_left_9", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_10", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_11", new Vector2(0, 0), 120)
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ember_attack_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_2", new Vector2(40, -30), 120),
                    new AnimationFrame("ember_attack_left_3", new Vector2(80, -60), 120),
                    new AnimationFrame("ember_attack_left_4", new Vector2(80, -60), 120),
                    new AnimationFrame("ember_attack_left_5", new Vector2(80, -60), 100),
                    new AnimationFrame("ember_attack_left_6", new Vector2(80, -60), 100),
                    new AnimationFrame("ember_attack_left_7", new Vector2(80, -60), 100) { Key = "hit" },
                    new AnimationFrame("ember_attack_left_8", new Vector2(80, -60), 100),
                    new AnimationFrame("ember_attack_left_9", new Vector2(80, -30), 120),
                    new AnimationFrame("ember_attack_left_10", new Vector2(40, -30), 120),
                    new AnimationFrame("ember_attack_left_11", new Vector2(0, 0), 120)
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ember_attack_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("ember_attack_left_2", new Vector2(40, 30), 120),
                    new AnimationFrame("ember_attack_left_3", new Vector2(80, 60), 120),
                    new AnimationFrame("ember_attack_left_4", new Vector2(80, 60), 120),
                    new AnimationFrame("ember_attack_left_5", new Vector2(80, 60), 100),
                    new AnimationFrame("ember_attack_left_6", new Vector2(80, 60), 100),
                    new AnimationFrame("ember_attack_left_7", new Vector2(80, 60), 100) { Key = "hit" },
                    new AnimationFrame("ember_attack_left_8", new Vector2(80, 60), 100),
                    new AnimationFrame("ember_attack_left_9", new Vector2(80, 30), 120),
                    new AnimationFrame("ember_attack_left_10", new Vector2(40, 30), 120),
                    new AnimationFrame("ember_attack_left_11", new Vector2(0, 0), 120)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ember_death_left_1", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_2", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_3", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_4", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_5", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_6", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_7", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_8", new Vector2(0, 0), 80),
                    new AnimationFrame("empty", new Vector2(0, 0), 80)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ember_death_left_1", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_2", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_3", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_4", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_5", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_6", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_7", new Vector2(0, 0), 80),
                    new AnimationFrame("ember_death_left_8", new Vector2(0, 0), 80),
                    new AnimationFrame("empty", new Vector2(0, 0), 80)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                WalkSound = "",
                PortraitPath = "ember_portrait",
                SpriteDimensions = new Vector2(878, 287),
                DamageTextOffset = new Vector2(0, -190),
                EmitterOffset = new Vector2(140, -10),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -70),
                HitTime = 300,
                RangedHitTime = 300,
                BoardScale = .48f,
                MapScale = .5f,
                SpeedFactor = 1.4f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddEntAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ent_idle_left_1", 150),
                    new AnimationFrame("ent_idle_left_2", 150),
                    new AnimationFrame("ent_idle_left_3", 150),
                    new AnimationFrame("ent_idle_left_4", 150),
                    new AnimationFrame("ent_idle_left_5", 150),
                    new AnimationFrame("ent_idle_left_6", 150),
                    new AnimationFrame("ent_idle_left_7", 150),
                    new AnimationFrame("ent_idle_left_8", 150)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ent_idle_left_1", 150),
                    new AnimationFrame("ent_idle_left_2", 150),
                    new AnimationFrame("ent_idle_left_3", 150),
                    new AnimationFrame("ent_idle_left_4", 150),
                    new AnimationFrame("ent_idle_left_5", 150),
                    new AnimationFrame("ent_idle_left_6", 150),
                    new AnimationFrame("ent_idle_left_7", 150),
                    new AnimationFrame("ent_idle_left_8", 150)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ent_run_left_1", new Vector2(0, 0), new Vector2(-23, 0), 100),
                    new AnimationFrame("ent_run_left_2", new Vector2(0, 0), new Vector2(-52 , 0), 100),
                    new AnimationFrame("ent_run_left_3", new Vector2(0, 0), new Vector2(-50, 0), 100),
                    new AnimationFrame("ent_run_left_4", new Vector2(0, 0), new Vector2(-58, 0), 100),
                    new AnimationFrame("ent_run_left_5", new Vector2(0, 0), new Vector2(-6, 0), 100),
                    new AnimationFrame("ent_run_left_6", new Vector2(0, 0), new Vector2(-9, 0), 100),
                    new AnimationFrame("ent_run_left_7", new Vector2(0, 0), new Vector2(-10, 0), 100),
                    new AnimationFrame("ent_run_left_8", new Vector2(0, 0), new Vector2(-17, 0), 100)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ent_run_left_1", new Vector2(0, 0), new Vector2(23, 0), 100),
                    new AnimationFrame("ent_run_left_2", new Vector2(0, 0), new Vector2(52, 0), 100),
                    new AnimationFrame("ent_run_left_3", new Vector2(0, 0), new Vector2(50, 0), 100),
                    new AnimationFrame("ent_run_left_4", new Vector2(0, 0), new Vector2(58, 0), 100),
                    new AnimationFrame("ent_run_left_5", new Vector2(0, 0), new Vector2(6, 0), 100),
                    new AnimationFrame("ent_run_left_6", new Vector2(0, 0), new Vector2(9, 0), 100),
                    new AnimationFrame("ent_run_left_7", new Vector2(0, 0), new Vector2(10, 0), 100),
                    new AnimationFrame("ent_run_left_8", new Vector2(0, 0), new Vector2(17, 0), 100)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ent_run_left_1", new Vector2(0, 0), new Vector2(0, -23), 100),
                    new AnimationFrame("ent_run_left_2", new Vector2(0, 0), new Vector2(0, -52), 100),
                    new AnimationFrame("ent_run_left_3", new Vector2(0, 0), new Vector2(0, -50), 100),
                    new AnimationFrame("ent_run_left_4", new Vector2(0, 0), new Vector2(0, -58), 100),
                    new AnimationFrame("ent_run_left_5", new Vector2(0, 0), new Vector2(0, -6), 100),
                    new AnimationFrame("ent_run_left_6", new Vector2(0, 0), new Vector2(0, -9), 100),
                    new AnimationFrame("ent_run_left_7", new Vector2(0, 0), new Vector2(0, -10), 100),
                    new AnimationFrame("ent_run_left_8", new Vector2(0, 0), new Vector2(0, -17), 100)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ent_run_left_1", new Vector2(0, 0), new Vector2(0, 23), 100),
                    new AnimationFrame("ent_run_left_2", new Vector2(0, 0), new Vector2(0, 52), 100),
                    new AnimationFrame("ent_run_left_3", new Vector2(0, 0), new Vector2(0, 50), 100),
                    new AnimationFrame("ent_run_left_4", new Vector2(0, 0), new Vector2(0, 58), 100),
                    new AnimationFrame("ent_run_left_5", new Vector2(0, 0), new Vector2(0, 6), 100),
                    new AnimationFrame("ent_run_left_6", new Vector2(0, 0), new Vector2(0, 9), 100),
                    new AnimationFrame("ent_run_left_7", new Vector2(0, 0), new Vector2(0, 10), 100),
                    new AnimationFrame("ent_run_left_8", new Vector2(0, 0), new Vector2(0, 17), 100)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ent_attack_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("ent_attack_left_2", new Vector2(0, 0), 120),
                    new AnimationFrame("ent_attack_left_3", new Vector2(0, 0), 120),
                    new AnimationFrame("ent_attack_left_4", new Vector2(0, 0), 120),
                    new AnimationFrame("ent_attack_left_5", new Vector2(-100, 0), 100),
                    new AnimationFrame("ent_attack_left_6", new Vector2(-200, 0), 100) { Key = "hit" },
                    new AnimationFrame("ent_attack_left_7", new Vector2(-200, 0), 100),
                    new AnimationFrame("ent_attack_left_8", new Vector2(-200, 0), 100),
                    new AnimationFrame("ent_attack_left_9", new Vector2(-100, 0), 120),
                    new AnimationFrame("ent_attack_left_10", new Vector2(0, 0), 120)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ent_attack_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("ent_attack_left_2", new Vector2(0, 0), 120),
                    new AnimationFrame("ent_attack_left_3", new Vector2(0, 0), 120),
                    new AnimationFrame("ent_attack_left_4", new Vector2(0, 0), 120),
                    new AnimationFrame("ent_attack_left_5", new Vector2(-100, 0), 100),
                    new AnimationFrame("ent_attack_left_6", new Vector2(-200, 0), 100) { Key = "hit" },
                    new AnimationFrame("ent_attack_left_7", new Vector2(-200, 0), 100),
                    new AnimationFrame("ent_attack_left_8", new Vector2(-200, 0), 100),
                    new AnimationFrame("ent_attack_left_9", new Vector2(-100, 0), 120),
                    new AnimationFrame("ent_attack_left_10", new Vector2(0, 0), 120)
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ent_attack_left_1", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_attack_left_2", new Vector2(40, -30), 100),
                    new AnimationFrame("ent_attack_left_3", new Vector2(80, -60), 100),
                    new AnimationFrame("ent_attack_left_4", new Vector2(80, -60), 100),
                    new AnimationFrame("ent_attack_left_5", new Vector2(80, -60), 80),
                    new AnimationFrame("ent_attack_left_6", new Vector2(80, -60), 80),
                    new AnimationFrame("ent_attack_left_7", new Vector2(80, -60), 80) { Key = "hit" },
                    new AnimationFrame("ent_attack_left_8", new Vector2(80, -60), 100),
                    new AnimationFrame("ent_attack_left_9", new Vector2(80, -30), 100),
                    new AnimationFrame("ent_attack_left_10", new Vector2(40, -30), 100)
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ent_attack_left_1", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_attack_left_2", new Vector2(40, 30), 100),
                    new AnimationFrame("ent_attack_left_3", new Vector2(80, 60), 100),
                    new AnimationFrame("ent_attack_left_4", new Vector2(80, 60), 100),
                    new AnimationFrame("ent_attack_left_5", new Vector2(80, 60), 80),
                    new AnimationFrame("ent_attack_left_6", new Vector2(80, 60), 80),
                    new AnimationFrame("ent_attack_left_7", new Vector2(80, 60), 80) { Key = "hit" },
                    new AnimationFrame("ent_attack_left_8", new Vector2(80, 60), 100),
                    new AnimationFrame("ent_attack_left_9", new Vector2(80, 30), 100),
                    new AnimationFrame("ent_attack_left_10", new Vector2(40, 30), 100)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ent_death_left_1", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_2", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_3", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_4", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_5", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_6", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_7", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_8", new Vector2(0, 0), 100)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ent_death_left_1", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_2", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_3", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_4", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_5", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_6", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_7", new Vector2(0, 0), 100),
                    new AnimationFrame("ent_death_left_8", new Vector2(0, 0), 100)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                WalkSound = "",
                PortraitPath = "ent_portrait",
                SpriteDimensions = new Vector2(1075, 560),
                DamageTextOffset = new Vector2(0, -500),
                EmitterOffset = new Vector2(140, -10),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                HitTime = 300,
                RangedHitTime = 300,
                BoardScale = .28f,
                MapScale = .22f,
                SpeedFactor = 1.4f,
                PencilIntensity = .8f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddRockGolemAnimationSystem(Character character)
        {
            AddGolemAnimationSystem(character);
        }

        static void AddLunarGuardianAnimationSystem(Character character)
        {
            AddNoviceAnimationSystem(character);
        }

        static void AddLunarRangerAnimationSystem(Character character)
        {
            AddRangerAnimationSystem(character);
        }

        static void AddGhostPirateAnimationSystem(Character character)
        {
            AddHero0AnimationSystem(character);
        }

        static void AddGhostCrewAnimationSystem(Character character)
        {
            AddHalfSkeletonAnimationSystem(character);
        }

        static void AddMouseAnimationSystem(Character character)
        {
            string keyPrefix = Random.Next(2) == 0 ? "" : "dark";

            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame(keyPrefix + "mouse_idle_left_1", 600),
                    new AnimationFrame(keyPrefix + "mouse_idle_left_2", 187),
                    new AnimationFrame(keyPrefix + "mouse_idle_left_3", 187),
                    new AnimationFrame(keyPrefix + "mouse_idle_left_4", 187)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame(keyPrefix + "mouse_idle_left_1", 600),
                    new AnimationFrame(keyPrefix + "mouse_idle_left_2", 187),
                    new AnimationFrame(keyPrefix + "mouse_idle_left_3", 187),
                    new AnimationFrame(keyPrefix + "mouse_idle_left_4", 187)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame(keyPrefix + "mouse_walk_right_1", new Vector2(0, 0), new Vector2(-40, 0), 40),
                    new AnimationFrame(keyPrefix + "mouse_walk_right_2", new Vector2(0, 0), new Vector2(-40, 0), 40),
                    new AnimationFrame(keyPrefix + "mouse_walk_right_3", new Vector2(0, 0), new Vector2(-24, 0), 30),
                    new AnimationFrame(keyPrefix + "mouse_walk_right_4", new Vector2(0, 0), new Vector2(-24, 0), 30)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.E,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame(keyPrefix + "mouse_walk_right_1", new Vector2(0, 0), new Vector2(40, 0), 40),
                    new AnimationFrame(keyPrefix + "mouse_walk_right_2", new Vector2(0, 0), new Vector2(40, 0), 40),
                    new AnimationFrame(keyPrefix + "mouse_walk_right_3", new Vector2(0, 0), new Vector2(24, 0), 30),
                    new AnimationFrame(keyPrefix + "mouse_walk_right_4", new Vector2(0, 0), new Vector2(24, 0), 30)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame(keyPrefix + "mouse_walk_up_1", new Vector2(0, 0), new Vector2(0, -40), 40),
                    new AnimationFrame(keyPrefix + "mouse_walk_up_2", new Vector2(0, 0), new Vector2(0, -40), 40),
                    new AnimationFrame(keyPrefix + "mouse_walk_up_3", new Vector2(0, 0), new Vector2(0, -24), 30),
                    new AnimationFrame(keyPrefix + "mouse_walk_up_4", new Vector2(0, 0), new Vector2(0, -24), 30)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame(keyPrefix + "mouse_walk_down_1", new Vector2(0, 0), new Vector2(0, 40), 40),
                    new AnimationFrame(keyPrefix + "mouse_walk_down_2", new Vector2(0, 0), new Vector2(0, 40), 40),
                    new AnimationFrame(keyPrefix + "mouse_walk_down_3", new Vector2(0, 0), new Vector2(0, 24), 30),
                    new AnimationFrame(keyPrefix + "mouse_walk_down_4", new Vector2(0, 0), new Vector2(0, 24), 30)
                }
            };
            // Attack Left
            //AnimationSequence AttackLeft = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame(keyPrefix + "mouse_idle_left_1", 600)
            //    }
            //};
            //// Attack Right
            //AnimationSequence AttackRight = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Flipped = true,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame(keyPrefix + "mouse_idle_left_1", 600)
            //    }
            //};
            //// Die Left
            //AnimationSequence DieLeft = new StaticAnimationSequence
            //{
            //    Source = character,
            //    AddOffset = true,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame(keyPrefix + "mouse_idle_left_1", 600)
            //    }
            //};
            //// Die Right
            //AnimationSequence DieRight = new StaticAnimationSequence
            //{
            //    Source = character,
            //    AddOffset = true,
            //    Flipped = true,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame(keyPrefix + "mouse_idle_left_1", 600)
            //    }
            //};

            character.AnimationSystem = new AnimationSystem
            {
                //IdleLeft = IdleLeft,
                //IdleRight = IdleRight,
                //WalkLeft = WalkLeft,
                //WalkRight = WalkRight,
                //WalkUp = WalkUp,
                //WalkDown = WalkDown,
                //AttackLeft = AttackLeft,
                //AttackRight = AttackRight,
                //DieLeft = DieLeft,
                //DieRight = DieRight,
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                WalkSound = "",
                SpriteDimensions = new Vector2(36, 38),
                DamageTextOffset = new Vector2(0, -80),
                EmitterOffset = new Vector2(100, -20),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                BoardScale = 1f,
                MapScale = 1f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            //character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            //character.AnimationSystem.Animations["attack_right"] = AttackRight;
            //character.AnimationSystem.Animations["die_left"] = DieLeft;
            //character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddRatAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("rat_idle_left_1", 187),
                    new AnimationFrame("rat_idle_left_2", 187),
                    new AnimationFrame("rat_idle_left_3", 187),
                    new AnimationFrame("rat_idle_left_4", 187)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("rat_idle_left_1", 187),
                    new AnimationFrame("rat_idle_left_2", 187),
                    new AnimationFrame("rat_idle_left_3", 187),
                    new AnimationFrame("rat_idle_left_4", 187)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("rat_walk_left_1", new Vector2(-150, 72), new Vector2(-85, 0), 80),
                    new AnimationFrame("rat_walk_left_2", new Vector2(-150, 72), new Vector2(-125, 0), 80),
                    new AnimationFrame("rat_walk_left_3", new Vector2(-150, 72), new Vector2(-72, 0), 80),
                    new AnimationFrame("rat_walk_left_4", new Vector2(-150, 72), new Vector2(-75, 0), 80),
                    new AnimationFrame("rat_walk_left_5", new Vector2(-150, 72), new Vector2(-77, 0), 80),
                    new AnimationFrame("rat_walk_left_6", new Vector2(-150, 72), new Vector2(-60, 0), 80),
                    new AnimationFrame("rat_walk_left_7", new Vector2(-150, 72), new Vector2(-95, 0), 80)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("rat_walk_left_1", new Vector2(-150, 72), new Vector2(85, 0), 80),
                    new AnimationFrame("rat_walk_left_2", new Vector2(-150, 72), new Vector2(125, 0), 80),
                    new AnimationFrame("rat_walk_left_3", new Vector2(-150, 72), new Vector2(72, 0), 80),
                    new AnimationFrame("rat_walk_left_4", new Vector2(-150, 72), new Vector2(75, 0), 80),
                    new AnimationFrame("rat_walk_left_5", new Vector2(-150, 72), new Vector2(77, 0), 80),
                    new AnimationFrame("rat_walk_left_6", new Vector2(-150, 72), new Vector2(60, 0), 80),
                    new AnimationFrame("rat_walk_left_7", new Vector2(-150, 72), new Vector2(95, 0), 80)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("rat_walk_left_1", new Vector2(-150, 72), new Vector2(0, -85 * .75f), 80),
                    new AnimationFrame("rat_walk_left_2", new Vector2(-150, 72), new Vector2(0, -125 * .75f), 80),
                    new AnimationFrame("rat_walk_left_3", new Vector2(-150, 72), new Vector2(0, -72 * .75f), 80),
                    new AnimationFrame("rat_walk_left_4", new Vector2(-150, 72), new Vector2(0, -75 * .75f), 80),
                    new AnimationFrame("rat_walk_left_5", new Vector2(-150, 72), new Vector2(0, -77 * .75f), 80),
                    new AnimationFrame("rat_walk_left_6", new Vector2(-150, 72), new Vector2(0, -60 * .75f), 80),
                    new AnimationFrame("rat_walk_left_7", new Vector2(-150, 72), new Vector2(0, -95 * .75f), 80)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("rat_walk_left_1", new Vector2(-150, 72), new Vector2(0, 85 * .75f), 80),
                    new AnimationFrame("rat_walk_left_2", new Vector2(-150, 72), new Vector2(0, 125 * .75f), 80),
                    new AnimationFrame("rat_walk_left_3", new Vector2(-150, 72), new Vector2(0, 72 * .75f), 80),
                    new AnimationFrame("rat_walk_left_4", new Vector2(-150, 72), new Vector2(0, 75 * .75f), 80),
                    new AnimationFrame("rat_walk_left_5", new Vector2(-150, 72), new Vector2(0, 77 * .75f), 80),
                    new AnimationFrame("rat_walk_left_6", new Vector2(-150, 72), new Vector2(0, 60 * .75f), 80),
                    new AnimationFrame("rat_walk_left_7", new Vector2(-150, 72), new Vector2(0, 95 * .75f), 80)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("rat_attack_left_1", new Vector2(-309, -14), 120),
                    new AnimationFrame("rat_attack_left_2", new Vector2(-309, -14), 120),
                    new AnimationFrame("rat_attack_left_3", new Vector2(-309, -14), 120) { Key = "hit" },
                    new AnimationFrame("rat_attack_left_4", new Vector2(-309, -14), 120),
                    new AnimationFrame("rat_attack_left_5", new Vector2(-309, -14), 120),
                    new AnimationFrame("rat_attack_left_6", new Vector2(-309, -14), 120),
                    new AnimationFrame("rat_attack_left_7", new Vector2(-309, -14), 150),
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("rat_attack_left_1", new Vector2(-309, -14), 120),
                    new AnimationFrame("rat_attack_left_2", new Vector2(-309, -14), 120),
                    new AnimationFrame("rat_attack_left_3", new Vector2(-309, -14), 120) { Key = "hit" },
                    new AnimationFrame("rat_attack_left_4", new Vector2(-309, -14), 120),
                    new AnimationFrame("rat_attack_left_5", new Vector2(-309, -14), 120),
                    new AnimationFrame("rat_attack_left_6", new Vector2(-309, -14), 120),
                    new AnimationFrame("rat_attack_left_7", new Vector2(-309, -14), 150),
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("rat_attack_left_1", new Vector2(-309 + 60, -14 - 60), 120),
                    new AnimationFrame("rat_attack_left_2", new Vector2(-309 + 280, -14 - 160), 120),
                    new AnimationFrame("rat_attack_left_3", new Vector2(-309 + 350, -14 - 220), 120) { Key = "hit" },
                    new AnimationFrame("rat_attack_left_4", new Vector2(-309 + 350, -14 - 180), 120),
                    new AnimationFrame("rat_attack_left_5", new Vector2(-309 + 225, -14 - 120), 120),
                    new AnimationFrame("rat_attack_left_6", new Vector2(-309 + 120, -14 - 80), 120),
                    new AnimationFrame("rat_attack_left_7", new Vector2(-309, -14), 150),
                    //new AnimationFrame("rat_attack_left_1", new Vector2((-309), (-14 - 60)), 120),
                    //new AnimationFrame("rat_attack_left_2", new Vector2((-309), (-14 - 160)), 120),
                    //new AnimationFrame("rat_attack_left_3", new Vector2((-309), (-14 - 220)), 120) { Key = "hit" },
                    //new AnimationFrame("rat_attack_left_4", new Vector2((-309), (-14 - 180)), 120),
                    //new AnimationFrame("rat_attack_left_5", new Vector2((-309), (-14 - 120)), 120),
                    //new AnimationFrame("rat_attack_left_6", new Vector2((-309), (-14 - 80)), 120),
                    //new AnimationFrame("rat_attack_left_7", new Vector2((-309), (-14)), 150),
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("rat_attack_left_1", new Vector2(-309 + 60, -14 + 60), 120),
                    new AnimationFrame("rat_attack_left_2", new Vector2(-309 + 280, -14 + 120), 120),
                    new AnimationFrame("rat_attack_left_3", new Vector2(-309 + 350, -14 + 220), 120) { Key = "hit" },
                    new AnimationFrame("rat_attack_left_4", new Vector2(-309 + 350, -14 + 180), 120),
                    new AnimationFrame("rat_attack_left_5", new Vector2(-309 + 225, -14 + 120), 120),
                    new AnimationFrame("rat_attack_left_6", new Vector2(-309 + 120, -14 + 80), 120),
                    new AnimationFrame("rat_attack_left_7", new Vector2(-309, -14), 150),
                    //new AnimationFrame("rat_attack_left_1", new Vector2((-309), (-14 + 60)), 120),
                    //new AnimationFrame("rat_attack_left_2", new Vector2((-309), (-14 + 120)), 120),
                    //new AnimationFrame("rat_attack_left_3", new Vector2((-309), (-14 + 220)), 120) { Key = "hit" },
                    //new AnimationFrame("rat_attack_left_4", new Vector2((-309), (-14 + 180)), 120),
                    //new AnimationFrame("rat_attack_left_5", new Vector2((-309), (-14 + 120)), 120),
                    //new AnimationFrame("rat_attack_left_6", new Vector2((-309), (-14 + 80)), 120),
                    //new AnimationFrame("rat_attack_left_7", new Vector2((-309), (-14)), 150),
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("rat_death_left_1", new Vector2(-53, -23), 150),
                    new AnimationFrame("rat_death_left_2", new Vector2(-53, -23), 200),
                    new AnimationFrame("rat_death_left_3", new Vector2(-53, -23), 350),
                    new AnimationFrame("rat_death_left_4", new Vector2(-53, -23), 200),
                    new AnimationFrame("rat_death_left_5", new Vector2(-53, -23), 250)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("rat_death_left_1", new Vector2(-53, -23), 150),
                    new AnimationFrame("rat_death_left_2", new Vector2(-53, -23), 200),
                    new AnimationFrame("rat_death_left_3", new Vector2(-53, -23), 350),
                    new AnimationFrame("rat_death_left_4", new Vector2(-53, -23), 200),
                    new AnimationFrame("rat_death_left_5", new Vector2(-53, -23), 250)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                WalkSound = "",
                PortraitPath = "rat_portrait",
                SpriteDimensions = new Vector2(453, 315),
                DamageTextOffset = new Vector2(0, -340),
                EmitterOffset = new Vector2(100, 10),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -160),
                BoardScale = .25f,
                MapScale = .24f,
                ShadowScale = .75f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddBiggestRatAnimationSystem(Character character)
        {
            AddRatAnimationSystem(character);
            character.AnimationSystem.BoardScale = .35f;
            character.AnimationSystem.MapScale = .33f;
        }

        static void AddImpAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_idle_left_1", 120),
                    new AnimationFrame("imp_idle_left_2", 120),
                    new AnimationFrame("imp_idle_left_3", 120),
                    new AnimationFrame("imp_idle_left_4", 120)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_idle_left_1", 120),
                    new AnimationFrame("imp_idle_left_2", 120),
                    new AnimationFrame("imp_idle_left_3", 120),
                    new AnimationFrame("imp_idle_left_4", 120)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_run_left_1", new Vector2(0, 0), new Vector2(-69, 0), 40),
                    new AnimationFrame("imp_run_left_2", new Vector2(0, 0), new Vector2(-126, 0), 100),
                    new AnimationFrame("imp_run_left_3", new Vector2(0, 0), new Vector2(-30, 0), 40),
                    new AnimationFrame("imp_run_left_4", new Vector2(0, 0), new Vector2(-16, 0), 40),
                    new AnimationFrame("imp_run_left_5", new Vector2(0, 0), new Vector2(-10, 0), 40),
                    new AnimationFrame("imp_run_left_6", new Vector2(0, 0), new Vector2(-96, 0), 60),
                    new AnimationFrame("imp_run_left_7", new Vector2(0, 0), new Vector2(-54, 0), 40),
                    new AnimationFrame("imp_run_left_8", new Vector2(0, 0), new Vector2(-27, 0), 40),
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_run_left_1", new Vector2(0, 0), new Vector2(69, 0), 40),
                    new AnimationFrame("imp_run_left_2", new Vector2(0, 0), new Vector2(126, 0), 100),
                    new AnimationFrame("imp_run_left_3", new Vector2(0, 0), new Vector2(30, 0), 40),
                    new AnimationFrame("imp_run_left_4", new Vector2(0, 0), new Vector2(16, 0), 40),
                    new AnimationFrame("imp_run_left_5", new Vector2(0, 0), new Vector2(10, 0), 40),
                    new AnimationFrame("imp_run_left_6", new Vector2(0, 0), new Vector2(96, 0), 60),
                    new AnimationFrame("imp_run_left_7", new Vector2(0, 0), new Vector2(54, 0), 40),
                    new AnimationFrame("imp_run_left_8", new Vector2(0, 0), new Vector2(27, 0), 40),
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_run_left_1", new Vector2(0, 0), new Vector2(0, -69), 40),
                    new AnimationFrame("imp_run_left_2", new Vector2(0, 0), new Vector2(0, -126), 100),
                    new AnimationFrame("imp_run_left_3", new Vector2(0, 0), new Vector2(0, -30), 40),
                    new AnimationFrame("imp_run_left_4", new Vector2(0, 0), new Vector2(0, -16), 40),
                    new AnimationFrame("imp_run_left_5", new Vector2(0, 0), new Vector2(0, -10), 40),
                    new AnimationFrame("imp_run_left_6", new Vector2(0, 0), new Vector2(0, -96), 60),
                    new AnimationFrame("imp_run_left_7", new Vector2(0, 0), new Vector2(0, -54), 40),
                    new AnimationFrame("imp_run_left_8", new Vector2(0, 0), new Vector2(0, -27), 40),
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_run_left_1", new Vector2(0, 0), new Vector2(0, 69), 40),
                    new AnimationFrame("imp_run_left_2", new Vector2(0, 0), new Vector2(0, 126), 100),
                    new AnimationFrame("imp_run_left_3", new Vector2(0, 0), new Vector2(0, 30), 40),
                    new AnimationFrame("imp_run_left_4", new Vector2(0, 0), new Vector2(0, 16), 40),
                    new AnimationFrame("imp_run_left_5", new Vector2(0, 0), new Vector2(0, 10), 40),
                    new AnimationFrame("imp_run_left_6", new Vector2(0, 0), new Vector2(0, 96), 60),
                    new AnimationFrame("imp_run_left_7", new Vector2(0, 0), new Vector2(0, 54), 40),
                    new AnimationFrame("imp_run_left_8", new Vector2(0, 0), new Vector2(0, 27), 40),
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_attack_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_2", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_3", new Vector2(0, 0), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("imp_attack_left_4", new Vector2(80, 0), 120),
                    new AnimationFrame("imp_attack_left_5", new Vector2(80, 0), 120) { Key = "hit" },
                    new AnimationFrame("imp_attack_left_6", new Vector2(80, 0), 120) { Key = "hit" },
                    new AnimationFrame("imp_attack_left_7", new Vector2(80, 0), 120),
                    new AnimationFrame("imp_attack_left_8", new Vector2(40, 0), 120),
                    new AnimationFrame("imp_attack_left_9", new Vector2(0, 0), 120)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_attack_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_2", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_3", new Vector2(0, 0), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("imp_attack_left_4", new Vector2(-80, 0), 120),
                    new AnimationFrame("imp_attack_left_5", new Vector2(-80, 0), 120) { Key = "hit" },
                    new AnimationFrame("imp_attack_left_6", new Vector2(-80, 0), 120) { Key = "hit" },
                    new AnimationFrame("imp_attack_left_7", new Vector2(-80, 0), 120),
                    new AnimationFrame("imp_attack_left_8", new Vector2(-40, 0), 120),
                    new AnimationFrame("imp_attack_left_9", new Vector2(0, 0), 120)
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_attack_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_2", new Vector2(100, -80), 120),
                    new AnimationFrame("imp_attack_left_3", new Vector2(100, -80), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("imp_attack_left_4", new Vector2(100, -80), 120),
                    new AnimationFrame("imp_attack_left_5", new Vector2(100, -80), 120) { Key = "hit" },
                    new AnimationFrame("imp_attack_left_6", new Vector2(100, -80), 120) { Key = "hit" },
                    new AnimationFrame("imp_attack_left_7", new Vector2(100, -80), 120),
                    new AnimationFrame("imp_attack_left_8", new Vector2(50, -40), 120),
                    new AnimationFrame("imp_attack_left_9", new Vector2(0, 0), 120)
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_attack_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_2", new Vector2(100, 80), 120),
                    new AnimationFrame("imp_attack_left_3", new Vector2(100, 80), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("imp_attack_left_4", new Vector2(100, 80), 120),
                    new AnimationFrame("imp_attack_left_5", new Vector2(100, 80), 120) { Key = "hit" },
                    new AnimationFrame("imp_attack_left_6", new Vector2(100, 80), 120) { Key = "hit" },
                    new AnimationFrame("imp_attack_left_7", new Vector2(100, 80), 120),
                    new AnimationFrame("imp_attack_left_8", new Vector2(50, 40), 120),
                    new AnimationFrame("imp_attack_left_9", new Vector2(0, 0), 120)
                }
            };
            // Cast Left
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_attack_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_2", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_3", new Vector2(0, 0), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("imp_attack_left_4", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_5", new Vector2(0, 0), 120) { Key = "hit" },
                    new AnimationFrame("imp_attack_left_6", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_7", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_8", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_9", new Vector2(0, 0), 120)
                }
            };
            // Cast Right
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_attack_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_2", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_3", new Vector2(0, 0), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("imp_attack_left_4", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_5", new Vector2(0, 0), 120) { Key = "hit" },
                    new AnimationFrame("imp_attack_left_6", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_7", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_8", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_attack_left_9", new Vector2(0, 0), 120)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_death_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_death_left_2", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_death_left_3", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_death_left_4", new Vector2(0, 0), 80) { Key = "removeStroke" },
                    new AnimationFrame("imp_death_left_5", new Vector2(0, 0), 80),
                    new AnimationFrame("imp_death_left_6", new Vector2(0, 0), 80),
                    new AnimationFrame("imp_death_left_7", new Vector2(0, 0), 80),
                    new AnimationFrame("imp_death_left_8", new Vector2(0, 0), 80),
                    new AnimationFrame("imp_death_left_9", new Vector2(0, 0), 80),
                    new AnimationFrame("imp_death_left_10", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_death_left_11", new Vector2(0, 0), 600)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("imp_death_left_1", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_death_left_2", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_death_left_3", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_death_left_4", new Vector2(0, 0), 80) { Key = "removeStroke" },
                    new AnimationFrame("imp_death_left_5", new Vector2(0, 0), 80),
                    new AnimationFrame("imp_death_left_6", new Vector2(0, 0), 80),
                    new AnimationFrame("imp_death_left_7", new Vector2(0, 0), 80),
                    new AnimationFrame("imp_death_left_8", new Vector2(0, 0), 80),
                    new AnimationFrame("imp_death_left_9", new Vector2(0, 0), 80),
                    new AnimationFrame("imp_death_left_10", new Vector2(0, 0), 120),
                    new AnimationFrame("imp_death_left_11", new Vector2(0, 0), 600)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "sword_attack",
                MeleeHitSound = "take_hit",
                WalkSound = "",
                PortraitPath = "imp_portrait",
                SpriteDimensions = new Vector2(895, 420),
                DamageTextOffset = new Vector2(0, -345),
                EmitterOffset = new Vector2(120, -20),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -120),
                HitTime = 200,
                BoardScale = .3f,
                MapScale = .3f,
                PencilIntensity = 1.1f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddAxeAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("axe_idle_left_1", 187),
                    new AnimationFrame("axe_idle_left_2", 187),
                    new AnimationFrame("axe_idle_left_3", 187),
                    new AnimationFrame("axe_idle_left_4", 187),
                    new AnimationFrame("axe_idle_left_5", 187),
                    new AnimationFrame("axe_idle_left_6", 187),
                    new AnimationFrame("axe_idle_left_7", 187),
                    new AnimationFrame("axe_idle_left_8", 187)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("axe_idle_left_1", 187),
                    new AnimationFrame("axe_idle_left_2", 187),
                    new AnimationFrame("axe_idle_left_3", 187),
                    new AnimationFrame("axe_idle_left_4", 187),
                    new AnimationFrame("axe_idle_left_5", 187),
                    new AnimationFrame("axe_idle_left_6", 187),
                    new AnimationFrame("axe_idle_left_7", 187),
                    new AnimationFrame("axe_idle_left_8", 187)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("axe_run_left_1", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("axe_run_left_2", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("axe_run_left_3", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("axe_run_left_4", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("axe_run_left_5", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("axe_run_left_6", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("axe_run_left_7", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("axe_run_left_8", new Vector2(0, 0), new Vector2(-75, 0), 150)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("axe_run_left_1", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("axe_run_left_2", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("axe_run_left_3", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("axe_run_left_4", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("axe_run_left_5", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("axe_run_left_6", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("axe_run_left_7", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("axe_run_left_8", new Vector2(0, 0), new Vector2(75, 0), 150)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("axe_run_left_1", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("axe_run_left_2", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("axe_run_left_3", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("axe_run_left_4", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("axe_run_left_5", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("axe_run_left_6", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("axe_run_left_7", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("axe_run_left_8", new Vector2(0, 0), new Vector2(0, -75), 150)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("axe_run_left_1", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("axe_run_left_2", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("axe_run_left_3", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("axe_run_left_4", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("axe_run_left_5", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("axe_run_left_6", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("axe_run_left_7", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("axe_run_left_8", new Vector2(0, 0), new Vector2(0, 75), 150)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("axe_attack_left_1", new Vector2(-75, -59), 120),
                    new AnimationFrame("axe_attack_left_2", new Vector2(-75, -59), 120),
                    new AnimationFrame("axe_attack_left_3", new Vector2(-75, -59), 120),
                    new AnimationFrame("axe_attack_left_4", new Vector2(-75, -59), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("axe_attack_left_5", new Vector2(-75, -59), 120) { Key = "hit" },
                    new AnimationFrame("axe_attack_left_6", new Vector2(-75, -59), 120),
                    new AnimationFrame("axe_attack_left_7", new Vector2(-75, -59), 120),
                    new AnimationFrame("axe_attack_left_8", new Vector2(-75, -59), 120)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("axe_attack_left_1", new Vector2(-75, -59), 120),
                    new AnimationFrame("axe_attack_left_2", new Vector2(-75, -59), 120),
                    new AnimationFrame("axe_attack_left_3", new Vector2(-75, -59), 120),
                    new AnimationFrame("axe_attack_left_4", new Vector2(-75, -59), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("axe_attack_left_5", new Vector2(-75, -59), 120) { Key = "hit" },
                    new AnimationFrame("axe_attack_left_6", new Vector2(-75, -59), 120),
                    new AnimationFrame("axe_attack_left_7", new Vector2(-75, -59), 120),
                    new AnimationFrame("axe_attack_left_8", new Vector2(-75, -59), 120)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("axe_death_left_1", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_2", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_3", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_4", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_5", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_6", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_7", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_8", new Vector2(-42, -74), 50) { Key = "slide" }
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("axe_death_left_1", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_2", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_3", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_4", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_5", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_6", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_7", new Vector2(-42, -74), 50),
                    new AnimationFrame("axe_death_left_8", new Vector2(-42, -74), 50) { Key = "slide" }
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "sword_attack",
                MeleeHitSound = "sword_hit",
                PortraitPath = "axe_portrait",
                SpriteDimensions = new Vector2(480, 480),
                DamageTextOffset = new Vector2(0, -465),
                EmitterOffset = new Vector2(100, -20),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                BoardScale = .34f,
                MapScale = .31f,
                PencilIntensity = 2f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddHatchetAnimationSystem(Character character)
        {
            AddAxeAnimationSystem(character);
            character.AnimationSystem.BoardScale = .32f;
            character.AnimationSystem.MapScale = .32f;
        }

        static void AddCleaverAnimationSystem(Character character)
        {
            AddAxeAnimationSystem(character);
            character.AnimationSystem.BoardScale = .36f;
            character.AnimationSystem.MapScale = .36f;
        }

        static void AddSwordAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sword_idle_left_1", 187),
                    new AnimationFrame("sword_idle_left_2", 187),
                    new AnimationFrame("sword_idle_left_3", 187),
                    new AnimationFrame("sword_idle_left_4", 187),
                    new AnimationFrame("sword_idle_left_5", 187),
                    new AnimationFrame("sword_idle_left_6", 187),
                    new AnimationFrame("sword_idle_left_7", 187),
                    new AnimationFrame("sword_idle_left_8", 187)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sword_idle_left_1", 187),
                    new AnimationFrame("sword_idle_left_2", 187),
                    new AnimationFrame("sword_idle_left_3", 187),
                    new AnimationFrame("sword_idle_left_4", 187),
                    new AnimationFrame("sword_idle_left_5", 187),
                    new AnimationFrame("sword_idle_left_6", 187),
                    new AnimationFrame("sword_idle_left_7", 187),
                    new AnimationFrame("sword_idle_left_8", 187)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sword_run_left_1", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("sword_run_left_2", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("sword_run_left_3", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("sword_run_left_4", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("sword_run_left_5", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("sword_run_left_6", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("sword_run_left_7", new Vector2(0, 0), new Vector2(-75, 0), 150),
                    new AnimationFrame("sword_run_left_8", new Vector2(0, 0), new Vector2(-75, 0), 150)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sword_run_left_1", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("sword_run_left_2", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("sword_run_left_3", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("sword_run_left_4", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("sword_run_left_5", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("sword_run_left_6", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("sword_run_left_7", new Vector2(0, 0), new Vector2(75, 0), 150),
                    new AnimationFrame("sword_run_left_8", new Vector2(0, 0), new Vector2(75, 0), 150)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sword_run_left_1", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("sword_run_left_2", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("sword_run_left_3", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("sword_run_left_4", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("sword_run_left_5", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("sword_run_left_6", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("sword_run_left_7", new Vector2(0, 0), new Vector2(0, -75), 150),
                    new AnimationFrame("sword_run_left_8", new Vector2(0, 0), new Vector2(0, -75), 150)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sword_run_left_1", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("sword_run_left_2", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("sword_run_left_3", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("sword_run_left_4", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("sword_run_left_5", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("sword_run_left_6", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("sword_run_left_7", new Vector2(0, 0), new Vector2(0, 75), 150),
                    new AnimationFrame("sword_run_left_8", new Vector2(0, 0), new Vector2(0, 75), 150)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sword_attack_left_1", new Vector2(-16, -9), 120),
                    new AnimationFrame("sword_attack_left_2", new Vector2(-16, -9), 120),
                    new AnimationFrame("sword_attack_left_3", new Vector2(-16, -9), 120),
                    new AnimationFrame("sword_attack_left_4", new Vector2(-480, -9), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("sword_attack_left_5", new Vector2(-550, -9), 120) { Key = "hit" },
                    new AnimationFrame("sword_attack_left_6", new Vector2(-420, -9), 120),
                    new AnimationFrame("sword_attack_left_7", new Vector2(-320, -9), 120),
                    new AnimationFrame("sword_attack_left_8", new Vector2(-120, -9), 120)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sword_attack_left_1", new Vector2(-16, -9), 120),
                    new AnimationFrame("sword_attack_left_2", new Vector2(-16, -9), 120),
                    new AnimationFrame("sword_attack_left_3", new Vector2(-16, -9), 120),
                    new AnimationFrame("sword_attack_left_4", new Vector2(-480, -9), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("sword_attack_left_5", new Vector2(-550, -9), 120) { Key = "hit" },
                    new AnimationFrame("sword_attack_left_6", new Vector2(-420, -9), 120),
                    new AnimationFrame("sword_attack_left_7", new Vector2(-320, -9), 120),
                    new AnimationFrame("sword_attack_left_8", new Vector2(-120, -9), 120)
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sword_attack_left_1", new Vector2(-16, -9), 120),
                    new AnimationFrame("sword_attack_left_2", new Vector2(-16, -9), 120),
                    new AnimationFrame("sword_attack_left_3", new Vector2(-16, -9), 120),
                    new AnimationFrame("sword_attack_left_4", new Vector2(-16, -80), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("sword_attack_left_5", new Vector2(-16, -150), 120) { Key = "hit" },
                    new AnimationFrame("sword_attack_left_6", new Vector2(-16, -120), 120),
                    new AnimationFrame("sword_attack_left_7", new Vector2(-16, -60), 120),
                    new AnimationFrame("sword_attack_left_8", new Vector2(-16, -9), 120)
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sword_attack_left_1", new Vector2(-16, -9), 120),
                    new AnimationFrame("sword_attack_left_2", new Vector2(-16, -9), 120),
                    new AnimationFrame("sword_attack_left_3", new Vector2(-16, -9), 120),
                    new AnimationFrame("sword_attack_left_4", new Vector2(-16, 80), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("sword_attack_left_5", new Vector2(-16, 150), 120) { Key = "hit" },
                    new AnimationFrame("sword_attack_left_6", new Vector2(-16, 120), 120),
                    new AnimationFrame("sword_attack_left_7", new Vector2(-16, 60), 120),
                    new AnimationFrame("sword_attack_left_8", new Vector2(-16, -9), 120)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "sword_attack",
                MeleeHitSound = "sword_hit",
                PortraitPath = "sword_portrait",
                SpriteDimensions = new Vector2(623, 623),
                DamageTextOffset = new Vector2(0, -648),
                EmitterOffset = new Vector2(100, -20),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -320),
                BoardScale = .27f,
                MapScale = .22f,
                PencilIntensity = 2f
            };
            character.AnimationSystem.DeathFadeDelay += 1200;
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
        }

        static void AddBladeAnimationSystem(Character character)
        {
            AddSwordAnimationSystem(character);
            character.AnimationSystem.BoardScale = .25f;
            character.AnimationSystem.MapScale = .23f;
        }

        static void AddScimitarAnimationSystem(Character character)
        {
            AddSwordAnimationSystem(character);
            character.AnimationSystem.BoardScale = .29f;
            character.AnimationSystem.MapScale = .24f;
        }

        static void AddSaberAnimationSystem(Character character)
        {
            AddSwordAnimationSystem(character);
            character.AnimationSystem.BoardScale = .31f;
            character.AnimationSystem.MapScale = .25f;
        }

        static void AddPersonalAssisstantAnimationSystem(Character character)
        {
            AddDaggerAnimationSystem(character);
            character.AnimationSystem.BoardScale = .15f;
            character.AnimationSystem.MapScale = .15f;
        }

        static void AddDaggerAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dagger_idle_left_1", 187),
                    new AnimationFrame("dagger_idle_left_2", 187),
                    new AnimationFrame("dagger_idle_left_3", 187),
                    new AnimationFrame("dagger_idle_left_4", 187),
                    new AnimationFrame("dagger_idle_left_5", 187),
                    new AnimationFrame("dagger_idle_left_6", 187),
                    new AnimationFrame("dagger_idle_left_7", 187),
                    new AnimationFrame("dagger_idle_left_8", 187)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dagger_idle_left_1", 187),
                    new AnimationFrame("dagger_idle_left_2", 187),
                    new AnimationFrame("dagger_idle_left_3", 187),
                    new AnimationFrame("dagger_idle_left_4", 187),
                    new AnimationFrame("dagger_idle_left_5", 187),
                    new AnimationFrame("dagger_idle_left_6", 187),
                    new AnimationFrame("dagger_idle_left_7", 187),
                    new AnimationFrame("dagger_idle_left_8", 187)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dagger_run_left_1", new Vector2(0, 0), new Vector2(0, 0), 100),
                    new AnimationFrame("dagger_run_left_2", new Vector2(0, 0), new Vector2(0, 0), 100),
                    new AnimationFrame("dagger_run_left_3", new Vector2(0, 0), new Vector2(-30, 0), 60),
                    new AnimationFrame("dagger_run_left_4", new Vector2(0, 0), new Vector2(-200, 0), 60),
                    new AnimationFrame("dagger_run_left_5", new Vector2(0, 0), new Vector2(-200, 0), 60),
                    new AnimationFrame("dagger_run_left_6", new Vector2(0, 0), new Vector2(-200, 0), 60),
                    new AnimationFrame("dagger_run_left_7", new Vector2(0, 0), new Vector2(-200, 0), 60),
                    new AnimationFrame("dagger_run_left_8", new Vector2(0, 0), new Vector2(-200, 0), 60),
                    new AnimationFrame("dagger_run_left_9", new Vector2(0, 0), new Vector2(-200, 0), 60),
                    new AnimationFrame("dagger_run_left_10", new Vector2(0, 0), new Vector2(-200, 0), 60),
                    new AnimationFrame("dagger_run_left_11", new Vector2(0, 0), new Vector2(-70, 0), 150),
                    new AnimationFrame("dagger_run_left_12", new Vector2(0, 0), new Vector2(-10, 0), 150)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dagger_run_left_1", new Vector2(0, 0), new Vector2(0, 0), 100),
                    new AnimationFrame("dagger_run_left_2", new Vector2(0, 0), new Vector2(0, 0), 100),
                    new AnimationFrame("dagger_run_left_3", new Vector2(0, 0), new Vector2(30, 0), 60),
                    new AnimationFrame("dagger_run_left_4", new Vector2(0, 0), new Vector2(200, 0), 60),
                    new AnimationFrame("dagger_run_left_5", new Vector2(0, 0), new Vector2(200, 0), 60),
                    new AnimationFrame("dagger_run_left_6", new Vector2(0, 0), new Vector2(200, 0), 60),
                    new AnimationFrame("dagger_run_left_7", new Vector2(0, 0), new Vector2(200, 0), 60),
                    new AnimationFrame("dagger_run_left_8", new Vector2(0, 0), new Vector2(200, 0), 60),
                    new AnimationFrame("dagger_run_left_9", new Vector2(0, 0), new Vector2(200, 0), 60),
                    new AnimationFrame("dagger_run_left_10", new Vector2(0, 0), new Vector2(200, 0), 60),
                    new AnimationFrame("dagger_run_left_11", new Vector2(0, 0), new Vector2(70, 0), 150),
                    new AnimationFrame("dagger_run_left_12", new Vector2(0, 0), new Vector2(10, 0), 150)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dagger_run_left_1", new Vector2(0, 0), new Vector2(0, 0), 100),
                    new AnimationFrame("dagger_run_left_2", new Vector2(0, 0), new Vector2(0, 0), 100),
                    new AnimationFrame("dagger_run_left_3", new Vector2(0, 0), new Vector2(0, -30), 60),
                    new AnimationFrame("dagger_run_left_4", new Vector2(0, 0), new Vector2(0, -200), 60),
                    new AnimationFrame("dagger_run_left_5", new Vector2(0, 0), new Vector2(0, -200), 60),
                    new AnimationFrame("dagger_run_left_6", new Vector2(0, 0), new Vector2(0, -200), 60),
                    new AnimationFrame("dagger_run_left_7", new Vector2(0, 0), new Vector2(0, -200), 60),
                    new AnimationFrame("dagger_run_left_8", new Vector2(0, 0), new Vector2(0, -200), 60),
                    new AnimationFrame("dagger_run_left_9", new Vector2(0, 0), new Vector2(0, -200), 60),
                    new AnimationFrame("dagger_run_left_10", new Vector2(0, 0), new Vector2(0, -200), 60),
                    new AnimationFrame("dagger_run_left_11", new Vector2(0, 0), new Vector2(0, -70), 150),
                    new AnimationFrame("dagger_run_left_12", new Vector2(0, 0), new Vector2(0, -10), 150)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dagger_run_left_1", new Vector2(0, 0), new Vector2(0, 0), 100),
                    new AnimationFrame("dagger_run_left_2", new Vector2(0, 0), new Vector2(0, 0), 100),
                    new AnimationFrame("dagger_run_left_3", new Vector2(0, 0), new Vector2(0, 30), 60),
                    new AnimationFrame("dagger_run_left_4", new Vector2(0, 0), new Vector2(0, 200), 60),
                    new AnimationFrame("dagger_run_left_5", new Vector2(0, 0), new Vector2(0, 200), 60),
                    new AnimationFrame("dagger_run_left_6", new Vector2(0, 0), new Vector2(0, 200), 60),
                    new AnimationFrame("dagger_run_left_7", new Vector2(0, 0), new Vector2(0, 200), 60),
                    new AnimationFrame("dagger_run_left_8", new Vector2(0, 0), new Vector2(0, 200), 60),
                    new AnimationFrame("dagger_run_left_9", new Vector2(0, 0), new Vector2(0, 200), 60),
                    new AnimationFrame("dagger_run_left_10", new Vector2(0, 0), new Vector2(0, 200), 60),
                    new AnimationFrame("dagger_run_left_11", new Vector2(0, 0), new Vector2(0, 70), 150),
                    new AnimationFrame("dagger_run_left_12", new Vector2(0, 0), new Vector2(0, 10), 150)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dagger_attack_left_1", new Vector2(-129, -262), 40),
                    new AnimationFrame("dagger_attack_left_2", new Vector2(-129, -262), 40),
                    new AnimationFrame("dagger_attack_left_3", new Vector2(-129, -262), 40),
                    new AnimationFrame("dagger_attack_left_4", new Vector2(-129, -262), 40) { SFXPath = "sword_attack" },
                    new AnimationFrame("dagger_attack_left_5", new Vector2(-213, -262), 40) { Key = "hit" },
                    new AnimationFrame("dagger_attack_left_6", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_7", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_8", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_9", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_10", new Vector2(-313, -262), 40) { SFXPath = "sword_attack" },
                    new AnimationFrame("dagger_attack_left_11", new Vector2(-313, -262), 40) { Key = "hit" },
                    new AnimationFrame("dagger_attack_left_12", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_13", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_14", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_15", new Vector2(-313, -262), 40) { SFXPath = "sword_attack" },
                    new AnimationFrame("dagger_attack_left_16", new Vector2(-313, -262), 40) { Key = "hit" },
                    new AnimationFrame("dagger_attack_left_17", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_18", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_19", new Vector2(-213, -262), 40)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dagger_attack_left_1", new Vector2(-129, -262), 40),
                    new AnimationFrame("dagger_attack_left_2", new Vector2(-129, -262), 40),
                    new AnimationFrame("dagger_attack_left_3", new Vector2(-129, -262), 40),
                    new AnimationFrame("dagger_attack_left_4", new Vector2(-129, -262), 40) { SFXPath = "sword_attack" },
                    new AnimationFrame("dagger_attack_left_5", new Vector2(-213, -262), 40) { Key = "hit" },
                    new AnimationFrame("dagger_attack_left_6", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_7", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_8", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_9", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_10", new Vector2(-313, -262), 40) { SFXPath = "sword_attack" },
                    new AnimationFrame("dagger_attack_left_11", new Vector2(-313, -262), 40) { Key = "hit" },
                    new AnimationFrame("dagger_attack_left_12", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_13", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_14", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_15", new Vector2(-313, -262), 40) { SFXPath = "sword_attack" },
                    new AnimationFrame("dagger_attack_left_16", new Vector2(-313, -262), 40) { Key = "hit" },
                    new AnimationFrame("dagger_attack_left_17", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_18", new Vector2(-313, -262), 40),
                    new AnimationFrame("dagger_attack_left_19", new Vector2(-213, -262), 40)
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dagger_attack_left_1", new Vector2(-129, -262), 40),
                    new AnimationFrame("dagger_attack_left_2", new Vector2(-129, -262), 40),
                    new AnimationFrame("dagger_attack_left_3", new Vector2(-129, -262), 40),
                    new AnimationFrame("dagger_attack_left_4", new Vector2(0, -262), 40) { SFXPath = "sword_attack" },
                    new AnimationFrame("dagger_attack_left_5", new Vector2(120, -262), 40) { Key = "hit" },
                    new AnimationFrame("dagger_attack_left_6", new Vector2(240, -400), 40),
                    new AnimationFrame("dagger_attack_left_7", new Vector2(240, -560), 40),
                    new AnimationFrame("dagger_attack_left_8", new Vector2(240, -560), 40),
                    new AnimationFrame("dagger_attack_left_9", new Vector2(240, -560), 40),
                    new AnimationFrame("dagger_attack_left_10", new Vector2(240, -560), 40) { SFXPath = "sword_attack" },
                    new AnimationFrame("dagger_attack_left_11", new Vector2(240, -560), 40) { Key = "hit" },
                    new AnimationFrame("dagger_attack_left_12", new Vector2(240, -560), 40),
                    new AnimationFrame("dagger_attack_left_13", new Vector2(240, -560), 40),
                    new AnimationFrame("dagger_attack_left_14", new Vector2(240, -560), 40),
                    new AnimationFrame("dagger_attack_left_15", new Vector2(240, -560), 40) { SFXPath = "sword_attack" },
                    new AnimationFrame("dagger_attack_left_16", new Vector2(240, -560), 40) { Key = "hit" },
                    new AnimationFrame("dagger_attack_left_17", new Vector2(240, -560), 40),
                    new AnimationFrame("dagger_attack_left_18", new Vector2(240, -560), 40),
                    new AnimationFrame("dagger_attack_left_19", new Vector2(240, -400), 40),
                    new AnimationFrame("dagger_attack_left_1", new Vector2(0, -262), 40)
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dagger_attack_left_1", new Vector2(-129, -262), 40),
                    new AnimationFrame("dagger_attack_left_2", new Vector2(-129, -262), 40),
                    new AnimationFrame("dagger_attack_left_3", new Vector2(-129, -262), 40),
                    new AnimationFrame("dagger_attack_left_4", new Vector2(0, -262), 40) { SFXPath = "sword_attack" },
                    new AnimationFrame("dagger_attack_left_5", new Vector2(120, -262), 40) { Key = "hit" },
                    new AnimationFrame("dagger_attack_left_6", new Vector2(240, -100), 40),
                    new AnimationFrame("dagger_attack_left_7", new Vector2(240, 50), 40),
                    new AnimationFrame("dagger_attack_left_8", new Vector2(240, 50), 40),
                    new AnimationFrame("dagger_attack_left_9", new Vector2(240, 50), 40),
                    new AnimationFrame("dagger_attack_left_10", new Vector2(240, 50), 40) { SFXPath = "sword_attack" },
                    new AnimationFrame("dagger_attack_left_11", new Vector2(240, 50), 40) { Key = "hit" },
                    new AnimationFrame("dagger_attack_left_12", new Vector2(240, 50), 40),
                    new AnimationFrame("dagger_attack_left_13", new Vector2(240, 50), 40),
                    new AnimationFrame("dagger_attack_left_14", new Vector2(240, 50), 40),
                    new AnimationFrame("dagger_attack_left_15", new Vector2(240, 50), 40) { SFXPath = "sword_attack" },
                    new AnimationFrame("dagger_attack_left_16", new Vector2(240, 50), 40) { Key = "hit" },
                    new AnimationFrame("dagger_attack_left_17", new Vector2(240, 50), 40),
                    new AnimationFrame("dagger_attack_left_18", new Vector2(240, 50), 40),
                    new AnimationFrame("dagger_attack_left_19", new Vector2(240, -100), 40),
                    new AnimationFrame("dagger_attack_left_1", new Vector2(0, -262), 40)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dagger_death_left_1", new Vector2(41, -204), 37),
                    new AnimationFrame("dagger_death_left_2", new Vector2(41, -204), 37),
                    new AnimationFrame("dagger_death_left_3", new Vector2(41, -204), 37),
                    new AnimationFrame("dagger_death_left_4", new Vector2(41, -204), 37),
                    new AnimationFrame("dagger_death_left_5", new Vector2(41, -204), 37),
                    //new AnimationFrame("dagger_death_left_6", new Vector2((41), (-204)), 37),
                    new AnimationFrame("dagger_death_left_7", new Vector2(41, -204), 37),
                    //new AnimationFrame("dagger_death_left_8", new Vector2((41), (-204)), 37),
                    new AnimationFrame("dagger_death_left_9", new Vector2(41, -204), 37),
                    //new AnimationFrame("dagger_death_left_10", new Vector2((41), (-204)), 37),
                    new AnimationFrame("dagger_death_left_11", new Vector2(41, -204), 37),
                    new AnimationFrame("dagger_death_left_12", new Vector2(41, -204), 37),
                    new AnimationFrame("dagger_death_left_13", new Vector2(41, -204), 81),
                    new AnimationFrame("dagger_death_left_14", new Vector2(41, -204), 81),
                    new AnimationFrame("dagger_death_left_15", new Vector2(41, -204), 81),
                    new AnimationFrame("dagger_death_left_16", new Vector2(41, -204), 81),
                    new AnimationFrame("dagger_death_left_17", new Vector2(41, -204), 81)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dagger_death_left_1", new Vector2(41, -204), 37),
                    new AnimationFrame("dagger_death_left_2", new Vector2(41, -204), 37),
                    new AnimationFrame("dagger_death_left_3", new Vector2(41, -204), 37),
                    new AnimationFrame("dagger_death_left_4", new Vector2(41, -204), 37),
                    new AnimationFrame("dagger_death_left_5", new Vector2(41, -204), 37),
                    //new AnimationFrame("dagger_death_left_6", new Vector2((41), (-204)), 37),
                    new AnimationFrame("dagger_death_left_7", new Vector2(41, -204), 37),
                    //new AnimationFrame("dagger_death_left_8", new Vector2((41), (-204)), 37),
                    new AnimationFrame("dagger_death_left_9", new Vector2(41, -204), 37),
                    //new AnimationFrame("dagger_death_left_10", new Vector2((41), (-204)), 37),
                    new AnimationFrame("dagger_death_left_11", new Vector2(41, -204), 37),
                    new AnimationFrame("dagger_death_left_12", new Vector2(41, -204), 37),
                    new AnimationFrame("dagger_death_left_13", new Vector2(41, -204), 81),
                    new AnimationFrame("dagger_death_left_14", new Vector2(41, -204), 81),
                    new AnimationFrame("dagger_death_left_15", new Vector2(41, -204), 81),
                    new AnimationFrame("dagger_death_left_16", new Vector2(41, -204), 81),
                    new AnimationFrame("dagger_death_left_17", new Vector2(41, -204), 81)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "sword_attack",
                MeleeHitSound = "sword_hit",
                PortraitPath = "dagger_portrait",
                SpriteDimensions = new Vector2(658, 658),
                DamageTextOffset = new Vector2(0, -600),
                EmitterOffset = new Vector2(200, -20),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -320),
                BoardScale = .22f,
                MapScale = .22f,
                PencilIntensity = 1.7f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddTomeAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_idle_left_1", 200),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 2), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 6), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 14), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 18), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 20), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 21), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 20), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 18), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 14), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 6), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 2), 150),
                    new AnimationFrame("tome_idle_left_1", 100),
                    new AnimationFrame("tome_idle_left_2", new Vector2(0, 2), 100),
                    new AnimationFrame("tome_idle_left_3", new Vector2(0, 2), 100),
                    new AnimationFrame("tome_idle_left_4", new Vector2(0, 6), 100),
                    new AnimationFrame("tome_idle_left_5", new Vector2(0, 6), 100),
                    new AnimationFrame("tome_idle_left_6", new Vector2(0, 14), 100),
                    new AnimationFrame("tome_idle_left_7", new Vector2(0, 14), 100),
                    new AnimationFrame("tome_idle_left_8", new Vector2(0, 18), 100),
                    new AnimationFrame("tome_idle_left_9", new Vector2(0, 18), 100),
                    new AnimationFrame("tome_idle_left_10", new Vector2(0, 14), 100),
                    new AnimationFrame("tome_idle_left_11", new Vector2(0, 14), 100),
                    new AnimationFrame("tome_idle_left_12", new Vector2(0, 6), 100),
                    new AnimationFrame("tome_idle_left_13", new Vector2(0, 6), 100),
                    new AnimationFrame("tome_idle_left_14", new Vector2(0, 2), 100),
                    new AnimationFrame("tome_idle_left_15", new Vector2(0, 2), 100),
                    new AnimationFrame("tome_idle_left_16", 100),
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_idle_left_1", 200),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 2), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 6), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 14), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 18), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 20), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 21), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 20), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 18), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 14), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 6), 150),
                    new AnimationFrame("tome_idle_left_1", new Vector2(0, 2), 150),
                    new AnimationFrame("tome_idle_left_1", 100),
                    new AnimationFrame("tome_idle_left_2", new Vector2(0, 2), 100),
                    new AnimationFrame("tome_idle_left_3", new Vector2(0, 2), 100),
                    new AnimationFrame("tome_idle_left_4", new Vector2(0, 6), 100),
                    new AnimationFrame("tome_idle_left_5", new Vector2(0, 6), 100),
                    new AnimationFrame("tome_idle_left_6", new Vector2(0, 14), 100),
                    new AnimationFrame("tome_idle_left_7", new Vector2(0, 14), 100),
                    new AnimationFrame("tome_idle_left_8", new Vector2(0, 18), 100),
                    new AnimationFrame("tome_idle_left_9", new Vector2(0, 18), 100),
                    new AnimationFrame("tome_idle_left_10", new Vector2(0, 14), 100),
                    new AnimationFrame("tome_idle_left_11", new Vector2(0, 14), 100),
                    new AnimationFrame("tome_idle_left_12", new Vector2(0, 6), 100),
                    new AnimationFrame("tome_idle_left_13", new Vector2(0, 6), 100),
                    new AnimationFrame("tome_idle_left_14", new Vector2(0, 2), 100),
                    new AnimationFrame("tome_idle_left_15", new Vector2(0, 2), 100),
                    new AnimationFrame("tome_idle_left_16", 100),
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                LoopIndex = 4,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_run_left_1", new Vector2(-31, 68),      new Vector2(-11, 0), 140),
                    new AnimationFrame("tome_run_left_2", new Vector2(-31, 68 - 11), new Vector2(-18, 0), 140),
                    new AnimationFrame("tome_run_left_3", new Vector2(-31, 68 - 22), new Vector2(-22, 0), 120),
                    new AnimationFrame("tome_run_left_4", new Vector2(-31, 68 - 21), new Vector2(-43, 0), 120),
                    new AnimationFrame("tome_run_left_5", new Vector2(-31, 68 - 57), new Vector2(-105, 0), 120),
                    new AnimationFrame("tome_run_left_6", new Vector2(-31, 68 - 57), new Vector2(-85, 0), 120),
                    new AnimationFrame("tome_run_left_7", new Vector2(-31, 68 - 56), new Vector2(-44, 0), 120),
                    new AnimationFrame("tome_run_left_8", new Vector2(-31, 68 - 39), new Vector2(-34, 0), 160),
                    new AnimationFrame("tome_run_left_9", new Vector2(-31, 68 - 33), new Vector2(-41, 0), 160),
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                LoopIndex = 4,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_run_left_1", new Vector2(-31, 68),      new Vector2(11, 0), 140),
                    new AnimationFrame("tome_run_left_2", new Vector2(-31, 68 - 11), new Vector2(18, 0), 140),
                    new AnimationFrame("tome_run_left_3", new Vector2(-31, 68 - 22), new Vector2(22, 0), 120),
                    new AnimationFrame("tome_run_left_4", new Vector2(-31, 68 - 21), new Vector2(43, 0), 120),
                    new AnimationFrame("tome_run_left_5", new Vector2(-31, 68 - 57), new Vector2(105, 0), 120),
                    new AnimationFrame("tome_run_left_6", new Vector2(-31, 68 - 57), new Vector2(85, 0), 120),
                    new AnimationFrame("tome_run_left_7", new Vector2(-31, 68 - 56), new Vector2(44, 0), 120),
                    new AnimationFrame("tome_run_left_8", new Vector2(-31, 68 - 39), new Vector2(34, 0), 160),
                    new AnimationFrame("tome_run_left_9", new Vector2(-31, 68 - 33), new Vector2(41, 0), 160),
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                LoopIndex = 4,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_run_left_1", new Vector2(-31, 68),      new Vector2(0, -11), 140),
                    new AnimationFrame("tome_run_left_2", new Vector2(-31, 68 - 11), new Vector2(0, -18), 140),
                    new AnimationFrame("tome_run_left_3", new Vector2(-31, 68 - 22), new Vector2(0, -22), 120),
                    new AnimationFrame("tome_run_left_4", new Vector2(-31, 68 - 21), new Vector2(0, -43), 120),
                    new AnimationFrame("tome_run_left_5", new Vector2(-31, 68 - 57), new Vector2(0, -105), 120),
                    new AnimationFrame("tome_run_left_6", new Vector2(-31, 68 - 57), new Vector2(0, -85), 120),
                    new AnimationFrame("tome_run_left_7", new Vector2(-31, 68 - 56), new Vector2(0, -44), 120),
                    new AnimationFrame("tome_run_left_8", new Vector2(-31, 68 - 39), new Vector2(0, -34), 160),
                    new AnimationFrame("tome_run_left_9", new Vector2(-31, 68 - 33), new Vector2(0, -41), 160),
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                LoopIndex = 4,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_run_left_1", new Vector2(-31, 68),      new Vector2(0, 11), 140),
                    new AnimationFrame("tome_run_left_2", new Vector2(-31, 68 - 11), new Vector2(0, 18), 140),
                    new AnimationFrame("tome_run_left_3", new Vector2(-31, 68 - 22), new Vector2(0, 22), 120),
                    new AnimationFrame("tome_run_left_4", new Vector2(-31, 68 - 21), new Vector2(0, 43), 120),
                    new AnimationFrame("tome_run_left_5", new Vector2(-31, 68 - 57), new Vector2(0, 105), 120),
                    new AnimationFrame("tome_run_left_6", new Vector2(-31, 68 - 57), new Vector2(0, 85), 120),
                    new AnimationFrame("tome_run_left_7", new Vector2(-31, 68 - 56), new Vector2(0, 44), 120),
                    new AnimationFrame("tome_run_left_8", new Vector2(-31, 68 - 39), new Vector2(0, 34), 160),
                    new AnimationFrame("tome_run_left_9", new Vector2(-31, 68 - 33), new Vector2(0, 41), 160),
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                LoopIndex = 4,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_open_left_1", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_2", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_3", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_4", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_cast_left_1", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_2", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_3", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_4", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_5", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_6", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_7", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_8", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_9", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_10", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_11", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_12", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_13", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_14", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_15", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_16", new Vector2(-3, -11), 80)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Loop = true,
                LoopIndex = 4,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_open_left_1", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_2", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_3", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_4", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_cast_left_1", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_2", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_3", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_4", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_5", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_6", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_7", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_8", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_9", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_10", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_11", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_12", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_13", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_14", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_15", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_16", new Vector2(-3, -11), 80)
                }
            };
            // Casting Left
            AnimationSequence CastingLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                LoopIndex = 4,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_open_left_1", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_2", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_3", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_4", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_cast_left_1", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_2", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_3", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_4", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_5", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_6", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_7", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_8", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_9", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_10", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_11", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_12", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_13", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_14", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_15", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_16", new Vector2(-3, -11), 80)
                }
            };
            // Casting Right
            AnimationSequence CastingRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Loop = true,
                LoopIndex = 4,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_open_left_1", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_2", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_3", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_4", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_cast_left_1", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_2", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_3", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_4", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_5", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_6", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_7", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_8", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_9", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_10", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_11", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_12", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_13", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_14", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_15", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_16", new Vector2(-3, -11), 80)
                }
            };
            // Cast Left end
            AnimationSequence CastLeftEnding = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_open_left_4", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_3", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_2", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_1", new Vector2(-3, -11), 120)
                }
            };
            // Cast Right end
            AnimationSequence CastRightEnding = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_open_left_4", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_3", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_2", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_1", new Vector2(-3, -11), 120)
                }
            };
            // Cast Left end
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_open_left_1", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_2", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_3", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_4", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_cast_left_1", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_2", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_3", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_4", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_5", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_6", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_7", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_8", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_9", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_10", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_11", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_12", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_13", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_14", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_15", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_16", new Vector2(-3, -11), 80) { Key = "hit" },
                    new AnimationFrame("tome_open_left_4", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_3", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_2", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_1", new Vector2(-3, -11), 120)
                }
            };
            // Cast Right end
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_open_left_1", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_2", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_3", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_4", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_cast_left_1", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_2", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_3", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_4", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_5", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_6", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_7", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_8", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_9", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_10", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_11", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_12", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_13", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_14", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_15", new Vector2(-3, -11), 80),
                    new AnimationFrame("tome_cast_left_16", new Vector2(-3, -11), 80) { Key = "hit" },
                    new AnimationFrame("tome_open_left_4", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_3", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_2", new Vector2(-3, -11), 120),
                    new AnimationFrame("tome_open_left_1", new Vector2(-3, -11), 120)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_death_left_1", new Vector2(43, 82), 140),
                    new AnimationFrame("tome_death_left_2", new Vector2(43, 82), 140),
                    new AnimationFrame("tome_death_left_3", new Vector2(43, 82), 140),
                    new AnimationFrame("tome_death_left_4", new Vector2(43, 62), 140) { Key = "pages" },
                    new AnimationFrame("tome_death_left_5", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_6", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_7", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_8", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_9", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_10", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_11", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_12", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_13", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_14", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_15", new Vector2(43, 62), 140),
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("tome_death_left_1", new Vector2(43, 82), 140),
                    new AnimationFrame("tome_death_left_2", new Vector2(43, 82), 140),
                    new AnimationFrame("tome_death_left_3", new Vector2(43, 82), 140),
                    new AnimationFrame("tome_death_left_4", new Vector2(43, 62), 140) { Key = "pages" },
                    new AnimationFrame("tome_death_left_5", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_6", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_7", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_8", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_9", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_10", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_11", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_12", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_13", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_14", new Vector2(43, 62), 140),
                    new AnimationFrame("tome_death_left_15", new Vector2(43, 62), 140),
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "",
                MeleeHitSound = "page_turn",
                PortraitPath = "tome_portrait",
                SpriteDimensions = new Vector2(467, 515),
                DamageTextOffset = new Vector2(0, -425),
                EmitterOffset = new Vector2(140, -80),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -245),
                FadeSpritesOffset = new Vector2(0, 40),
                BoardScale = .32f,
                MapScale = .32f,
                PencilIntensity = 2f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["cast_left"] = CastLeft;
            character.AnimationSystem.Animations["cast_right"] = CastRight;
            character.AnimationSystem.Animations["casting_left"] = CastingLeft;
            character.AnimationSystem.Animations["casting_right"] = CastingRight;
            character.AnimationSystem.Animations["end_cast_left"] = CastLeftEnding;
            character.AnimationSystem.Animations["end_cast_right"] = CastRightEnding;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddArmorAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("armor_idle_left_1", 121),
                    new AnimationFrame("armor_idle_left_2", 121),
                    new AnimationFrame("armor_idle_left_3", 121),
                    new AnimationFrame("armor_idle_left_4", 121),
                    new AnimationFrame("armor_idle_left_5", 121),
                    new AnimationFrame("armor_idle_left_6", 121),
                    new AnimationFrame("armor_idle_left_7", 121),
                    new AnimationFrame("armor_idle_left_8", 121)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("armor_idle_left_1", 121),
                    new AnimationFrame("armor_idle_left_2", 121),
                    new AnimationFrame("armor_idle_left_3", 121),
                    new AnimationFrame("armor_idle_left_4", 121),
                    new AnimationFrame("armor_idle_left_5", 121),
                    new AnimationFrame("armor_idle_left_6", 121),
                    new AnimationFrame("armor_idle_left_7", 121),
                    new AnimationFrame("armor_idle_left_8", 121)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("armor_run_left_1", new Vector2(-24, 12), new Vector2(-19, 0), 80),
                    new AnimationFrame("armor_run_left_2", new Vector2(-24, 12), new Vector2(-17, 0), 80),
                    new AnimationFrame("armor_run_left_3", new Vector2(-24, 12), new Vector2(-38, 0), 80),
                    new AnimationFrame("armor_run_left_4", new Vector2(-24, 12), new Vector2(-33, 0), 80),
                    new AnimationFrame("armor_run_left_5", new Vector2(-24, 12), new Vector2(-23, 0), 80) { SFXPath = "walk_stone" },
                    new AnimationFrame("armor_run_left_6", new Vector2(-24, 12), new Vector2(-25, 0), 80),
                    new AnimationFrame("armor_run_left_7", new Vector2(-24, 12), new Vector2(-17, 0), 80),
                    new AnimationFrame("armor_run_left_8", new Vector2(-24, 12), new Vector2(-16, 0), 80) { SFXPath = "walk_stone" }
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("armor_run_left_1", new Vector2(-24, 12), new Vector2(19, 0), 80),
                    new AnimationFrame("armor_run_left_2", new Vector2(-24, 12), new Vector2(17, 0), 80),
                    new AnimationFrame("armor_run_left_3", new Vector2(-24, 12), new Vector2(38, 0), 80),
                    new AnimationFrame("armor_run_left_4", new Vector2(-24, 12), new Vector2(33, 0), 80),
                    new AnimationFrame("armor_run_left_5", new Vector2(-24, 12), new Vector2(23, 0), 80) { SFXPath = "walk_stone" },
                    new AnimationFrame("armor_run_left_6", new Vector2(-24, 12), new Vector2(25, 0), 80),
                    new AnimationFrame("armor_run_left_7", new Vector2(-24, 12), new Vector2(17, 0), 80),
                    new AnimationFrame("armor_run_left_8", new Vector2(-24, 12), new Vector2(16, 0), 80) { SFXPath = "walk_stone" }
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("armor_run_left_1", new Vector2(-24, 12), new Vector2(0, -19), 80),
                    new AnimationFrame("armor_run_left_2", new Vector2(-24, 12), new Vector2(0, -17), 80),
                    new AnimationFrame("armor_run_left_3", new Vector2(-24, 12), new Vector2(0, -38), 80),
                    new AnimationFrame("armor_run_left_4", new Vector2(-24, 12), new Vector2(0, -33), 80),
                    new AnimationFrame("armor_run_left_5", new Vector2(-24, 12), new Vector2(0, -23), 80) { SFXPath = "walk_stone" },
                    new AnimationFrame("armor_run_left_6", new Vector2(-24, 12), new Vector2(0, -25), 80),
                    new AnimationFrame("armor_run_left_7", new Vector2(-24, 12), new Vector2(0, -17), 80),
                    new AnimationFrame("armor_run_left_8", new Vector2(-24, 12), new Vector2(0, -16), 80) { SFXPath = "walk_stone" }
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("armor_run_left_1", new Vector2(-24, 12), new Vector2(0, 19), 80),
                    new AnimationFrame("armor_run_left_2", new Vector2(-24, 12), new Vector2(0, 17), 80),
                    new AnimationFrame("armor_run_left_3", new Vector2(-24, 12), new Vector2(0, 38), 80),
                    new AnimationFrame("armor_run_left_4", new Vector2(-24, 12), new Vector2(0, 33), 80),
                    new AnimationFrame("armor_run_left_5", new Vector2(-24, 12), new Vector2(0, 23), 80) { SFXPath = "walk_stone" },
                    new AnimationFrame("armor_run_left_6", new Vector2(-24, 12), new Vector2(0, 25), 80),
                    new AnimationFrame("armor_run_left_7", new Vector2(-24, 12), new Vector2(0, 17), 80),
                    new AnimationFrame("armor_run_left_8", new Vector2(-24, 12), new Vector2(0, 16), 80) { SFXPath = "walk_stone" }
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("armor_attack_left_1", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_2", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_3", new Vector2(-182, -167), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("armor_attack_left_4", new Vector2(-182, -167), 120) { Key = "hit" },
                    new AnimationFrame("armor_attack_left_5", new Vector2(-182, -167), 240),
                    new AnimationFrame("armor_attack_left_6", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_7", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_8", new Vector2(-182, -167), 120)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("armor_attack_left_1", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_2", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_3", new Vector2(-182, -167), 120) { SFXPath = "sword_attack" },
                    new AnimationFrame("armor_attack_left_4", new Vector2(-182, -167), 120) { Key = "hit" },
                    new AnimationFrame("armor_attack_left_5", new Vector2(-182, -167), 240),
                    new AnimationFrame("armor_attack_left_6", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_7", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_8", new Vector2(-182, -167), 120)
                }
            };
            // Cast Left
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("armor_attack_left_1", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_2", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_3", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_4", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_5", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_6", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_7", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_8", new Vector2(-182, -167), 120)
                }
            };
            // Cast Right
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("armor_attack_left_1", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_2", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_3", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_4", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_5", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_6", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_7", new Vector2(-182, -167), 120),
                    new AnimationFrame("armor_attack_left_8", new Vector2(-182, -167), 120)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("empty", new Vector2(0, 0), 10000),
                    new AnimationFrame("armor_death_piece1_1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece1_2", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece1_3", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece1_4", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece1_5", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece1_6", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece1_2-1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece1_3-1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece1_4-1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece1_5-1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece1_6-1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece1_7-1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece1_8-1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece2_1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece2_2", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece2_3", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece2_4", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece2_5", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece2_6", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece2_7", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece2_8", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece3_1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece3_2", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece3_3", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece3_4", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece3_5", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece3_6", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece3_7", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece4_1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece4_2", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece4_3", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece4_4", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece4_5", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece4_6", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece4_7", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece4_8", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece4_9", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece5_1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece5_2", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece5_3", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece5_4", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece5_5", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece5_6", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece5_7", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece5_8", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece6_1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece6_2", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece6_3", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece6_4", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece6_5", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece6_6", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece6_7", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece6_8", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece7_1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece7_2", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece7_3", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece7_4", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece7_5", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece7_6", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece7_7", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece7_8", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece8_1", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece8_2", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece8_3", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece8_4", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece8_5", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece8_6", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece8_7", new Vector2(0, 0), 0),
                    new AnimationFrame("armor_death_piece8_8", new Vector2(0, 0), 0),
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("empty", new Vector2(0, 0), 2000),
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "sword_attack",
                MeleeHitSound = "armor_hit",
                WalkSound = "",
                PortraitPath = "armor_portrait",
                PlayArmorDeath = true,
                SpriteDimensions = new Vector2(512, 512),
                DamageTextOffset = new Vector2(0, -540),
                EmitterOffset = new Vector2(200, -20),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -270),
                FadeSpritesOffset = new Vector2(0, -20),
                DeathFadeDelay = -400,
                BoardScale = .32f,
                MapScale = .26f
            };
            character.AnimationSystem.DeathFadeDelay += 1400;
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddGoldIdolAnimationSystem(Character character)
        {
            AddArmorAnimationSystem(character);
            character.AnimationSystem.BoardScale = .15f;
            character.AnimationSystem.MapScale = .14f;
            character.AnimationSystem.DamageTextOffset = new Vector2(0, -600);
        }

        static void AddLivingStatueAnimationSystem(Character character)
        {
            AddArmorAnimationSystem(character);
        }

        static void AddUrnAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("urn_cast_1", 187)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("urn_cast_1", 187)
                }
            };
            // Cast Left
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("urn_cast_1", 120),
                    new AnimationFrame("urn_cast_2", 120),
                    new AnimationFrame("urn_cast_3", 120) { Key = "hit" },
                    new AnimationFrame("urn_cast_4", 120)
                }
            };
            // Cast Right
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("urn_cast_1", 120),
                    new AnimationFrame("urn_cast_2", 120),
                    new AnimationFrame("urn_cast_3", 120) { Key = "hit" },
                    new AnimationFrame("urn_cast_4", 120)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("urn_death_1", new Vector2(-118, -143), 150),
                    new AnimationFrame("urn_death_2", new Vector2(-118, -143), 150),
                    new AnimationFrame("urn_death_3", new Vector2(-118, -143), 150),
                    new AnimationFrame("urn_death_4", new Vector2(-118, -143), 150)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("urn_death_1", new Vector2(-118, -143), 150),
                    new AnimationFrame("urn_death_2", new Vector2(-118, -143), 150),
                    new AnimationFrame("urn_death_3", new Vector2(-118, -143), 150),
                    new AnimationFrame("urn_death_4", new Vector2(-118, -143), 150)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                //IdleLeft = IdleLeft,
                //IdleRight = IdleRight,
                //WalkLeft = WalkLeft,
                //WalkRight = WalkRight,
                //WalkUp = WalkUp,
                //WalkDown = WalkDown,
                //AttackLeft = AttackLeft,
                //AttackRight = AttackRight,
                //CastLeft = CastLeft,
                //CastRight = CastRight,
                //DieLeft = DieLeft,
                //DieRight = DieRight,
                MeleeAttackSound = "",
                MeleeHitSound = "sword_hit",
                PortraitPath = "urn_portrait",
                SpriteDimensions = new Vector2(266, 348),
                DamageTextOffset = new Vector2(0, -300),
                EmitterOffset = new Vector2(100, -20),
                SmokeOffset = new Vector2(-150, 20),
                SpectralOffset = new Vector2(0, 20),
                CenterOffset = new Vector2(0, -200),
                DeathFadeDelay = 1000,
                BoardScale = .35f,
                MapScale = .35f,
                StrokeSize = 1,
                PencilIntensity = 1.8f
            };
            character.AnimationSystem.DeathFadeDelay += 1400;
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["cast_left"] = CastLeft;
            character.AnimationSystem.Animations["cast_right"] = CastRight;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddVaseAnimationSystem(Character character)
        {
            AddUrnAnimationSystem(character);
        }

        static void AddCryptAnimationSystem(Character character)
        {
            AddUrnAnimationSystem(character);
            // Idle Left
            //AnimationSequence IdleLeft = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("crypt_frame", 187)
            //    }
            //};
            //// Idle Right
            //AnimationSequence IdleRight = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Flipped = true,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("crypt_frame", 187)
            //    }
            //};
            //// Walk Left
            //AnimationSequence WalkLeft = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("crypt_frame", 187)
            //    }
            //};
            //// Walk Right
            //AnimationSequence WalkRight = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("crypt_frame", 187)
            //    }
            //};
            //// Walk Up
            //AnimationSequence WalkUp = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("crypt_frame", 187)
            //    }
            //};
            //// Walk Down
            //AnimationSequence WalkDown = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("crypt_frame", 187)
            //    }
            //};
            //// Attack Left
            //AnimationSequence AttackLeft = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("crypt_frame", 187) { Key = "hit" }
            //    }
            //};
            //// Attack Right
            //AnimationSequence AttackRight = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("crypt_frame", 187) { Key = "hit" }
            //    }
            //};
            //// Cast Left
            //AnimationSequence CastLeft = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("crypt_frame", 187) { Key = "hit" }
            //    }
            //};
            //// Cast Right
            //AnimationSequence CastRight = new StaticAnimationSequence
            //{
            //    Source = character,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("crypt_frame", 187) { Key = "hit" }
            //    }
            //};
            //// Die Left
            //AnimationSequence DieLeft = new StaticAnimationSequence
            //{
            //    Source = character,
            //    AddOffset = true,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("crypt_frame", 187)
            //    }
            //};
            //// Die Right
            //AnimationSequence DieRight = new StaticAnimationSequence
            //{
            //    Source = character,
            //    AddOffset = true,
            //    Flipped = true,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("crypt_frame", 187)
            //    }
            //};

            //character.AnimationSystem = new AnimationSystem()
            //{
            //    //IdleLeft = IdleLeft,
            //    //IdleRight = IdleRight,
            //    //WalkLeft = WalkLeft,
            //    //WalkRight = WalkRight,
            //    //WalkUp = WalkUp,
            //    //WalkDown = WalkDown,
            //    //AttackLeft = AttackLeft,
            //    //AttackRight = AttackRight,
            //    //CastLeft = CastLeft,
            //    //CastRight = CastRight,
            //    //DieLeft = DieLeft,
            //    //DieRight = DieRight,
            //    MeleeAttackSound = "",
            //    MeleeHitSound = "sword_hit",
            //    PortraitPath = "crypt_portrait",
            //    SpriteDimensions = new Vector2(102, 113),
            //    DamageTextOffset = new Vector2(0, (-150)),
            //    EmitterOffset = new Vector2((100), (-20)),
            //    SmokeOffset = new Vector2((-150), (20)),
            //    CenterOffset = new Vector2(0, (-200)),
            //    BoardScale = 1f,
            //    MapScale = 1f
            //};
        }

        static void AddStarlightObeliskAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("starlight_obelisk_frame", 187)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("starlight_obelisk_frame", 187)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("starlight_obelisk_frame", 187)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("starlight_obelisk_frame", 187)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("starlight_obelisk_frame", 187)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("starlight_obelisk_frame", 187)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("starlight_obelisk_frame", 187),
                    new AnimationFrame("starlight_obelisk_frame", 187) { Key = "hit" }
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("starlight_obelisk_frame", 187),
                    new AnimationFrame("starlight_obelisk_frame", 187) { Key = "hit" }
                }
            };
            // Cast Left
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("starlight_obelisk_frame", 187),
                    new AnimationFrame("starlight_obelisk_frame", 187) { Key = "hit" }
                }
            };
            // Cast Right
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("starlight_obelisk_frame", 187),
                    new AnimationFrame("starlight_obelisk_frame", 187) { Key = "hit" }
                }
            };
            // Die Left
            //AnimationSequence DieLeft = new StaticAnimationSequence
            //{
            //    Source = character,
            //    AddOffset = true,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("starlight_obelisk_frame", 187)
            //    }
            //};
            //// Die Right
            //AnimationSequence DieRight = new StaticAnimationSequence
            //{
            //    Source = character,
            //    AddOffset = true,
            //    Flipped = true,
            //    Frames = new List<AnimationFrame>()
            //    {
            //        new AnimationFrame("starlight_obelisk_frame", 187)
            //    }
            //};

            character.AnimationSystem = new AnimationSystem
            {
                //IdleLeft = IdleLeft,
                //IdleRight = IdleRight,
                //WalkLeft = WalkLeft,
                //WalkRight = WalkRight,
                //WalkUp = WalkUp,
                //WalkDown = WalkDown,
                //AttackLeft = AttackLeft,
                //AttackRight = AttackRight,
                //CastLeft = CastLeft,
                //CastRight = CastRight,
                //DieLeft = DieLeft,
                //DieRight = DieRight,
                MeleeAttackSound = "",
                MeleeHitSound = "sword_hit",
                PortraitPath = "starlight_portrait",
                SpriteDimensions = new Vector2(21, 106),
                DamageTextOffset = new Vector2(0, -130),
                EmitterOffset = new Vector2(0, -100),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, 0),
                BoardScale = 1f,
                MapScale = 1f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["cast_left"] = CastLeft;
            character.AnimationSystem.Animations["cast_right"] = CastRight;
            //character.AnimationSystem.Animations["die_left"] = DieLeft;
            //character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddNoviceAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_idle_1", 201),
                    new AnimationFrame("novice_idle_2", 201),
                    new AnimationFrame("novice_idle_3", 201),
                    new AnimationFrame("novice_idle_4", 250)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_idle_1", 201),
                    new AnimationFrame("novice_idle_2", 201),
                    new AnimationFrame("novice_idle_3", 201),
                    new AnimationFrame("novice_idle_4", 250)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_walk_1", new Vector2(-79, -35), new Vector2(-16, 0), 100) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_2", new Vector2(-79, -35), new Vector2(-20, 0), 100),
                    new AnimationFrame("novice_walk_3", new Vector2(-79, -35), new Vector2(-32, 0), 40),
                    new AnimationFrame("novice_walk_4", new Vector2(-79, -35), new Vector2(-11, 0), 40),
                    new AnimationFrame("novice_walk_5", new Vector2(-79, -35), new Vector2(-10, 0), 40) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_6", new Vector2(-79, -35), new Vector2(-24, 0), 40),
                    new AnimationFrame("novice_walk_7", new Vector2(-79, -35), new Vector2(-32, 0), 100),
                    new AnimationFrame("novice_walk_8", new Vector2(-79, -35), new Vector2(-31, 0), 100),
                    new AnimationFrame("novice_walk_9", new Vector2(-79, -35), new Vector2(-57, 0), 100),
                    new AnimationFrame("novice_walk_10", new Vector2(-79, -35), new Vector2(-25, 0), 40),
                    new AnimationFrame("novice_walk_11", new Vector2(-79, -35), new Vector2(-17, 0), 40),
                    new AnimationFrame("novice_walk_12", new Vector2(-79, -35), new Vector2(-23, 0), 100)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Direction = Direction.E,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_walk_1", new Vector2(-79, -35), new Vector2(16, 0), 100) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_2", new Vector2(-79, -35), new Vector2(20, 0), 100),
                    new AnimationFrame("novice_walk_3", new Vector2(-79, -35), new Vector2(32, 0), 40),
                    new AnimationFrame("novice_walk_4", new Vector2(-79, -35), new Vector2(11, 0), 40),
                    new AnimationFrame("novice_walk_5", new Vector2(-79, -35), new Vector2(10, 0), 40) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_6", new Vector2(-79, -35), new Vector2(24, 0), 40),
                    new AnimationFrame("novice_walk_7", new Vector2(-79, -35), new Vector2(32, 0), 100),
                    new AnimationFrame("novice_walk_8", new Vector2(-79, -35), new Vector2(31, 0), 100),
                    new AnimationFrame("novice_walk_9", new Vector2(-79, -35), new Vector2(57, 0), 100),
                    new AnimationFrame("novice_walk_10", new Vector2(-79, -35), new Vector2(25, 0), 40),
                    new AnimationFrame("novice_walk_11", new Vector2(-79, -35), new Vector2(17, 0), 40),
                    new AnimationFrame("novice_walk_12", new Vector2(-79, -35), new Vector2(23, 0), 100)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_walk_1", new Vector2(-79, -35), new Vector2(0, -16), 100) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_2", new Vector2(-79, -35), new Vector2(0, -20), 100),
                    new AnimationFrame("novice_walk_3", new Vector2(-79, -35), new Vector2(0, -32), 40),
                    new AnimationFrame("novice_walk_4", new Vector2(-79, -35), new Vector2(0, -11), 40),
                    new AnimationFrame("novice_walk_5", new Vector2(-79, -35), new Vector2(0, -10), 40) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_6", new Vector2(-79, -35), new Vector2(0, -24), 40),
                    new AnimationFrame("novice_walk_7", new Vector2(-79, -35), new Vector2(0, -32), 100),
                    new AnimationFrame("novice_walk_8", new Vector2(-79, -35), new Vector2(0, -31), 100),
                    new AnimationFrame("novice_walk_9", new Vector2(-79, -35), new Vector2(0, -57), 100),
                    new AnimationFrame("novice_walk_10", new Vector2(-79, -35), new Vector2(0, -25), 40),
                    new AnimationFrame("novice_walk_11", new Vector2(-79, -35), new Vector2(0, -17), 40),
                    new AnimationFrame("novice_walk_12", new Vector2(-79, -35), new Vector2(0, -23), 100)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_walk_1", new Vector2(-79, -35), new Vector2(0, 16), 100) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_2", new Vector2(-79, -35), new Vector2(0, 20), 100),
                    new AnimationFrame("novice_walk_3", new Vector2(-79, -35), new Vector2(0, 32), 40),
                    new AnimationFrame("novice_walk_4", new Vector2(-79, -35), new Vector2(0, 11), 40),
                    new AnimationFrame("novice_walk_5", new Vector2(-79, -35), new Vector2(0, 10), 40) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_6", new Vector2(-79, -35), new Vector2(0, 24), 40),
                    new AnimationFrame("novice_walk_7", new Vector2(-79, -35), new Vector2(0, 32), 100),
                    new AnimationFrame("novice_walk_8", new Vector2(-79, -35), new Vector2(0, 31), 100),
                    new AnimationFrame("novice_walk_9", new Vector2(-79, -35), new Vector2(0, 57), 100),
                    new AnimationFrame("novice_walk_10", new Vector2(-79, -35), new Vector2(0, 25), 40),
                    new AnimationFrame("novice_walk_11", new Vector2(-79, -35), new Vector2(0, 17), 40),
                    new AnimationFrame("novice_walk_12", new Vector2(-79, -35), new Vector2(0, 23), 100)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_attack_1", new Vector2(-795, -187), 100),
                    new AnimationFrame("novice_attack_2", new Vector2(-795 + 100, -187), 100),
                    new AnimationFrame("novice_attack_3", new Vector2(-795 + 150, -187), 120),
                    new AnimationFrame("novice_attack_4", new Vector2(-795 + 200, -187), 200),
                    new AnimationFrame("novice_attack_5", new Vector2(-795 + 250, -187), 80) { SFXPath = "sword_attack" },
                    new AnimationFrame("novice_attack_6", new Vector2(-795 + 300, -187), 80) { Key = "hit" },
                    new AnimationFrame("novice_attack_7", new Vector2(-795 + 300, -187), 120),
                    new AnimationFrame("novice_attack_8", new Vector2(-795 + 300, -187), 200),
                    new AnimationFrame("novice_attack_9", new Vector2(-795 + 150, -187), 100),
                    new AnimationFrame("novice_attack_10", new Vector2(-795, -187), 100)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                Flipped = true,
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_attack_1", new Vector2(-795, -187), 100),
                    new AnimationFrame("novice_attack_2", new Vector2(-795 + 100, -187), 100),
                    new AnimationFrame("novice_attack_3", new Vector2(-795 + 150, -187), 120),
                    new AnimationFrame("novice_attack_4", new Vector2(-795 + 200, -187), 200),
                    new AnimationFrame("novice_attack_5", new Vector2(-795 + 250, -187), 80) { SFXPath = "sword_attack" },
                    new AnimationFrame("novice_attack_6", new Vector2(-795 + 300, -187), 80) { Key = "hit" },
                    new AnimationFrame("novice_attack_7", new Vector2(-795 + 300, -187), 120),
                    new AnimationFrame("novice_attack_8", new Vector2(-795 + 300, -187), 200),
                    new AnimationFrame("novice_attack_9", new Vector2(-795 + 150, -187), 100),
                    new AnimationFrame("novice_attack_10", new Vector2(-795, -187), 100)
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_attack_1", new Vector2(-795, -187), 100),
                    new AnimationFrame("novice_attack_2", new Vector2(-795 + 100, -187 - 50), 100),
                    new AnimationFrame("novice_attack_3", new Vector2(-795 + 100, -187 - 100), 120),
                    new AnimationFrame("novice_attack_4", new Vector2(-795 + 150, -187 - 150), 200),
                    new AnimationFrame("novice_attack_5", new Vector2(-795 + 500, -187 - 200), 80) { SFXPath = "sword_attack" },
                    new AnimationFrame("novice_attack_6", new Vector2(-795 + 700, -187 - 300), 80) { Key = "hit" },
                    new AnimationFrame("novice_attack_7", new Vector2(-795 + 700, -187 - 300), 120),
                    new AnimationFrame("novice_attack_8", new Vector2(-795 + 700, -187 - 300), 200),
                    new AnimationFrame("novice_attack_9", new Vector2(-795 + 300, -187 - 100), 100),
                    new AnimationFrame("novice_attack_10", new Vector2(-795, -187), 100)
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_attack_1", new Vector2(-795, -187), 100),
                    new AnimationFrame("novice_attack_2", new Vector2(-795 + 100, -187 + 50), 100),
                    new AnimationFrame("novice_attack_3", new Vector2(-795 + 100, -187 + 100), 120),
                    new AnimationFrame("novice_attack_4", new Vector2(-795 + 150, -187 + 150), 200),
                    new AnimationFrame("novice_attack_5", new Vector2(-795 + 500, -187 + 200), 80) { SFXPath = "sword_attack" },
                    new AnimationFrame("novice_attack_6", new Vector2(-795 + 700, -187 + 300), 80) { Key = "hit" },
                    new AnimationFrame("novice_attack_7", new Vector2(-795 + 700, -187 + 300), 120),
                    new AnimationFrame("novice_attack_8", new Vector2(-795 + 700, -187 + 300), 200),
                    new AnimationFrame("novice_attack_9", new Vector2(-795 + 300, -187 + 100), 100),
                    new AnimationFrame("novice_attack_10", new Vector2(-795, -187), 100)
                }
            };
            // Cast Left
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_attack_1", new Vector2(-795, -187), 100),
                    new AnimationFrame("novice_attack_2", new Vector2(-795, -187), 100),
                    new AnimationFrame("novice_attack_3", new Vector2(-795, -187), 120),
                    new AnimationFrame("novice_attack_4", new Vector2(-795, -187), 200),
                    new AnimationFrame("novice_attack_5", new Vector2(-795, -187), 80) { SFXPath = "sword_attack" },
                    new AnimationFrame("novice_attack_6", new Vector2(-795, -187), 80) { Key = "hit" },
                    new AnimationFrame("novice_attack_7", new Vector2(-795, -187), 120),
                    new AnimationFrame("novice_attack_8", new Vector2(-795, -187), 200),
                    new AnimationFrame("novice_attack_9", new Vector2(-795, -187), 100),
                    new AnimationFrame("novice_attack_10", new Vector2(-795, -187), 100)
                }
            };
            // Cast Right
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                Flipped = true,
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_attack_1", new Vector2(-795, -187), 100),
                    new AnimationFrame("novice_attack_2", new Vector2(-795, -187), 100),
                    new AnimationFrame("novice_attack_3", new Vector2(-795, -187), 120),
                    new AnimationFrame("novice_attack_4", new Vector2(-795, -187), 200),
                    new AnimationFrame("novice_attack_5", new Vector2(-795, -187), 80) { SFXPath = "sword_attack" },
                    new AnimationFrame("novice_attack_6", new Vector2(-795, -187), 80) { Key = "hit" },
                    new AnimationFrame("novice_attack_7", new Vector2(-795, -187), 120),
                    new AnimationFrame("novice_attack_8", new Vector2(-795, -187), 200),
                    new AnimationFrame("novice_attack_9", new Vector2(-795, -187), 100),
                    new AnimationFrame("novice_attack_10", new Vector2(-795, -187), 100)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_death_2", new Vector2(-112, -37), 120),
                    new AnimationFrame("novice_death_3", new Vector2(-112, -37), 120),
                    new AnimationFrame("novice_death_4", new Vector2(-112, -37), 120),
                    new AnimationFrame("novice_death_5", new Vector2(-112, -37), 180),
                    new AnimationFrame("novice_death_6", new Vector2(-112, -37), 120) { SFXPath = "enemy_die" },
                    new AnimationFrame("novice_death_7", new Vector2(-112, -37), 120),
                    new AnimationFrame("novice_death_8", new Vector2(-112, -37), 120),
                    new AnimationFrame("novice_death_9", new Vector2(-112, -37), 450),
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_death_2", new Vector2(-112, -37), 120),
                    new AnimationFrame("novice_death_3", new Vector2(-112, -37), 120),
                    new AnimationFrame("novice_death_4", new Vector2(-112, -37), 120),
                    new AnimationFrame("novice_death_5", new Vector2(-112, -37), 180),
                    new AnimationFrame("novice_death_6", new Vector2(-112, -37), 120) { SFXPath = "enemy_die" },
                    new AnimationFrame("novice_death_7", new Vector2(-112, -37), 120),
                    new AnimationFrame("novice_death_8", new Vector2(-112, -37), 120),
                    new AnimationFrame("novice_death_9", new Vector2(-112, -37), 450),
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "sword_attack",
                MeleeHitSound = "sword_hit",
                WalkSound = "",
                PortraitPath = "novice_portrait",
                SpriteDimensions = new Vector2(622, 484),
                DamageTextOffset = new Vector2(0, -540),
                EmitterOffset = new Vector2(500, -40),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                HitTime = 310,
                MapScale = .20f,
                BoardScale = .24f
            };
            character.AnimationSystem.DeathFadeDelay += 300;
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["cast_left"] = CastLeft;
            character.AnimationSystem.Animations["cast_right"] = CastRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddBanditAnimationSystem(Character character)
        {
            AddNoviceAnimationSystem(character);
        }

        static void AddSabotuerAnimationSystem(Character character)
        {
            AddNoviceAnimationSystem(character);
        }

        static void AddTacticianAnimationSystem(Character character)
        {
            AddNoviceAnimationSystem(character);
        }

        static void AddRangerAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ranger_idle_1", 201),
                    new AnimationFrame("ranger_idle_2", 201),
                    new AnimationFrame("ranger_idle_3", 201),
                    new AnimationFrame("ranger_idle_4", 250)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ranger_idle_1", 201),
                    new AnimationFrame("ranger_idle_2", 201),
                    new AnimationFrame("ranger_idle_3", 201),
                    new AnimationFrame("ranger_idle_4", 250)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_walk_1", new Vector2(-79, -35), new Vector2(-16, 0), 100) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_2", new Vector2(-79, -35), new Vector2(-20, 0), 100),
                    new AnimationFrame("novice_walk_3", new Vector2(-79, -35), new Vector2(-32, 0), 40),
                    new AnimationFrame("novice_walk_4", new Vector2(-79, -35), new Vector2(-11, 0), 40),
                    new AnimationFrame("novice_walk_5", new Vector2(-79, -35), new Vector2(-10, 0), 40) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_6", new Vector2(-79, -35), new Vector2(-24, 0), 40),
                    new AnimationFrame("novice_walk_7", new Vector2(-79, -35), new Vector2(-32, 0), 100),
                    new AnimationFrame("novice_walk_8", new Vector2(-79, -35), new Vector2(-31, 0), 100),
                    new AnimationFrame("novice_walk_9", new Vector2(-79, -35), new Vector2(-57, 0), 100),
                    new AnimationFrame("novice_walk_10", new Vector2(-79, -35), new Vector2(-25, 0), 40),
                    new AnimationFrame("novice_walk_11", new Vector2(-79, -35), new Vector2(-17, 0), 40),
                    new AnimationFrame("novice_walk_12", new Vector2(-79, -35), new Vector2(-23, 0), 100)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Direction = Direction.E,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_walk_1", new Vector2(-79, -35), new Vector2(16, 0), 100) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_2", new Vector2(-79, -35), new Vector2(20, 0), 100),
                    new AnimationFrame("novice_walk_3", new Vector2(-79, -35), new Vector2(32, 0), 40),
                    new AnimationFrame("novice_walk_4", new Vector2(-79, -35), new Vector2(11, 0), 40),
                    new AnimationFrame("novice_walk_5", new Vector2(-79, -35), new Vector2(10, 0), 40) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_6", new Vector2(-79, -35), new Vector2(24, 0), 40),
                    new AnimationFrame("novice_walk_7", new Vector2(-79, -35), new Vector2(32, 0), 100),
                    new AnimationFrame("novice_walk_8", new Vector2(-79, -35), new Vector2(31, 0), 100),
                    new AnimationFrame("novice_walk_9", new Vector2(-79, -35), new Vector2(57, 0), 100),
                    new AnimationFrame("novice_walk_10", new Vector2(-79, -35), new Vector2(25, 0), 40),
                    new AnimationFrame("novice_walk_11", new Vector2(-79, -35), new Vector2(17, 0), 40),
                    new AnimationFrame("novice_walk_12", new Vector2(-79, -35), new Vector2(23, 0), 100)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_walk_1", new Vector2(-79, -35), new Vector2(0, -16), 100) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_2", new Vector2(-79, -35), new Vector2(0, -20), 100),
                    new AnimationFrame("novice_walk_3", new Vector2(-79, -35), new Vector2(0, -32), 40),
                    new AnimationFrame("novice_walk_4", new Vector2(-79, -35), new Vector2(0, -11), 40),
                    new AnimationFrame("novice_walk_5", new Vector2(-79, -35), new Vector2(0, -10), 40) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_6", new Vector2(-79, -35), new Vector2(0, -24), 40),
                    new AnimationFrame("novice_walk_7", new Vector2(-79, -35), new Vector2(0, -32), 100),
                    new AnimationFrame("novice_walk_8", new Vector2(-79, -35), new Vector2(0, -31), 100),
                    new AnimationFrame("novice_walk_9", new Vector2(-79, -35), new Vector2(0, -57), 100),
                    new AnimationFrame("novice_walk_10", new Vector2(-79, -35), new Vector2(0, -25), 40),
                    new AnimationFrame("novice_walk_11", new Vector2(-79, -35), new Vector2(0, -17), 40),
                    new AnimationFrame("novice_walk_12", new Vector2(-79, -35), new Vector2(0, -23), 100)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("novice_walk_1", new Vector2(-79, -35), new Vector2(0, 16), 100) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_2", new Vector2(-79, -35), new Vector2(0, 20), 100),
                    new AnimationFrame("novice_walk_3", new Vector2(-79, -35), new Vector2(0, 32), 40),
                    new AnimationFrame("novice_walk_4", new Vector2(-79, -35), new Vector2(0, 11), 40),
                    new AnimationFrame("novice_walk_5", new Vector2(-79, -35), new Vector2(0, 10), 40) { SFXPath = "walk_stone" },
                    new AnimationFrame("novice_walk_6", new Vector2(-79, -35), new Vector2(0, 24), 40),
                    new AnimationFrame("novice_walk_7", new Vector2(-79, -35), new Vector2(0, 32), 100),
                    new AnimationFrame("novice_walk_8", new Vector2(-79, -35), new Vector2(0, 31), 100),
                    new AnimationFrame("novice_walk_9", new Vector2(-79, -35), new Vector2(0, 57), 100),
                    new AnimationFrame("novice_walk_10", new Vector2(-79, -35), new Vector2(0, 25), 40),
                    new AnimationFrame("novice_walk_11", new Vector2(-79, -35), new Vector2(0, 17), 40),
                    new AnimationFrame("novice_walk_12", new Vector2(-79, -35), new Vector2(0, 23), 100) 
                }
            };
            // Shoot Left
            AnimationSequence ShootLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    //new AnimationFrame("ranger_shoot_2", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_3", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_4", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_5", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_6", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_1", new Vector2(0, 0), 200) { Key = "hit" },
                }
            };
            // Shoot Right
            AnimationSequence ShootRight = new StaticAnimationSequence
            {
                Flipped = true,
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    //new AnimationFrame("ranger_shoot_2", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_3", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_4", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_5", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_6", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_1", new Vector2(0, 0), 200) { Key = "hit" },
                }
            };
            // Cast Left
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ranger_shoot_1", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_2", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_3", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_4", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_5", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_6", new Vector2(0, 0), 200) { Key = "hit" }
                }
            };
            // Cast Right
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                Flipped = true,
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ranger_shoot_1", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_2", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_3", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_4", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_5", new Vector2(0, 0), 200),
                    new AnimationFrame("ranger_shoot_6", new Vector2(0, 0), 200) { Key = "hit" }
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ranger_death_2", new Vector2(-112, -37), 120),
                    new AnimationFrame("ranger_death_3", new Vector2(-112, -37), 120),
                    new AnimationFrame("ranger_death_4", new Vector2(-112, -37), 120),
                    new AnimationFrame("ranger_death_5", new Vector2(-112, -37), 180),
                    new AnimationFrame("ranger_death_6", new Vector2(-112, -37), 120) { SFXPath = "enemy_die" },
                    new AnimationFrame("ranger_death_7", new Vector2(-112, -37), 120),
                    new AnimationFrame("ranger_death_8", new Vector2(-112, -37), 120),
                    new AnimationFrame("ranger_death_9", new Vector2(-112, -37), 450),
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ranger_death_2", new Vector2(-112, -37), 120),
                    new AnimationFrame("ranger_death_3", new Vector2(-112, -37), 120),
                    new AnimationFrame("ranger_death_4", new Vector2(-112, -37), 120),
                    new AnimationFrame("ranger_death_5", new Vector2(-112, -37), 180),
                    new AnimationFrame("ranger_death_6", new Vector2(-112, -37), 120) { SFXPath = "enemy_die" },
                    new AnimationFrame("ranger_death_7", new Vector2(-112, -37), 120),
                    new AnimationFrame("ranger_death_8", new Vector2(-112, -37), 120),
                    new AnimationFrame("ranger_death_9", new Vector2(-112, -37), 450),
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "sword_attack",
                MeleeHitSound = "sword_hit",
                WalkSound = "",
                PortraitPath = "novice_portrait",
                SpriteDimensions = new Vector2(622, 555),
                DamageTextOffset = new Vector2(0, -540),
                EmitterOffset = new Vector2(500, -40),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                HitTime = 310,
                MapScale = .20f,
                BoardScale = .24f
            };
            character.AnimationSystem.DeathFadeDelay += 300;
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = ShootLeft;
            character.AnimationSystem.Animations["attack_right"] = ShootRight;
            character.AnimationSystem.Animations["shoot_left"] = ShootLeft;
            character.AnimationSystem.Animations["shoot_right"] = ShootRight;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddSlimeFontAnimationSystem(Character character)
        {
            AddBrewsterAnimationSystem(character);
            character.AnimationSystem.BoardScale = 1.1f;
            character.AnimationSystem.MapScale = .5f;

            foreach (var entry in character.AnimationSystem.Animations)
            {
                foreach (AnimationFrame frame in entry.Value.Frames)
                {
                    frame.IdleOffset += new Vector2(50, 20);
                }
            }

            character.AnimationSystem.DamageTextOffset += new Vector2(0, 120);
            character.AnimationSystem.BottomOffset = new Vector2(0, -35);
        }

        static void AddHeroAnimationSystem(Character character)
        {
            AddNoviceAnimationSystem(character);
        }
        
        static void AddMachinistAnimationSystem(Character character)
        {
            AddNoviceAnimationSystem(character);
        }

        static void AddHalfSkeletonAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_idle_left_1", 130),
                    new AnimationFrame("half_skeleton_idle_left_2", 130),
                    new AnimationFrame("half_skeleton_idle_left_3", 130),
                    new AnimationFrame("half_skeleton_idle_left_4", 130),
                    new AnimationFrame("half_skeleton_idle_left_5", 130),
                    new AnimationFrame("half_skeleton_idle_left_6", 130),
                    new AnimationFrame("half_skeleton_idle_left_7", 130),
                    new AnimationFrame("half_skeleton_idle_left_8", 130)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_idle_left_1", 130),
                    new AnimationFrame("half_skeleton_idle_left_2", 130),
                    new AnimationFrame("half_skeleton_idle_left_3", 130),
                    new AnimationFrame("half_skeleton_idle_left_4", 130),
                    new AnimationFrame("half_skeleton_idle_left_5", 130),
                    new AnimationFrame("half_skeleton_idle_left_6", 130),
                    new AnimationFrame("half_skeleton_idle_left_7", 130),
                    new AnimationFrame("half_skeleton_idle_left_8", 130)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_walk_left_1", new Vector2(-38, -31), new Vector2(-28, 0), 100),
                    new AnimationFrame("half_skeleton_walk_left_2", new Vector2(-38, -31), new Vector2(-36, 0), 100),
                    new AnimationFrame("half_skeleton_walk_left_3", new Vector2(-38, -31), new Vector2(-52, 0), 100),
                    new AnimationFrame("half_skeleton_walk_left_4", new Vector2(-38, -31), new Vector2(-25, 0), 100),
                    new AnimationFrame("half_skeleton_walk_left_5", new Vector2(-38, -31), new Vector2(-31, 0), 100) { SFXPath = "walk_stone" },
                    new AnimationFrame("half_skeleton_walk_left_6", new Vector2(-38, -31), new Vector2(-24, 0), 100),
                    new AnimationFrame("half_skeleton_walk_left_7", new Vector2(-38, -31), new Vector2(-24, 0), 100),
                    new AnimationFrame("half_skeleton_walk_left_8", new Vector2(-38, -31), new Vector2(-7, 0), 100) { SFXPath = "walk_stone" }
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_walk_left_1", new Vector2(-38, -31), new Vector2(28, 0), 100),
                    new AnimationFrame("half_skeleton_walk_left_2", new Vector2(-38, -31), new Vector2(36, 0), 100),
                    new AnimationFrame("half_skeleton_walk_left_3", new Vector2(-38, -31), new Vector2(52, 0), 100),
                    new AnimationFrame("half_skeleton_walk_left_4", new Vector2(-38, -31), new Vector2(25, 0), 100),
                    new AnimationFrame("half_skeleton_walk_left_5", new Vector2(-38, -31), new Vector2(31, 0), 100) { SFXPath = "walk_stone" },
                    new AnimationFrame("half_skeleton_walk_left_6", new Vector2(-38, -31), new Vector2(24, 0), 100),
                    new AnimationFrame("half_skeleton_walk_left_7", new Vector2(-38, -31), new Vector2(24, 0), 100),
                    new AnimationFrame("half_skeleton_walk_left_8", new Vector2(-38, -31), new Vector2(7, 0), 100) { SFXPath = "walk_stone" }
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_walk_left_1", new Vector2(-38, -31), new Vector2(0, -28), 100),
                    new AnimationFrame("half_skeleton_walk_left_2", new Vector2(-38, -31), new Vector2(0, -36), 100),
                    new AnimationFrame("half_skeleton_walk_left_3", new Vector2(-38, -31), new Vector2(0, -52), 100),
                    new AnimationFrame("half_skeleton_walk_left_4", new Vector2(-38, -31), new Vector2(0, -25), 100),
                    new AnimationFrame("half_skeleton_walk_left_5", new Vector2(-38, -31), new Vector2(0, -31), 100) { SFXPath = "walk_stone" },
                    new AnimationFrame("half_skeleton_walk_left_6", new Vector2(-38, -31), new Vector2(0, -24), 100),
                    new AnimationFrame("half_skeleton_walk_left_7", new Vector2(-38, -31), new Vector2(0, -24), 100),
                    new AnimationFrame("half_skeleton_walk_left_8", new Vector2(-38, -31), new Vector2(0, -7), 100) { SFXPath = "walk_stone" }
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_walk_left_1", new Vector2(-38, -31), new Vector2(0, 28), 100),
                    new AnimationFrame("half_skeleton_walk_left_2", new Vector2(-38, -31), new Vector2(0, 36), 100),
                    new AnimationFrame("half_skeleton_walk_left_3", new Vector2(-38, -31), new Vector2(0, 52), 100),
                    new AnimationFrame("half_skeleton_walk_left_4", new Vector2(-38, -31), new Vector2(0, 25), 100),
                    new AnimationFrame("half_skeleton_walk_left_5", new Vector2(-38, -31), new Vector2(0, 31), 100) { SFXPath = "walk_stone" },
                    new AnimationFrame("half_skeleton_walk_left_6", new Vector2(-38, -31), new Vector2(0, 24), 100),
                    new AnimationFrame("half_skeleton_walk_left_7", new Vector2(-38, -31), new Vector2(0, 24), 100),
                    new AnimationFrame("half_skeleton_walk_left_8", new Vector2(-38, -31), new Vector2(0, 7), 100) { SFXPath = "walk_stone" }
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_attack_left_1", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_2", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_3", new Vector2(-209, -140), 100) { SFXPath = "sword_attack" },
                    new AnimationFrame("half_skeleton_attack_left_4", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_5", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_6", new Vector2(-209, -140), 100) { Key = "hit" },
                    new AnimationFrame("half_skeleton_attack_left_7", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_8", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_9", new Vector2(-209, -140), 100)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_attack_left_1", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_2", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_3", new Vector2(-209, -140), 100) { SFXPath = "sword_attack" },
                    new AnimationFrame("half_skeleton_attack_left_4", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_5", new Vector2(-209, -140), 100) { Key = "hit" },
                    new AnimationFrame("half_skeleton_attack_left_6", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_7", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_8", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_9", new Vector2(-209, -140), 100)
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_attack_left_1", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_2", new Vector2(-180, -160), 100),
                    new AnimationFrame("half_skeleton_attack_left_3", new Vector2(-150, -180), 100) { SFXPath = "sword_attack" },
                    new AnimationFrame("half_skeleton_attack_left_4", new Vector2(-150, -180), 100),
                    new AnimationFrame("half_skeleton_attack_left_5", new Vector2(-150, -180), 100) { Key = "hit" },
                    new AnimationFrame("half_skeleton_attack_left_6", new Vector2(-150, -180), 100),
                    new AnimationFrame("half_skeleton_attack_left_7", new Vector2(-170, -165), 100),
                    new AnimationFrame("half_skeleton_attack_left_8", new Vector2(-190, -155), 100),
                    new AnimationFrame("half_skeleton_attack_left_9", new Vector2(-209, -140), 100)
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_attack_left_1", new Vector2(-209, -140), 100),
                    new AnimationFrame("half_skeleton_attack_left_2", new Vector2(-180, -110), 100),
                    new AnimationFrame("half_skeleton_attack_left_3", new Vector2(-150, -80), 100) { SFXPath = "sword_attack" },
                    new AnimationFrame("half_skeleton_attack_left_4", new Vector2(-150, -80), 100),
                    new AnimationFrame("half_skeleton_attack_left_5", new Vector2(-150, -80), 100) { Key = "hit" },
                    new AnimationFrame("half_skeleton_attack_left_6", new Vector2(-150, -80), 100),
                    new AnimationFrame("half_skeleton_attack_left_7", new Vector2(-170, -100), 100),
                    new AnimationFrame("half_skeleton_attack_left_8", new Vector2(-190, -120), 100),
                    new AnimationFrame("half_skeleton_attack_left_9", new Vector2(-209, -140), 100)
                }
            };
            // Cast Left
            AnimationSequence CastLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_shoot_left_1", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_2", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_3", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_4", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_5", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_6", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_7", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_8", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_9", new Vector2(-76, -72), 100) { Key = "hit" }
                },
            };
            // Cast Right
            AnimationSequence CastRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_shoot_left_1", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_2", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_3", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_4", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_5", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_6", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_7", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_8", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_9", new Vector2(-76, -72), 100) { Key = "hit" }
                }
            };
            // Shoot Left
            AnimationSequence ShootLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_shoot_left_1", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_2", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_3", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_4", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_5", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_6", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_7", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_8", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_9", new Vector2(-76, -72), 100) { Key = "hit" }
                }
            };
            // Shoot Right
            AnimationSequence ShootRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_shoot_left_1", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_2", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_3", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_4", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_5", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_6", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_7", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_8", new Vector2(-76, -72), 100),
                    new AnimationFrame("half_skeleton_shoot_left_9", new Vector2(-76, -72), 100) { Key = "hit" }
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_death_left_1", new Vector2(-29, -90), 100),
                    new AnimationFrame("half_skeleton_death_left_2", new Vector2(-29, -90), 100),
                    new AnimationFrame("half_skeleton_death_left_3", new Vector2(-29, -90), 140),
                    new AnimationFrame("half_skeleton_death_left_4", new Vector2(-29, -90), 140),
                    new AnimationFrame("half_skeleton_death_left_5", new Vector2(-29, -90), 140),
                    new AnimationFrame("half_skeleton_death_left_6", new Vector2(-29, -90), 140),
                    new AnimationFrame("half_skeleton_death_left_5", new Vector2(-29, -90), 300),
                    new AnimationFrame("half_skeleton_death_left_7", new Vector2(-29, -90), 120) { SFXPath = "enemy_die" },
                    new AnimationFrame("half_skeleton_death_left_8", new Vector2(-29, -90), 480)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("half_skeleton_death_left_1", new Vector2(-29, -90), 100),
                    new AnimationFrame("half_skeleton_death_left_2", new Vector2(-29, -90), 100),
                    new AnimationFrame("half_skeleton_death_left_3", new Vector2(-29, -90), 140),
                    new AnimationFrame("half_skeleton_death_left_4", new Vector2(-29, -90), 140),
                    new AnimationFrame("half_skeleton_death_left_5", new Vector2(-29, -90), 140),
                    new AnimationFrame("half_skeleton_death_left_6", new Vector2(-29, -90), 140),
                    new AnimationFrame("half_skeleton_death_left_5", new Vector2(-29, -90), 300),
                    new AnimationFrame("half_skeleton_death_left_7", new Vector2(-29, -90), 120) { SFXPath = "enemy_die" },
                    new AnimationFrame("half_skeleton_death_left_8", new Vector2(-29, -90), 480)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "sword_attack",
                MeleeHitSound = "sword_hit",
                WalkSound = "",
                PortraitPath = "half_skeleton_portrait",
                SpriteDimensions = new Vector2(257, 187),
                DamageTextOffset = new Vector2(0, -190),
                EmitterOffset = new Vector2(110, -41),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -93),
                HitTime = 330,
                RangedHitTime = 800,
                BoardScale = .50f,
                MapScale = .44f,
                PencilIntensity = 1.1f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["shoot_left"] = ShootLeft;
            character.AnimationSystem.Animations["shoot_right"] = ShootRight;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddArcherAnimationSystem(Character character)
        {
            AddHalfSkeletonAnimationSystem(character);
        }

        static void AddSlimeAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("slime_idle_left_1", 150),
                    new AnimationFrame("slime_idle_left_2", 150),
                    new AnimationFrame("slime_idle_left_3", 150),
                    new AnimationFrame("slime_idle_left_4", 150),
                    new AnimationFrame("slime_idle_left_5", 187),
                    new AnimationFrame("slime_idle_left_6", 187),
                    new AnimationFrame("slime_idle_left_7", 120),
                    new AnimationFrame("slime_idle_left_8", 120),
                    new AnimationFrame("slime_idle_left_9", 120),
                    new AnimationFrame("slime_idle_left_10", 120)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("slime_idle_left_1", 150),
                    new AnimationFrame("slime_idle_left_2", 150),
                    new AnimationFrame("slime_idle_left_3", 150),
                    new AnimationFrame("slime_idle_left_4", 150),
                    new AnimationFrame("slime_idle_left_5", 187),
                    new AnimationFrame("slime_idle_left_6", 187),
                    new AnimationFrame("slime_idle_left_7", 120),
                    new AnimationFrame("slime_idle_left_8", 120),
                    new AnimationFrame("slime_idle_left_9", 120),
                    new AnimationFrame("slime_idle_left_10", 120)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("slime_walk_left_2", new Vector2(-8, -9), new Vector2(-48, 0), 121),
                    new AnimationFrame("slime_walk_left_3", new Vector2(-8, -9), new Vector2(-80, 0), 121),
                    new AnimationFrame("slime_walk_left_4", new Vector2(-8, -9), new Vector2(-54, 0), 121),
                    new AnimationFrame("slime_walk_left_5", new Vector2(-8, -9), new Vector2(-8, 0), 300),
                    new AnimationFrame("slime_walk_left_6", new Vector2(-8, -9), new Vector2(-42, 0), 121),
                    new AnimationFrame("slime_walk_left_7", new Vector2(-8, -9), new Vector2(-100, 0), 121),
                    new AnimationFrame("slime_walk_left_8", new Vector2(-8, -9), new Vector2(-50, 0), 121), 
                    new AnimationFrame("slime_walk_left_1", new Vector2(-8, -9), new Vector2(-8, 0), 300)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("slime_walk_left_2", new Vector2(-8, -9), new Vector2(48, 0), 121),
                    new AnimationFrame("slime_walk_left_3", new Vector2(-8, -9), new Vector2(80, 0), 121),
                    new AnimationFrame("slime_walk_left_4", new Vector2(-8, -9), new Vector2(54, 0), 121),
                    new AnimationFrame("slime_walk_left_5", new Vector2(-8, -9), new Vector2(8, 0), 300),
                    new AnimationFrame("slime_walk_left_6", new Vector2(-8, -9), new Vector2(42, 0), 121),
                    new AnimationFrame("slime_walk_left_7", new Vector2(-8, -9), new Vector2(100, 0), 121),
                    new AnimationFrame("slime_walk_left_8", new Vector2(-8, -9), new Vector2(50, 0), 121), 
                    new AnimationFrame("slime_walk_left_1", new Vector2(-8, -9), new Vector2(8, 0), 300)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("slime_walk_left_2", new Vector2(-8, -9), new Vector2(0, -48), 121),
                    new AnimationFrame("slime_walk_left_3", new Vector2(-8, -9), new Vector2(0, -80), 121),
                    new AnimationFrame("slime_walk_left_4", new Vector2(-8, -9), new Vector2(0, -54), 121),
                    new AnimationFrame("slime_walk_left_5", new Vector2(-8, -9), new Vector2(0, -8), 300),
                    new AnimationFrame("slime_walk_left_6", new Vector2(-8, -9), new Vector2(0, -42), 121),
                    new AnimationFrame("slime_walk_left_7", new Vector2(-8, -9), new Vector2(0, -100), 121),
                    new AnimationFrame("slime_walk_left_8", new Vector2(-8, -9), new Vector2(0, -50), 121), 
                    new AnimationFrame("slime_walk_left_1", new Vector2(-8, -9), new Vector2(0, -8), 300)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("slime_walk_left_2", new Vector2(-8, -9), new Vector2(0, 48), 121),
                    new AnimationFrame("slime_walk_left_3", new Vector2(-8, -9), new Vector2(0, 80), 121),
                    new AnimationFrame("slime_walk_left_4", new Vector2(-8, -9), new Vector2(0, 54), 121),
                    new AnimationFrame("slime_walk_left_5", new Vector2(-8, -9), new Vector2(0, 8), 300),
                    new AnimationFrame("slime_walk_left_6", new Vector2(-8, -9), new Vector2(0, 42), 121),
                    new AnimationFrame("slime_walk_left_7", new Vector2(-8, -9), new Vector2(0, 100), 121),
                    new AnimationFrame("slime_walk_left_8", new Vector2(-8, -9), new Vector2(0, 50), 121), 
                    new AnimationFrame("slime_walk_left_1", new Vector2(-8, -9), new Vector2(0, 8), 300)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("slime_attack_left_1", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_2", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_3", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_4", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_5", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_6", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_7", new Vector2(-166, -140), 100) { Key = "hit" },
                    new AnimationFrame("slime_attack_left_8", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_9", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_10", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_11", new Vector2(-166, -140), 100)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("slime_attack_left_1", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_2", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_3", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_4", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_5", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_6", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_7", new Vector2(-166, -140), 100) { Key = "hit" },
                    new AnimationFrame("slime_attack_left_8", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_9", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_10", new Vector2(-166, -140), 100),
                    new AnimationFrame("slime_attack_left_11", new Vector2(-166, -140), 100)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("slime_death_left_1", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_2", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_3", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_4", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_5", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_6", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_7", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_8", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_9", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_10", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_11", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_12", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_13", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_14", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_15", new Vector2(-40, -163), 151)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("slime_death_left_1", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_2", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_3", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_4", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_5", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_6", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_7", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_8", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_9", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_10", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_11", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_12", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_13", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_14", new Vector2(-40, -163), 151),
                    new AnimationFrame("slime_death_left_15", new Vector2(-40, -163), 151)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                //IdleLeft = IdleLeft,
                //IdleRight = IdleRight,
                //WalkLeft = WalkLeft,
                //WalkRight = WalkRight,
                //WalkUp = WalkUp,
                //WalkDown = WalkDown,
                //AttackLeft = AttackLeft,
                //AttackRight = AttackRight,
                //DieLeft = DieLeft,
                //DieRight = DieRight,
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                PortraitPath = "slime_portrait",
                SpriteDimensions = new Vector2(480, 260),
                DamageTextOffset = new Vector2(0, -295),
                EmitterOffset = new Vector2(100, -70),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -120),
                ShadowOffset = new Vector2(0, -12),
                SpectralOffset = new Vector2(0, -22),
                BoardScale = .28f,
                MapScale = .23f
            };
            character.AnimationSystem.DeathFadeDelay += 400;
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddGolemAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("golem_idle_left_1", 200),
                    new AnimationFrame("golem_idle_left_2", 180),
                    new AnimationFrame("golem_idle_left_3", 180),
                    new AnimationFrame("golem_idle_left_4", 180),
                    new AnimationFrame("golem_idle_left_5", 160),
                    new AnimationFrame("golem_idle_left_6", 160),
                    new AnimationFrame("golem_idle_left_7", 200),
                    new AnimationFrame("golem_idle_left_8", 240),
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("golem_idle_left_1", 200),
                    new AnimationFrame("golem_idle_left_2", 180),
                    new AnimationFrame("golem_idle_left_3", 180),
                    new AnimationFrame("golem_idle_left_4", 180),
                    new AnimationFrame("golem_idle_left_5", 160),
                    new AnimationFrame("golem_idle_left_6", 160),
                    new AnimationFrame("golem_idle_left_7", 200),
                    new AnimationFrame("golem_idle_left_8", 240),
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("golem_walk_left_1", new Vector2(-32, -10), new Vector2(-20, 0), 121) { SFXPath = "walk_stone" },
                    new AnimationFrame("golem_walk_left_2", new Vector2(-32, -10), new Vector2(-20, 0), 121),
                    new AnimationFrame("golem_walk_left_3", new Vector2(-32, -10), new Vector2(-19, 0), 121),
                    new AnimationFrame("golem_walk_left_4", new Vector2(-32, -10), new Vector2(-23, 0), 121),
                    new AnimationFrame("golem_walk_left_5", new Vector2(-32, -10), new Vector2(-47, 0), 121) { SFXPath = "walk_stone" },
                    new AnimationFrame("golem_walk_left_6", new Vector2(-32, -10), new Vector2(-52, 0), 121),
                    new AnimationFrame("golem_walk_left_7", new Vector2(-32, -10), new Vector2(-14, 0), 121),
                    new AnimationFrame("golem_walk_left_8", new Vector2(-32, -10), new Vector2(-37, 0), 121)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("golem_walk_left_1", new Vector2(-32, -10), new Vector2(20, 0), 121) { SFXPath = "walk_stone" },
                    new AnimationFrame("golem_walk_left_2", new Vector2(-32, -10), new Vector2(20, 0), 121),
                    new AnimationFrame("golem_walk_left_3", new Vector2(-32, -10), new Vector2(19, 0), 121),
                    new AnimationFrame("golem_walk_left_4", new Vector2(-32, -10), new Vector2(23, 0), 121),
                    new AnimationFrame("golem_walk_left_5", new Vector2(-32, -10), new Vector2(47, 0), 121) { SFXPath = "walk_stone" },
                    new AnimationFrame("golem_walk_left_6", new Vector2(-32, -10), new Vector2(52, 0), 121),
                    new AnimationFrame("golem_walk_left_7", new Vector2(-32, -10), new Vector2(14, 0), 121),
                    new AnimationFrame("golem_walk_left_8", new Vector2(-32, -10), new Vector2(37, 0), 121)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("golem_walk_left_1", new Vector2(-32, -10), new Vector2(0, -20), 121) { SFXPath = "walk_stone" },
                    new AnimationFrame("golem_walk_left_2", new Vector2(-32, -10), new Vector2(0, -20), 121),
                    new AnimationFrame("golem_walk_left_3", new Vector2(-32, -10), new Vector2(0, -19), 121),
                    new AnimationFrame("golem_walk_left_4", new Vector2(-32, -10), new Vector2(0, -23), 121),
                    new AnimationFrame("golem_walk_left_5", new Vector2(-32, -10), new Vector2(0, -47), 121) { SFXPath = "walk_stone" },
                    new AnimationFrame("golem_walk_left_6", new Vector2(-32, -10), new Vector2(0, -52), 121),
                    new AnimationFrame("golem_walk_left_7", new Vector2(-32, -10), new Vector2(0, -14), 121),
                    new AnimationFrame("golem_walk_left_8", new Vector2(-32, -10), new Vector2(0, -37), 121)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("golem_walk_left_1", new Vector2(-32, -10), new Vector2(0, 20), 121) { SFXPath = "walk_stone" },
                    new AnimationFrame("golem_walk_left_2", new Vector2(-32, -10), new Vector2(0, 20), 121),
                    new AnimationFrame("golem_walk_left_3", new Vector2(-32, -10), new Vector2(0, 19), 121),
                    new AnimationFrame("golem_walk_left_4", new Vector2(-32, -10), new Vector2(0, 23), 121),
                    new AnimationFrame("golem_walk_left_5", new Vector2(-32, -10), new Vector2(0, 47), 121) { SFXPath = "walk_stone" },
                    new AnimationFrame("golem_walk_left_6", new Vector2(-32, -10), new Vector2(0, 52), 121),
                    new AnimationFrame("golem_walk_left_7", new Vector2(-32, -10), new Vector2(0, 14), 121),
                    new AnimationFrame("golem_walk_left_8", new Vector2(-32, -10), new Vector2(0, 37), 121)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("golem_attack_left_1", new Vector2(-453 + 30, -84), 120),
                    new AnimationFrame("golem_attack_left_2", new Vector2(-453 + 70, -84), 120),
                    new AnimationFrame("golem_attack_left_3", new Vector2(-453 + 110, -84), 120),
                    new AnimationFrame("golem_attack_left_4", new Vector2(-453 + 130, -84), 240) { SFXPath = "urn_slide" },
                    new AnimationFrame("golem_attack_left_6", new Vector2(-453 + 130, -84), 120) { Key = "hit", SFXPath = "urn_slide" },
                    new AnimationFrame("golem_attack_left_7", new Vector2(-453 + 130, -84), 120) { SFXPath = "urn_slide" },
                    new AnimationFrame("golem_attack_left_8", new Vector2(-453 + 130, -84), 360),
                    new AnimationFrame("golem_attack_left_11", new Vector2(-453 + 120, -84), 120),
                    new AnimationFrame("golem_attack_left_12", new Vector2(-453 + 90, -84), 120),
                    new AnimationFrame("golem_attack_left_13", new Vector2(-453 + 60, -84), 120),
                    new AnimationFrame("golem_attack_left_14", new Vector2(-453 + 20, -84), 120),
                    new AnimationFrame("golem_attack_left_15", new Vector2(-453, -84), 120)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("golem_attack_left_1", new Vector2(-453 + 30, -84), 120),
                    new AnimationFrame("golem_attack_left_2", new Vector2(-453 + 70, -84), 120),
                    new AnimationFrame("golem_attack_left_3", new Vector2(-453 + 110, -84), 120),
                    new AnimationFrame("golem_attack_left_4", new Vector2(-453 + 130, -84), 240) { SFXPath = "urn_slide" },
                    new AnimationFrame("golem_attack_left_6", new Vector2(-453 + 130, -84), 120) { Key = "hit", SFXPath = "urn_slide" },
                    new AnimationFrame("golem_attack_left_7", new Vector2(-453 + 130, -84), 120) { SFXPath = "urn_slide" },
                    new AnimationFrame("golem_attack_left_8", new Vector2(-453 + 130, -84), 360),
                    new AnimationFrame("golem_attack_left_11", new Vector2(-453 + 120, -84), 120),
                    new AnimationFrame("golem_attack_left_12", new Vector2(-453 + 90, -84), 120),
                    new AnimationFrame("golem_attack_left_13", new Vector2(-453 + 60, -84), 120),
                    new AnimationFrame("golem_attack_left_14", new Vector2(-453 + 20, -84), 120),
                    new AnimationFrame("golem_attack_left_15", new Vector2(-453, -84), 120)
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("golem_attack_left_1", new Vector2(-453 + 60, -84 - 10), 120),
                    new AnimationFrame("golem_attack_left_2", new Vector2(-453 + 160, -84 - 30), 120),
                    new AnimationFrame("golem_attack_left_3", new Vector2(-453 + 260, -84 - 50), 120),
                    new AnimationFrame("golem_attack_left_4", new Vector2(-453 + 360, -84 - 80), 240) { SFXPath = "urn_slide" },
                    new AnimationFrame("golem_attack_left_6", new Vector2(-453 + 360, -84 - 100), 120) { Key = "hit", SFXPath = "urn_slide" },
                    new AnimationFrame("golem_attack_left_7", new Vector2(-453 + 360, -84 - 100), 120) { SFXPath = "urn_slide" },
                    new AnimationFrame("golem_attack_left_8", new Vector2(-453 + 360, -84 - 100), 360),
                    new AnimationFrame("golem_attack_left_11", new Vector2(-453 + 260, -84 - 100), 120),
                    new AnimationFrame("golem_attack_left_12", new Vector2(-453 + 180, -84 - 100), 120),
                    new AnimationFrame("golem_attack_left_13", new Vector2(-453 + 120, -84 - 80), 120),
                    new AnimationFrame("golem_attack_left_14", new Vector2(-453 + 40, -84 - 40), 120),
                    new AnimationFrame("golem_attack_left_15", new Vector2(-453, -84), 120)
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("golem_attack_left_1", new Vector2(-453 + 60, -84 + 10), 120),
                    new AnimationFrame("golem_attack_left_2", new Vector2(-453 + 160, -84 + 30), 120),
                    new AnimationFrame("golem_attack_left_3", new Vector2(-453 + 260, -84 + 50), 120),
                    new AnimationFrame("golem_attack_left_4", new Vector2(-453 + 360, -84 + 80), 240) { SFXPath = "urn_slide" },
                    new AnimationFrame("golem_attack_left_6", new Vector2(-453 + 360, -84 + 100), 120) { Key = "hit", SFXPath = "urn_slide" },
                    new AnimationFrame("golem_attack_left_7", new Vector2(-453 + 360, -84 + 100), 120) { SFXPath = "urn_slide" },
                    new AnimationFrame("golem_attack_left_8", new Vector2(-453 + 360, -84 + 100), 360),
                    new AnimationFrame("golem_attack_left_11", new Vector2(-453 + 260, -84 + 100), 120),
                    new AnimationFrame("golem_attack_left_12", new Vector2(-453 + 180, -84 + 100), 120),
                    new AnimationFrame("golem_attack_left_13", new Vector2(-453 + 120, -84 + 80), 120),
                    new AnimationFrame("golem_attack_left_14", new Vector2(-453 + 40, -84 + 40), 120),
                    new AnimationFrame("golem_attack_left_15", new Vector2(-453, -84), 120)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("golem_death_head", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lower_torso", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lower_arm_l", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lower_arm_r", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lower_leg_l", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lower_leg_r", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_upper_torso", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_upper_arm_l", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_upper_arm_r", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lupper_leg_l", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lupper_leg_r", new Vector2(0, 0), 1)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("golem_death_head", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lower_torso", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lower_arm_l", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lower_arm_r", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lower_leg_l", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lower_leg_r", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_upper_torso", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_upper_arm_l", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_upper_arm_r", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lupper_leg_l", new Vector2(0, 0), 1),
                    new AnimationFrame("golem_death_lupper_leg_r", new Vector2(0, 0), 1)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                PortraitPath = "golem_portrait",
                PlayGolemDeath = true,
                SpawnBoulder = false,
                SpriteDimensions = new Vector2(491, 465),
                DamageTextOffset = new Vector2(0, -490),
                EmitterOffset = new Vector2(140, -20),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -270),
                FadeSpritesOffset = new Vector2(0, -20),
                BoardScale = .32f,
                MapScale = .26f
            };
            character.AnimationSystem.DeathFadeDelay += 1400;
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddStaticGolemAnimationSystem(Character character)
        {
            AddGolemAnimationSystem(character);
        }

        static void AddJellyAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("jelly_idle_left_1", 180),
                    new AnimationFrame("jelly_idle_left_2", 180),
                    new AnimationFrame("jelly_idle_left_3", 180),
                    new AnimationFrame("jelly_idle_left_4", 210),
                    new AnimationFrame("jelly_idle_left_5", 210)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("jelly_idle_left_1", 180),
                    new AnimationFrame("jelly_idle_left_2", 180),
                    new AnimationFrame("jelly_idle_left_3", 180),
                    new AnimationFrame("jelly_idle_left_4", 210),
                    new AnimationFrame("jelly_idle_left_5", 210)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("jelly_walk_left_1", new Vector2(0, -40), new Vector2(-8,  0), 151),
                    new AnimationFrame("jelly_walk_left_2", new Vector2(0, -40), new Vector2(-11,  0), 151),
                    new AnimationFrame("jelly_walk_left_3", new Vector2(0, -40), new Vector2(-54,  0), 151),
                    new AnimationFrame("jelly_walk_left_4", new Vector2(0, -40), new Vector2(-55,  0), 101),
                    new AnimationFrame("jelly_walk_left_5", new Vector2(0, -40), new Vector2(-85,  0), 101),
                    new AnimationFrame("jelly_walk_left_6", new Vector2(0, -40), new Vector2(-102, 0), 101),
                    new AnimationFrame("jelly_walk_left_7", new Vector2(0, -40), new Vector2(-152, 0), 101),
                    new AnimationFrame("jelly_walk_left_8", new Vector2(0, -40), new Vector2(-91,  0), 101) { SFXPath = "walk_stone" }
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("jelly_walk_left_1", new Vector2(0, -40), new Vector2(8,  0), 151),
                    new AnimationFrame("jelly_walk_left_2", new Vector2(0, -40), new Vector2(11,  0), 151),
                    new AnimationFrame("jelly_walk_left_3", new Vector2(0, -40), new Vector2(54,  0), 151),
                    new AnimationFrame("jelly_walk_left_4", new Vector2(0, -40), new Vector2(55,  0), 101),
                    new AnimationFrame("jelly_walk_left_5", new Vector2(0, -40), new Vector2(85,  0), 101),
                    new AnimationFrame("jelly_walk_left_6", new Vector2(0, -40), new Vector2(102, 0), 101),
                    new AnimationFrame("jelly_walk_left_7", new Vector2(0, -40), new Vector2(152, 0), 101),
                    new AnimationFrame("jelly_walk_left_8", new Vector2(0, -40), new Vector2(91,  0), 101) { SFXPath = "walk_stone" }
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("jelly_walk_left_1", new Vector2(0, -40), new Vector2(0, -0),  101),
                    new AnimationFrame("jelly_walk_left_2", new Vector2(0, -40), new Vector2(0, -12), 101),
                    new AnimationFrame("jelly_walk_left_3", new Vector2(0, -40), new Vector2(0, -20), 101),
                    new AnimationFrame("jelly_walk_left_4", new Vector2(0, -40), new Vector2(0, -51), 101),
                    new AnimationFrame("jelly_walk_left_5", new Vector2(0, -40), new Vector2(0, -59), 151),
                    new AnimationFrame("jelly_walk_left_6", new Vector2(0, -40), new Vector2(0, -23), 151),
                    new AnimationFrame("jelly_walk_left_7", new Vector2(0, -40), new Vector2(0, -29), 121),
                    new AnimationFrame("jelly_walk_left_8", new Vector2(0, -40), new Vector2(0, -46), 101) { SFXPath = "walk_stone" }
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("jelly_walk_left_1", new Vector2(0, -40), new Vector2(0, 0),  101),
                    new AnimationFrame("jelly_walk_left_2", new Vector2(0, -40), new Vector2(0, 12), 101),
                    new AnimationFrame("jelly_walk_left_3", new Vector2(0, -40), new Vector2(0, 20), 101),
                    new AnimationFrame("jelly_walk_left_4", new Vector2(0, -40), new Vector2(0, 51), 101),
                    new AnimationFrame("jelly_walk_left_5", new Vector2(0, -40), new Vector2(0, 59), 151),
                    new AnimationFrame("jelly_walk_left_6", new Vector2(0, -40), new Vector2(0, 23), 151),
                    new AnimationFrame("jelly_walk_left_7", new Vector2(0, -40), new Vector2(0, 29), 121),
                    new AnimationFrame("jelly_walk_left_8", new Vector2(0, -40), new Vector2(0, 46), 101) { SFXPath = "walk_stone" }
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("jelly_attack_left_1", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_2", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_3", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_4", new Vector2(-181, -121), 105) { Key = "hit" },
                    new AnimationFrame("jelly_attack_left_5", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_6", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_7", new Vector2(-181, -121), 105) { Key = "hit" },
                    new AnimationFrame("jelly_attack_left_8", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_9", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_10", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_11", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_12", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_13", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_14", new Vector2(-181, -121), 105)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("jelly_attack_left_1", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_2", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_3", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_4", new Vector2(-181, -121), 105) { Key = "hit" },
                    new AnimationFrame("jelly_attack_left_5", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_6", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_7", new Vector2(-181, -121), 105) { Key = "hit" },
                    new AnimationFrame("jelly_attack_left_8", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_9", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_10", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_11", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_12", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_13", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_14", new Vector2(-181, -121), 105)
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("jelly_attack_left_1", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_2", new Vector2(-181, -121 - 80), 105),
                    new AnimationFrame("jelly_attack_left_3", new Vector2(-181, -121 - 160), 105),
                    new AnimationFrame("jelly_attack_left_4", new Vector2(-181 + 180, -121 - 200), 105) { Key = "hit" },
                    new AnimationFrame("jelly_attack_left_5", new Vector2(-181 + 180, -121 - 200), 105),
                    new AnimationFrame("jelly_attack_left_6", new Vector2(-181 + 180, -121 - 200), 105),
                    new AnimationFrame("jelly_attack_left_7", new Vector2(-181 + 180, -121 - 200), 105) { Key = "hit" },
                    new AnimationFrame("jelly_attack_left_8", new Vector2(-181 + 180, -121 - 200), 105),
                    new AnimationFrame("jelly_attack_left_9", new Vector2(-181 + 180, -121 - 140), 105),
                    new AnimationFrame("jelly_attack_left_10", new Vector2(-181 + 90, -121 - 80), 105),
                    new AnimationFrame("jelly_attack_left_11", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_12", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_13", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_14", new Vector2(-181, -121), 105)
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("jelly_attack_left_1", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_2", new Vector2(-181, -121 + 80), 105),
                    new AnimationFrame("jelly_attack_left_3", new Vector2(-181, -121 + 160), 105),
                    new AnimationFrame("jelly_attack_left_4", new Vector2(-181 + 180, -121 + 200), 105) { Key = "hit" },
                    new AnimationFrame("jelly_attack_left_5", new Vector2(-181 + 180, -121 + 200), 105),
                    new AnimationFrame("jelly_attack_left_6", new Vector2(-181 + 180, -121 + 200), 105),
                    new AnimationFrame("jelly_attack_left_7", new Vector2(-181 + 180, -121 + 200), 105) { Key = "hit" },
                    new AnimationFrame("jelly_attack_left_8", new Vector2(-181 + 180, -121 + 200), 105),
                    new AnimationFrame("jelly_attack_left_9", new Vector2(-181 + 180, -121 + 140), 105),
                    new AnimationFrame("jelly_attack_left_10", new Vector2(-181 + 90, -121 + 80), 105),
                    new AnimationFrame("jelly_attack_left_11", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_12", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_13", new Vector2(-181, -121), 105),
                    new AnimationFrame("jelly_attack_left_14", new Vector2(-181, -121), 105)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("jelly_death_left_1", new Vector2(-42, -123), 120),
                    new AnimationFrame("jelly_death_left_2", new Vector2(-42, -123), 120),
                    new AnimationFrame("jelly_death_left_3", new Vector2(-42, -123), 120),
                    new AnimationFrame("jelly_death_left_4", new Vector2(-42, -123), 120),
                    new AnimationFrame("jelly_death_left_5", new Vector2(-42, -123), 150),
                    new AnimationFrame("jelly_death_left_6", new Vector2(-42, -123), 150),
                    new AnimationFrame("jelly_death_left_7", new Vector2(-42, -123), 150),
                    new AnimationFrame("jelly_death_left_8", new Vector2(-42, -123), 120),
                    new AnimationFrame("jelly_death_left_9", new Vector2(-42, -123), 120),
                    new AnimationFrame("jelly_death_left_10", new Vector2(-42, -123), 120)
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("jelly_death_left_1", new Vector2(-42, -123), 120),
                    new AnimationFrame("jelly_death_left_2", new Vector2(-42, -123), 120),
                    new AnimationFrame("jelly_death_left_3", new Vector2(-42, -123), 120),
                    new AnimationFrame("jelly_death_left_4", new Vector2(-42, -123), 120),
                    new AnimationFrame("jelly_death_left_5", new Vector2(-42, -123), 150),
                    new AnimationFrame("jelly_death_left_6", new Vector2(-42, -123), 150),
                    new AnimationFrame("jelly_death_left_7", new Vector2(-42, -123), 150),
                    new AnimationFrame("jelly_death_left_8", new Vector2(-42, -123), 120),
                    new AnimationFrame("jelly_death_left_9", new Vector2(-42, -123), 120),
                    new AnimationFrame("jelly_death_left_10", new Vector2(-42, -123), 120)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                PortraitPath = "jelly_portrait",
                SpriteDimensions = new Vector2(399, 301),
                DamageTextOffset = new Vector2(0, -310),
                EmitterOffset = new Vector2(100, -20),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -130),
                BoardScale = .3f,
                MapScale = .27f,
                PencilIntensity = 4f,
                FadeSpritesOffset = new Vector2(0, 20)
            };
            character.AnimationSystem.DeathFadeDelay += 200;
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddFrostJellyAnimationSystem(Character character)
        {
            AddJellyAnimationSystem(character);
        }

        static void AddFireJellyAnimationSystem(Character character)
        {
            AddJellyAnimationSystem(character);
        }

        static void AddBullionBullyAnimationSystem(Character character)
        {
            AddJellyAnimationSystem(character);
        }


        static void AddApprenticeAnimationSystem(Character character)
        {
            AddGhoulMageAnimationSystem(character);
        }

        static void AddAcolyteAnimationSystem(Character character)
        {
            AddGhoulMageAnimationSystem(character);
        }

        static void AddWizardAnimationSystem(Character character)
        {
            AddWikiWarriorAnimationSystem(character);
            character.AnimationSystem.BoardScale = .37f;
            character.AnimationSystem.MapScale = .33f;
        }

        static void AddNecromanagerAnimationSystem(Character character)
        {
            AddGhoulMageAnimationSystem(character);
        }

        static void AddGhostAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghost_idle_left_1", 135),
                    new AnimationFrame("ghost_idle_left_2", 135),
                    new AnimationFrame("ghost_idle_left_3", 135),
                    new AnimationFrame("ghost_idle_left_4", 135),
                    new AnimationFrame("ghost_idle_left_5", 135),
                    new AnimationFrame("ghost_idle_left_6", 135),
                    new AnimationFrame("ghost_idle_left_7", 135),
                    new AnimationFrame("ghost_idle_left_8", 135)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghost_idle_left_1", 135),
                    new AnimationFrame("ghost_idle_left_2", 135),
                    new AnimationFrame("ghost_idle_left_3", 135),
                    new AnimationFrame("ghost_idle_left_4", 135),
                    new AnimationFrame("ghost_idle_left_5", 135),
                    new AnimationFrame("ghost_idle_left_6", 135),
                    new AnimationFrame("ghost_idle_left_7", 135),
                    new AnimationFrame("ghost_idle_left_8", 135)
                }
            };
            // Walk Left
            AnimationSequence WalkLeft = new MovingAnimationSequence
            {
                CharacterSource = character,
                Direction = Direction.W,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghost_run_left_1", Vector2.Zero, new Vector2(-55, 0), 91),
                    new AnimationFrame("ghost_run_left_2", Vector2.Zero, new Vector2(-55, 0), 91),
                    new AnimationFrame("ghost_run_left_3", Vector2.Zero, new Vector2(-55, 0), 91),
                    new AnimationFrame("ghost_run_left_4", Vector2.Zero, new Vector2(-55, 0), 91),
                    new AnimationFrame("ghost_run_left_5", Vector2.Zero, new Vector2(-55, 0), 91),
                    new AnimationFrame("ghost_run_left_6", Vector2.Zero, new Vector2(-55, 0), 91),
                    new AnimationFrame("ghost_run_left_7", Vector2.Zero, new Vector2(-55, 0), 91),
                    new AnimationFrame("ghost_run_left_8", Vector2.Zero, new Vector2(-55, 0), 91)
                }
            };
            // Walk Right
            AnimationSequence WalkRight = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.E,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghost_run_left_1", Vector2.Zero, new Vector2(55, 0), 91),
                    new AnimationFrame("ghost_run_left_2", Vector2.Zero, new Vector2(55, 0), 91),
                    new AnimationFrame("ghost_run_left_3", Vector2.Zero, new Vector2(55, 0), 91),
                    new AnimationFrame("ghost_run_left_4", Vector2.Zero, new Vector2(55, 0), 91),
                    new AnimationFrame("ghost_run_left_5", Vector2.Zero, new Vector2(55, 0), 91),
                    new AnimationFrame("ghost_run_left_6", Vector2.Zero, new Vector2(55, 0), 91),
                    new AnimationFrame("ghost_run_left_7", Vector2.Zero, new Vector2(55, 0), 91),
                    new AnimationFrame("ghost_run_left_8", Vector2.Zero, new Vector2(55, 0), 91)
                }
            };
            // Walk Up
            AnimationSequence WalkUp = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.N,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghost_run_left_1", Vector2.Zero, new Vector2(0, -55), 91),
                    new AnimationFrame("ghost_run_left_2", Vector2.Zero, new Vector2(0, -55), 91),
                    new AnimationFrame("ghost_run_left_3", Vector2.Zero, new Vector2(0, -55), 91),
                    new AnimationFrame("ghost_run_left_4", Vector2.Zero, new Vector2(0, -55), 91),
                    new AnimationFrame("ghost_run_left_5", Vector2.Zero, new Vector2(0, -55), 91),
                    new AnimationFrame("ghost_run_left_6", Vector2.Zero, new Vector2(0, -55), 91),
                    new AnimationFrame("ghost_run_left_7", Vector2.Zero, new Vector2(0, -55), 91),
                    new AnimationFrame("ghost_run_left_8", Vector2.Zero, new Vector2(0, -55), 91)
                }
            };
            // Walk Down
            AnimationSequence WalkDown = new MovingAnimationSequence
            {                
                CharacterSource = character,
                Direction = Direction.S,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghost_run_left_1", Vector2.Zero, new Vector2(0, 55), 91),
                    new AnimationFrame("ghost_run_left_2", Vector2.Zero, new Vector2(0, 55), 91),
                    new AnimationFrame("ghost_run_left_3", Vector2.Zero, new Vector2(0, 55), 91),
                    new AnimationFrame("ghost_run_left_4", Vector2.Zero, new Vector2(0, 55), 91),
                    new AnimationFrame("ghost_run_left_5", Vector2.Zero, new Vector2(0, 55), 91),
                    new AnimationFrame("ghost_run_left_6", Vector2.Zero, new Vector2(0, 55), 91),
                    new AnimationFrame("ghost_run_left_7", Vector2.Zero, new Vector2(0, 55), 91),
                    new AnimationFrame("ghost_run_left_8", Vector2.Zero, new Vector2(0, 55), 91)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghost_attack_left_1", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_2", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_3", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_4", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_5", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_6", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_7", new Vector2(-475, -132), 91) { Key = "hit" },
                    new AnimationFrame("ghost_attack_left_8", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_9", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_10", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_11", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_12", new Vector2(-475, -132), 91)
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghost_attack_left_1", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_2", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_3", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_4", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_5", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_6", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_7", new Vector2(-475, -132), 91) { Key = "hit" },
                    new AnimationFrame("ghost_attack_left_8", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_9", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_10", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_11", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_12", new Vector2(-475, -132), 91)
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghost_attack_left_1", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_2", new Vector2(-475 + 130, -132 - 60), 91),
                    new AnimationFrame("ghost_attack_left_3", new Vector2(-475 + 280, -132 - 120), 91),
                    new AnimationFrame("ghost_attack_left_4", new Vector2(-475 + 420, -132 - 180), 91),
                    new AnimationFrame("ghost_attack_left_5", new Vector2(-475 + 560, -132 - 240), 91),
                    new AnimationFrame("ghost_attack_left_6", new Vector2(-475 + 560, -132 - 240), 91),
                    new AnimationFrame("ghost_attack_left_7", new Vector2(-475 + 560, -132 - 240), 91) { Key = "hit" },
                    new AnimationFrame("ghost_attack_left_8", new Vector2(-475 + 560, -132 - 240), 91),
                    new AnimationFrame("ghost_attack_left_9", new Vector2(-475 + 420, -132 - 180), 91),
                    new AnimationFrame("ghost_attack_left_10", new Vector2(-475 + 280, -132 - 120), 91),
                    new AnimationFrame("ghost_attack_left_11", new Vector2(-475 + 130, -132 - 60), 91),
                    new AnimationFrame("ghost_attack_left_12", new Vector2(-475, -132), 91)
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghost_attack_left_1", new Vector2(-475, -132), 91),
                    new AnimationFrame("ghost_attack_left_2", new Vector2(-475 + 150, -132 + 60), 91),
                    new AnimationFrame("ghost_attack_left_3", new Vector2(-475 + 300, -132 + 120), 91),
                    new AnimationFrame("ghost_attack_left_4", new Vector2(-475 + 450, -132 + 180), 91),
                    new AnimationFrame("ghost_attack_left_5", new Vector2(-475 + 600, -132 + 240), 91),
                    new AnimationFrame("ghost_attack_left_6", new Vector2(-475 + 600, -132 + 240), 91),
                    new AnimationFrame("ghost_attack_left_7", new Vector2(-475 + 600, -132 + 240), 91) { Key = "hit" },
                    new AnimationFrame("ghost_attack_left_8", new Vector2(-475 + 600, -132 + 240), 91),
                    new AnimationFrame("ghost_attack_left_9", new Vector2(-475 + 450, -132 + 180), 91),
                    new AnimationFrame("ghost_attack_left_10", new Vector2(-475 + 300, -132 + 120), 91),
                    new AnimationFrame("ghost_attack_left_11", new Vector2(-475 + 150, -132 + 60), 91),
                    new AnimationFrame("ghost_attack_left_12", new Vector2(-475, -132), 91)
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghost_death_left_1", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_2", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_3", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_4", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_5", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_6", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_7", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_8", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_9", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_10", new Vector2(-60, -27), 191),
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("ghost_death_left_1", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_2", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_3", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_4", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_5", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_6", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_7", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_8", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_9", new Vector2(-60, -27), 191),
                    new AnimationFrame("ghost_death_left_10", new Vector2(-60, -27), 191),
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                PortraitPath = "ghost_portrait",
                SpriteDimensions = new Vector2(526, 481),
                DamageTextOffset = new Vector2(0, -470),
                EmitterOffset = new Vector2(120, -20),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -230),
                BoardScale = .295f,
                MapScale = .24f,
                PencilIntensity = 1.5f
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["walk_left"] = WalkLeft;
            character.AnimationSystem.Animations["walk_right"] = WalkRight;
            character.AnimationSystem.Animations["walk_up"] = WalkUp;
            character.AnimationSystem.Animations["walk_down"] = WalkDown;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }
        
        static void AddSpecterAnimationSystem(Character character)
        {
            AddGhostAnimationSystem(character);
            character.AnimationSystem.BoardScale = .2f;
        }

        static void AddLichAnimationSystem(Character character)
        {
            AddGhostAnimationSystem(character);
        }

        static void AddChipperAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_w1", 2000)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_e1", 2000)
                }
            };
            // Idle Up
            AnimationSequence IdleUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_n1", 2000)
                }
            };
            // Idle Down
            AnimationSequence IdleDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_s1", 2000)
                }
            };
            // Idle UpLeft
            AnimationSequence IdleUpLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_nw1", 2000)
                }
            };
            // Idle DownLeft
            AnimationSequence IdleDownLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_sw1", 2000)
                }
            };
            // Idle UpRight
            AnimationSequence IdleUpRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_ne1", 2000)
                }
            };
            // Idle DownRight
            AnimationSequence IdleDownRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_se1", 2000)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_w2", 1),
                    new AnimationFrame("chipper_fire_w2", 60) { Key = "hit" },
                    new AnimationFrame("chipper_fire_w3", 60),
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_e2", 1),
                    new AnimationFrame("chipper_fire_e2", 60) { Key = "hit" },
                    new AnimationFrame("chipper_fire_e3", 60),
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_n2", 1),
                    new AnimationFrame("chipper_fire_n2", 60) { Key = "hit" },
                    new AnimationFrame("chipper_fire_n3", 60),
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_s2", 1),
                    new AnimationFrame("chipper_fire_s2", 60) { Key = "hit" },
                    new AnimationFrame("chipper_fire_s3", 60),
                }
            };
            // Idle UpLeft
            AnimationSequence AttackUpLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_nw2", 1),
                    new AnimationFrame("chipper_fire_nw2", 60) { Key = "hit" },
                    new AnimationFrame("chipper_fire_nw3", 60),
                }
            };
            // Idle DownLeft
            AnimationSequence AttackDownLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_sw2", 1),
                    new AnimationFrame("chipper_fire_sw2", 60) { Key = "hit" },
                    new AnimationFrame("chipper_fire_sw3", 60),
                }
            };
            // Idle UpRight
            AnimationSequence AttackUpRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_ne2", 1),
                    new AnimationFrame("chipper_fire_ne2", 60) { Key = "hit" },
                    new AnimationFrame("chipper_fire_ne3", 60),
                }
            };
            // Idle DownRight
            AnimationSequence AttackDownRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("chipper_fire_se2", 1),
                    new AnimationFrame("chipper_fire_se2", 60) { Key = "hit" },
                    new AnimationFrame("chipper_fire_se3", 60),
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                Orthogonal = true,
                PlaySentryDeath = true,
                MeleeAttackSound = "",
                MeleeHitSound = "sword_hit",
                PortraitPath = "chipper_portrait",
                SpriteDimensions = new Vector2(604, 354),
                DamageTextOffset = new Vector2(0, -350),
                EmitterOffset = new Vector2(80, 10),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                ShadowOffset = new Vector2(0, -30),
                BoardScale = .34f,
                RangedHitTime = 0
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["idle_up"] = IdleUp;
            character.AnimationSystem.Animations["idle_down"] = IdleDown;
            character.AnimationSystem.Animations["idle_up_left"] = IdleUpLeft;
            character.AnimationSystem.Animations["idle_up_right"] = IdleUpRight;
            character.AnimationSystem.Animations["idle_down_left"] = IdleDownLeft;
            character.AnimationSystem.Animations["idle_down_right"] = IdleDownRight;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["attack_up_left"] = AttackUpLeft;
            character.AnimationSystem.Animations["attack_up_right"] = AttackUpRight;
            character.AnimationSystem.Animations["attack_down_left"] = AttackDownLeft;
            character.AnimationSystem.Animations["attack_down_right"] = AttackDownRight;
        }

        static void AddSentryAnimationSystem(Character character)
        {
            AddChipperAnimationSystem(character);
        }

        static void AddDefectiveSentryAnimationSystem(Character character)
        {
            AddSmartSentryAnimationSystem(character);
        }

        static void AddSniperTurretAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_w1", 2000)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_e1", 2000)
                }
            };
            // Idle Up
            AnimationSequence IdleUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_n1", 2000)
                }
            };
            // Idle Down
            AnimationSequence IdleDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_s1", 2000)
                }
            };
            // Idle UpLeft
            AnimationSequence IdleUpLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_nw1", 2000)
                }
            };
            // Idle DownLeft
            AnimationSequence IdleDownLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_sw1", 2000)
                }
            };
            // Idle UpRight
            AnimationSequence IdleUpRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_ne1", 2000)
                }
            };
            // Idle DownRight
            AnimationSequence IdleDownRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_se1", 2000)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_w2", 1),
                    new AnimationFrame("sniper_fire_w2", 60) { Key = "hit" },
                    new AnimationFrame("sniper_fire_w3", 60),
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_e2", 1),
                    new AnimationFrame("sniper_fire_e2", 60) { Key = "hit" },
                    new AnimationFrame("sniper_fire_e3", 60),
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_n2", 1),
                    new AnimationFrame("sniper_fire_n2", 60) { Key = "hit" },
                    new AnimationFrame("sniper_fire_n3", 60),
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_s2", 1),
                    new AnimationFrame("sniper_fire_s2", 60) { Key = "hit" },
                    new AnimationFrame("sniper_fire_s3", 60),
                }
            };
            // Idle UpLeft
            AnimationSequence AttackUpLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_nw2", 1),
                    new AnimationFrame("sniper_fire_nw2", 60) { Key = "hit" },
                    new AnimationFrame("sniper_fire_nw3", 60),
                }
            };
            // Idle DownLeft
            AnimationSequence AttackDownLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_sw2", 1),
                    new AnimationFrame("sniper_fire_sw2", 60) { Key = "hit" },
                    new AnimationFrame("sniper_fire_sw3", 60),
                }
            };
            // Idle UpRight
            AnimationSequence AttackUpRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_ne2", 1),
                    new AnimationFrame("sniper_fire_ne2", 60) { Key = "hit" },
                    new AnimationFrame("sniper_fire_ne3", 60),
                }
            };
            // Idle DownRight
            AnimationSequence AttackDownRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("sniper_fire_se2", 1),
                    new AnimationFrame("sniper_fire_se2", 60) { Key = "hit" },
                    new AnimationFrame("sniper_fire_se3", 60),
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                Orthogonal = true,
                PlaySentryDeath = true,
                MeleeAttackSound = "",
                MeleeHitSound = "sword_hit",
                PortraitPath = "sniper_portrait",
                SpriteDimensions = new Vector2(653, 392),
                DamageTextOffset = new Vector2(0, -350),
                EmitterOffset = new Vector2(80, 10),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                ShadowOffset = new Vector2(0, -30),
                BoardScale = .34f,
                RangedHitTime = 0
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["idle_up"] = IdleUp;
            character.AnimationSystem.Animations["idle_down"] = IdleDown;
            character.AnimationSystem.Animations["idle_up_left"] = IdleUpLeft;
            character.AnimationSystem.Animations["idle_up_right"] = IdleUpRight;
            character.AnimationSystem.Animations["idle_down_left"] = IdleDownLeft;
            character.AnimationSystem.Animations["idle_down_right"] = IdleDownRight;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["attack_up_left"] = AttackUpLeft;
            character.AnimationSystem.Animations["attack_up_right"] = AttackUpRight;
            character.AnimationSystem.Animations["attack_down_left"] = AttackDownLeft;
            character.AnimationSystem.Animations["attack_down_right"] = AttackDownRight;
        }

        static void AddDispenserAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_w1", 2000)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_e1", 2000)
                }
            };
            // Idle Up
            AnimationSequence IdleUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_n1", 2000)
                }
            };
            // Idle Down
            AnimationSequence IdleDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_s1", 2000)
                }
            };
            // Idle UpLeft
            AnimationSequence IdleUpLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_nw1", 2000)
                }
            };
            // Idle DownLeft
            AnimationSequence IdleDownLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_sw1", 2000)
                }
            };
            // Idle UpRight
            AnimationSequence IdleUpRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_ne1", 2000)
                }
            };
            // Idle DownRight
            AnimationSequence IdleDownRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_se1", 2000)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_w2", 1),
                    new AnimationFrame("dispensor_fire_w2", 60) { Key = "hit" },
                    new AnimationFrame("dispensor_fire_w3", 60),
                    new AnimationFrame("dispensor_fire_w4", 60),
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_e2", 1),
                    new AnimationFrame("dispensor_fire_e2", 60) { Key = "hit" },
                    new AnimationFrame("dispensor_fire_e3", 60),
                    new AnimationFrame("dispensor_fire_e4", 60),
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_n2", 1),
                    new AnimationFrame("dispensor_fire_n2", 60) { Key = "hit" },
                    new AnimationFrame("dispensor_fire_n3", 60),
                    new AnimationFrame("dispensor_fire_n4", 60),
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_s2", 1),
                    new AnimationFrame("dispensor_fire_s2", 60) { Key = "hit" },
                    new AnimationFrame("dispensor_fire_s3", 60),
                    new AnimationFrame("dispensor_fire_s4", 60),
                }
            };
            // Idle UpLeft
            AnimationSequence AttackUpLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_nw2", 1),
                    new AnimationFrame("dispensor_fire_nw2", 60) { Key = "hit" },
                    new AnimationFrame("dispensor_fire_nw3", 60),
                    new AnimationFrame("dispensor_fire_nw4", 60),
                }
            };
            // Idle DownLeft
            AnimationSequence AttackDownLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_sw2", 1),
                    new AnimationFrame("dispensor_fire_sw2", 60) { Key = "hit" },
                    new AnimationFrame("dispensor_fire_sw3", 60),
                    new AnimationFrame("dispensor_fire_sw4", 60),
                }
            };
            // Idle UpRight
            AnimationSequence AttackUpRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_ne2", 1),
                    new AnimationFrame("dispensor_fire_ne2", 60) { Key = "hit" },
                    new AnimationFrame("dispensor_fire_ne3", 60),
                    new AnimationFrame("dispensor_fire_ne4", 60),
                }
            };
            // Idle DownRight
            AnimationSequence AttackDownRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("dispensor_fire_se2", 1),
                    new AnimationFrame("dispensor_fire_se2", 60) { Key = "hit" },
                    new AnimationFrame("dispensor_fire_se3", 60),
                    new AnimationFrame("dispensor_fire_se4", 60),
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                Orthogonal = true,
                PlaySentryDeath = true,
                MeleeAttackSound = "",
                MeleeHitSound = "sword_hit",
                PortraitPath = "dispensor_portrait",
                SpriteDimensions = new Vector2(604, 354),
                DamageTextOffset = new Vector2(0, -350),
                EmitterOffset = new Vector2(80, 10),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                ShadowOffset = new Vector2(0, -30),
                BoardScale = .34f,
                RangedHitTime = 0
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["idle_up"] = IdleUp;
            character.AnimationSystem.Animations["idle_down"] = IdleDown;
            character.AnimationSystem.Animations["idle_up_left"] = IdleUpLeft;
            character.AnimationSystem.Animations["idle_up_right"] = IdleUpRight;
            character.AnimationSystem.Animations["idle_down_left"] = IdleDownLeft;
            character.AnimationSystem.Animations["idle_down_right"] = IdleDownRight;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["attack_up_left"] = AttackUpLeft;
            character.AnimationSystem.Animations["attack_up_right"] = AttackUpRight;
            character.AnimationSystem.Animations["attack_down_left"] = AttackDownLeft;
            character.AnimationSystem.Animations["attack_down_right"] = AttackDownRight;
        }

        static void AddBrewsterAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("mortar_idle1", 170),
                    new AnimationFrame("mortar_idle2", 120),
                    new AnimationFrame("mortar_idle3", 120),
                    new AnimationFrame("mortar_idle4", 120),
                    new AnimationFrame("mortar_idle5", 150),
                    new AnimationFrame("mortar_idle6", 170),
                    new AnimationFrame("mortar_idle7", 170),
                    new AnimationFrame("mortar_idle8", 170)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("mortar_idle1", 170),
                    new AnimationFrame("mortar_idle2", 120),
                    new AnimationFrame("mortar_idle3", 120),
                    new AnimationFrame("mortar_idle4", 120),
                    new AnimationFrame("mortar_idle5", 150),
                    new AnimationFrame("mortar_idle6", 170),
                    new AnimationFrame("mortar_idle7", 170),
                    new AnimationFrame("mortar_idle8", 170)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("mortar_fire1", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire2", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire3", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire4", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire5", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire6", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire7", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire8", new Vector2(-10, -165), 120),
                    new AnimationFrame("mortar_fire9", new Vector2(-10, -165), 150) { Key = "hit" },
                    new AnimationFrame("mortar_fire8", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire7", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire6", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire5", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire4", new Vector2(-10, -165), 80),
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("mortar_fire1", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire2", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire3", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire4", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire5", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire6", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire7", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire8", new Vector2(-10, -165), 120),
                    new AnimationFrame("mortar_fire9", new Vector2(-10, -165), 150) { Key = "hit" },
                    new AnimationFrame("mortar_fire8", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire7", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire6", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire5", new Vector2(-10, -165), 80),
                    new AnimationFrame("mortar_fire4", new Vector2(-10, -165), 80),
                }
            };
            // Die Left
            AnimationSequence DieLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("mortar_death1", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death2", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death3", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death4", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death5", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death6", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death7", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death8", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death9", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death10", new Vector2(0, 0), 120),
                }
            };
            // Die Right
            AnimationSequence DieRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                AddOffset = true,
                Flipped = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("mortar_death1", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death2", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death3", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death4", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death5", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death6", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death7", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death8", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death9", new Vector2(0, 0), 120),
                    new AnimationFrame("mortar_death10", new Vector2(0, 0), 120),
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                MeleeAttackSound = "",
                MeleeHitSound = "take_hit",
                PortraitPath = "mortar_portrait",
                SpriteDimensions = new Vector2(690, 567),
                DamageTextOffset = new Vector2(0, -410),
                ShadowOffset = new Vector2(0, -20),
                EmitterOffset = new Vector2(180, -270),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -130),
                BoardScale = .3f,
                MapScale = .3f,
                StrokeSize = 0,
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["cast_left"] = AttackLeft;
            character.AnimationSystem.Animations["cast_right"] = AttackRight;
            character.AnimationSystem.Animations["die_left"] = DieLeft;
            character.AnimationSystem.Animations["die_right"] = DieRight;
        }

        static void AddSmartSentryAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_w1", 2000)
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_e1", 2000)
                }
            };
            // Idle Up
            AnimationSequence IdleUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_n1", 2000)
                }
            };
            // Idle Down
            AnimationSequence IdleDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_s1", 2000)
                }
            };
            // Idle UpLeft
            AnimationSequence IdleUpLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_nw1", 2000)
                }
            };
            // Idle DownLeft
            AnimationSequence IdleDownLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_sw1", 2000)
                }
            };
            // Idle UpRight
            AnimationSequence IdleUpRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_ne1", 2000)
                }
            };
            // Idle DownRight
            AnimationSequence IdleDownRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_se1", 2000)
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_w2", 1),
                    new AnimationFrame("smart_sentry_fire_w2", 60) { Key = "hit" },
                    new AnimationFrame("smart_sentry_fire_w3", 60),
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_e2", 1),
                    new AnimationFrame("smart_sentry_fire_e2", 60) { Key = "hit" },
                    new AnimationFrame("smart_sentry_fire_e3", 60),
                }
            };
            // Attack Up
            AnimationSequence AttackUp = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_n2", 1),
                    new AnimationFrame("smart_sentry_fire_n2", 60) { Key = "hit" },
                    new AnimationFrame("smart_sentry_fire_n3", 60),
                }
            };
            // Attack Down
            AnimationSequence AttackDown = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_s2", 1),
                    new AnimationFrame("smart_sentry_fire_s2", 60) { Key = "hit" },
                    new AnimationFrame("smart_sentry_fire_s3", 60),
                }
            };
            // Idle UpLeft
            AnimationSequence AttackUpLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_nw2", 1),
                    new AnimationFrame("smart_sentry_fire_nw2", 60) { Key = "hit" },
                    new AnimationFrame("smart_sentry_fire_nw3", 60),
                }
            };
            // Idle DownLeft
            AnimationSequence AttackDownLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_sw2", 1),
                    new AnimationFrame("smart_sentry_fire_sw2", 60) { Key = "hit" },
                    new AnimationFrame("smart_sentry_fire_sw3", 60),
                }
            };
            // Idle UpRight
            AnimationSequence AttackUpRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_ne2", 1),
                    new AnimationFrame("smart_sentry_fire_ne2", 60) { Key = "hit" },
                    new AnimationFrame("smart_sentry_fire_ne3", 60),
                }
            };
            // Idle DownRight
            AnimationSequence AttackDownRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("smart_sentry_fire_se2", 1),
                    new AnimationFrame("smart_sentry_fire_se2", 60) { Key = "hit" },
                    new AnimationFrame("smart_sentry_fire_se3", 60),
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                Orthogonal = true,
                PlaySentryDeath = true,
                MeleeAttackSound = "",
                MeleeHitSound = "sword_hit",
                PortraitPath = "smart_sentry_portrait",
                SpriteDimensions = new Vector2(604, 354),
                DamageTextOffset = new Vector2(0, -400),
                EmitterOffset = new Vector2(80, 10),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                ShadowOffset = new Vector2(0, -35),
                BoardScale = .34f,
                RangedHitTime = 0
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["idle_up"] = IdleUp;
            character.AnimationSystem.Animations["idle_down"] = IdleDown;
            character.AnimationSystem.Animations["idle_up_left"] = IdleUpLeft;
            character.AnimationSystem.Animations["idle_up_right"] = IdleUpRight;
            character.AnimationSystem.Animations["idle_down_left"] = IdleDownLeft;
            character.AnimationSystem.Animations["idle_down_right"] = IdleDownRight;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_up"] = AttackUp;
            character.AnimationSystem.Animations["attack_down"] = AttackDown;
            character.AnimationSystem.Animations["attack_up_left"] = AttackUpLeft;
            character.AnimationSystem.Animations["attack_up_right"] = AttackUpRight;
            character.AnimationSystem.Animations["attack_down_left"] = AttackDownLeft;
            character.AnimationSystem.Animations["attack_down_right"] = AttackDownRight;
        }

        static void AddSawTurretAnimationSystem(Character character)
        {
            // Idle Left
            AnimationSequence IdleLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                LoopIndex = 3,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("saw_turret_dispense_1", 200),
                    new AnimationFrame("saw_turret_dispense_2", 200),
                    new AnimationFrame("saw_turret_dispense_3", 200),
                    new AnimationFrame("saw_turret_idle_1", 200),
                    new AnimationFrame("saw_turret_idle_2", 200),
                    new AnimationFrame("saw_turret_idle_3", 200),
                    new AnimationFrame("saw_turret_idle_4", 200),
                }
            };
            // Idle Right
            AnimationSequence IdleRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                LoopIndex = 3,
                Loop = true,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("saw_turret_dispense_1", 200),
                    new AnimationFrame("saw_turret_dispense_2", 200),
                    new AnimationFrame("saw_turret_dispense_3", 200),
                    new AnimationFrame("saw_turret_idle_1", 200),
                    new AnimationFrame("saw_turret_idle_2", 200),
                    new AnimationFrame("saw_turret_idle_3", 200),
                    new AnimationFrame("saw_turret_idle_4", 200),
                }
            };
            // Attack Left
            AnimationSequence AttackLeft = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("saw_turret_fire1", 40),
                    new AnimationFrame("saw_turret_fire2", 40) { Key = "hit" },
                    new AnimationFrame("saw_turret_fire3", 40),
                    new AnimationFrame("saw_turret_fire4", 40),
                    new AnimationFrame("saw_turret_fire5", 40),
                }
            };
            // Attack Right
            AnimationSequence AttackRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("saw_turret_fire1", 40),
                    new AnimationFrame("saw_turret_fire2", 40) { Key = "hit" },
                    new AnimationFrame("saw_turret_fire3", 40),
                    new AnimationFrame("saw_turret_fire4", 40),
                    new AnimationFrame("saw_turret_fire5", 40),
                }
            };
            // hack to make sure it loads all our sprites
            AnimationSequence AttackDownRight = new StaticAnimationSequence
            {
                CharacterSource = character,
                Frames = new List<AnimationFrame>
                {
                    new AnimationFrame("saw_turret_blade_1",1),
                    new AnimationFrame("saw_turret_blade_2",1),
                    new AnimationFrame("saw_turret_blade_3",1),
                    new AnimationFrame("saw_turret_blade_4",1),
                    new AnimationFrame("saw_turret_blade_5",1),
                    new AnimationFrame("saw_turret_blade_6",1),
                    new AnimationFrame("saw_turret_dispense_1",1),
                    new AnimationFrame("saw_turret_dispense_2",1),
                    new AnimationFrame("saw_turret_dispense_3",1),
                    new AnimationFrame("saw_turret_idle_1",1),
                    new AnimationFrame("saw_turret_idle_2",1),
                    new AnimationFrame("saw_turret_idle_3",1),
                    new AnimationFrame("saw_turret_idle_4",1),
                    new AnimationFrame("saw_turret_fire_bg",1),
                    new AnimationFrame("saw_turret_fire1",1),
                    new AnimationFrame("saw_turret_fire2",1),
                    new AnimationFrame("saw_turret_fire3",1),
                    new AnimationFrame("saw_turret_fire4",1),
                    new AnimationFrame("saw_turret_fire5",1)
                }
            };

            character.AnimationSystem = new AnimationSystem
            {
                PlaySentryDeath = true,
                MeleeAttackSound = "",
                MeleeHitSound = "sword_hit",
                PortraitPath = "smart_sentry_portrait",
                SpriteDimensions = new Vector2(482, 410),
                DamageTextOffset = new Vector2(0, -400),
                EmitterOffset = new Vector2(80, 10),
                SmokeOffset = new Vector2(-150, 20),
                CenterOffset = new Vector2(0, -200),
                ShadowOffset = new Vector2(0, -35),
                BoardScale = .35f,
                RangedHitTime = 0
            };
            character.AnimationSystem.Animations["idle_left"] = IdleLeft;
            character.AnimationSystem.Animations["idle_right"] = IdleRight;
            character.AnimationSystem.Animations["attack_left"] = AttackLeft;
            character.AnimationSystem.Animations["attack_right"] = AttackRight;
            character.AnimationSystem.Animations["attack_down_right"] = AttackDownRight;
        }
    }
}
