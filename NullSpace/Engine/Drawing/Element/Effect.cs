using Microsoft.Xna.Framework.Graphics;

namespace NullSpace;

public partial class NullSpace
{
    public enum EffectType {
        // strokes
        Stroke, HeroStroke, ItemStroke, SummonStroke, EnemyStroke,
        LegendaryItemStroke, TextStroke, BlackStroke, EnemySummonStroke,
        CursedStroke, MadnessStroke, DeviceStroke,
        // colors
        Frost, Illusory, Summon, EnemySummon, Selected, Unselected, Darken1,
        WaitingDark, CombatColor, Spectral, Wonder, Wet, Wet2, Cursed, Holy,
        Golden, Poisoned, Damp, Blacked, Slimed, Noise, FireSlime, Darken3,
        Darken2, Blue, Elite, Lighten1, Lighten2, FireJelly, FrostJelly,
        FrostSlime, RatColor, StoneGolem, GoldArmor, MoltenGold, DeathFade,
        EnemyTactic, PartyTactic, PartyStrategy, Haunted, TrinketSlimed,
        TrinketInidicator, UnFitInidicator, Desaturate, Gelatin, GoldBody,
        WonderAnvil, MeetingWin, MeetingLoss, ButtonEffect3,
        // gradients
        Gradient1, Gradient2, Gradient3, Gradient4, Gradient5, Linear_Gradient,
        // glows
        EventGlow, BattleChestGlow, BattleChestLootBeam, LootBeam,
        LegendaryDescGlow, DivineTitleBar, DoorGlow, DoorGlow2,
        ChestLootBeam, DivineItemBg, SquareEventGlow, StrokeGlow,
        StaticLootBeam, Lazer, NewItemGlow, BossTransitionBeam,
        HeroTransitionBeam, LegendaryBeam, ItemLootBeam, Aura,
        MeetingBar, MeetingInProgress, FancyButtonGlow,
        // level up
        LevelUp1Front, LevelUp1Back, LevelUp2Front, LevelUp2Back,
        LevelUp3Front, LevelUp3Back, LevelUp4Front, LevelUp4Back,
        Buff1Front, Buff1Back, Buff2Front, Buff2Back,
        Buff3Front, Buff3Back, Buff4Front, Buff4Back,
        // masks
        IncludeMask, RoundMask, BWMask, InverseRectangleMask, 
        ActiveBWMask,
        // pattern
        Pattern1, Pattern2, Pattern3, Pattern4, Pattern5, Pattern6, Pattern7,
        // lights
        TorchLight, WindowLight, CandleLight, 
        // smoke/fog
        FoW, Fog1, Fog2, PoisonFog, Miasma, LynchianNoise, FBM1,
        LunarRune, FleshRune, IllusionRune, TerraRune, Device, Ritual,
        FightButton, FatigueAura, FocusSmoke, Snow1, Snow2, Thinking,
        // misc box effects
        CooldownRadial, CooldownRadial2, Casting, Portal, Indicator, 
        RightBookPage, LeftBookPage, ZapDistort, TacticsPage, ButtonEffect2,
        Deploy_Indicator, Skew, EndCap, ButtonEffect1, Fisheye, Fisheye2,
        Static,
        // blur
        DesaturatedBlur, BlueBlur, Pixelate, Blur,
        // projectile effects
        Zap, VoidZap, VoidShell, VoidBlessing, VoidSphere, Stealth, LightShell,
        Penumbra, FireCore, Shielded, IceCore, ArcaneMissile, BallLighting,
        FrozenOrb, StarBeam, IceBeam, ChaosBeam, IcePulse1, IcePulse2, 
        LunarPulse1, LunarPulse2, FirePulse1, FirePulse2, HealingMissile,
        Healing_Orb, Petrified,
        // border
        Border, BorderRadius, Pencil
    }

    public abstract partial class Element
    {
        public virtual void AddEffectAgent(EffectAgent effect)
        {
            EffectAgents.Add(effect);
        }

        public virtual EffectAgent AddEffect(EffectType type)
        {
            if (this is CompoundElement || this is Button)
            {
                Oops();
                return null;
            }

            long MsEllapsed = 0;
            if (this.GetScreen() != null)
                MsEllapsed = this.GetScreen().MSElapsed;

            // from these effects, make the appropriate effect agent
            EffectAgent result = new EffectAgent();
            result.Priority = 10;
            switch (type)
            {
                case EffectType.Unselected:
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["R"] = .38f;
                    result.Parameters["G"] = .38f;
                    result.Parameters["B"] = .38f;
                    result.Priority = 2;
                    break;
                case EffectType.Darken1:
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["R"] = .55f;
                    result.Parameters["G"] = .55f;
                    result.Parameters["B"] = .55f;
                    result.Priority = 2;
                    break;
                case EffectType.Darken2:
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["R"] = .75f;
                    result.Parameters["G"] = .75f;
                    result.Parameters["B"] = .75f;
                    result.Priority = 2;
                    break;
                case EffectType.Darken3:
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["R"] = .35f;
                    result.Parameters["G"] = .35f;
                    result.Parameters["B"] = .35f;
                    result.Priority = 2;
                    break;
                case EffectType.WaitingDark:
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["R"] = .55f;
                    result.Parameters["G"] = .55f;
                    result.Parameters["B"] = .55f;
                    result.Priority = 2;
                    break;
                case EffectType.CombatColor:
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["R"] = 1f;
                    result.Parameters["G"] = 1f;
                    result.Parameters["B"] = 1f;
                    result.Priority = 2;
                    break;
                case EffectType.Lighten1:
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["R"] = 1.35f;
                    result.Parameters["G"] = 1.35f;
                    result.Parameters["B"] = 1.35f;
                    result.Priority = 2;
                    break;
                case EffectType.Lighten2:
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["R"] = 1.7f;
                    result.Parameters["G"] = 1.7f;
                    result.Parameters["B"] = 1.7f;
                    result.Priority = 2;
                    break; 
                case EffectType.Wet:
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["R"] = .7f;
                    result.Parameters["G"] = .7f;
                    result.Parameters["B"] = .8f;
                    result.Priority = 2;
                    break;
                case EffectType.Wet2:
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["R"] = .8f;
                    result.Parameters["G"] = .8f;
                    result.Parameters["B"] = .9f;
                    result.Priority = 2;
                    break;
                case EffectType.Elite:
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["R"] = 1.25f;
                    result.Parameters["G"] = .8f;
                    result.Parameters["B"] = .8f;
                    result.Priority = 2;
                    break;
                case EffectType.Blacked:
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["R"] = 0f;
                    result.Parameters["G"] = 0f;
                    result.Parameters["B"] = 0f;
                    result.Priority = 2;
                    break;
                case EffectType.Spectral:
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["R"] = 215 / 255f;
                    result.Parameters["G"] = 164 / 255f;
                    result.Parameters["B"] = 275 / 255f;
                    result.Parameters["Saturation"] = 0f;
                    result.Priority = 2;
                    break;
                case EffectType.Golden:
                    result.Parameters["R"] = 177 / 255f * 1.5f;
                    result.Parameters["G"] = 164 / 255f * 1.5f;
                    result.Parameters["B"] = 25 / 255f * 1.5f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Priority = 2;
                    break; 
                case EffectType.Desaturate:
                    result.Parameters["R"] = 1f;
                    result.Parameters["G"] = 1f;
                    result.Parameters["B"] = 1f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["Saturation"] = 0f;
                    result.Priority = 2;
                    break;
                case EffectType.Gelatin:
                    result.Parameters["R"] = .5f;
                    result.Parameters["G"] = 1.2f;
                    result.Parameters["B"] = .7f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["Saturation"] = 0f;
                    Alpha = .9f;
                    result.Priority = 2;
                    break;
                case EffectType.Cursed:
                    result.Parameters["R"] = 1.15f;
                    result.Parameters["G"] = .85f;
                    result.Parameters["B"] = .8f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["Saturation"] = 0f;
                    result.Priority = 2;
                    break;
                case EffectType.MeetingInProgress:
                    result.Parameters["R"] = 2.7f;
                    result.Parameters["G"] = 2.4f;
                    result.Parameters["B"] = 1.0f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["Saturation"] = 0f;
                    result.Priority = 10;
                    break;
                case EffectType.MeetingWin:
                    result.Parameters["R"] = 1.3f;
                    result.Parameters["G"] = 1.9f;
                    result.Parameters["B"] = 2.7f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["Saturation"] = 0f;
                    result.Priority = 10;
                    break;
                case EffectType.MeetingLoss:
                    result.Parameters["R"] = 2.4f;
                    result.Parameters["G"] = 0.7f;
                    result.Parameters["B"] = 2.7f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["Saturation"] = 0f;
                    result.Priority = 10;
                    break;
                case EffectType.Holy:
                    result.Parameters["R"] = 1.15f;
                    result.Parameters["G"] = 1.15f;
                    result.Parameters["B"] = 1.25f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["Saturation"] = 0f;
                    result.Priority = 2;
                    break;
                case EffectType.Haunted:
                    result.Parameters["R"] = 1f;
                    result.Parameters["G"] = 1.45f;
                    result.Parameters["B"] = 1.85f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["Saturation"] = 1f;
                    //this.Alpha = .6f;
                    result.Priority = 2;
                    break;
                case EffectType.TrinketSlimed:
                    result.Parameters["R"] = .4f;
                    result.Parameters["G"] = 1.15f;
                    result.Parameters["B"] = .7f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["Saturation"] = 1f;
                    Alpha = .8f;
                    result.Priority = 2;
                    break;
                case EffectType.FireSlime:
                    result.Parameters["R"] = 1.65f;
                    result.Parameters["G"] = .65f;
                    result.Parameters["B"] = .2f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["Saturation"] = 0f;
                    result.Priority = 2;
                    break; 
                case EffectType.FrostSlime:
                    result.Parameters["R"] = 1f;
                    result.Parameters["G"] = .9f;
                    result.Parameters["B"] = 3.5f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Priority = 2;
                    break;
                case EffectType.FireJelly:
                    result.Parameters["R"] = 3.5f;
                    result.Parameters["G"] = .5f;
                    result.Parameters["B"] = .45f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Priority = 2;
                    break;
                case EffectType.FrostJelly:
                    result.Parameters["R"] = .8f;
                    result.Parameters["G"] = .75f;
                    result.Parameters["B"] = 1.4f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Priority = 2;
                    break;
                case EffectType.RatColor:
                    result.Parameters["R"] = .9f + (float)Random.NextDouble() * .2f;
                    result.Parameters["G"] = .9f + (float)Random.NextDouble() * .2f;
                    result.Parameters["B"] = .9f + (float)Random.NextDouble() * .2f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    float darken = -.2f * (float)Random.NextDouble() + .1f;
                    result.Parameters["R"] += darken;
                    result.Parameters["G"] += darken;
                    result.Parameters["B"] += darken;
                    result.Priority = 2;
                    break;
                case EffectType.StoneGolem:
                    result.Parameters["R"] = 1f;
                    result.Parameters["G"] = 1f;
                    result.Parameters["B"] = 1f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["RContrast"] = 1f;
                    result.Parameters["GContrast"] = 1f;
                    result.Parameters["BContrast"] = 1f;
                    result.Parameters["Saturation"] = 0f;
                    result.Priority = 2;
                    break;
                case EffectType.GoldArmor:
                    result.Parameters["R"] = 1.4f;
                    result.Parameters["G"] = 1.14f;
                    result.Parameters["B"] = .3f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["Saturation"] = 0f;
                    result.Priority = 2;
                    break; 
                case EffectType.GoldBody:
                    result.Parameters["R"] = 1.7f;
                    result.Parameters["G"] = 1.2f;
                    result.Parameters["B"] = .3f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["Saturation"] = 0f;
                    result.Priority = 2;
                    break;
                case EffectType.MoltenGold:
                    result.Parameters["R"] = 1.12f;
                    result.Parameters["G"] = .87f;
                    result.Parameters["B"] = .3f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    result.Parameters["Saturation"] = 0f;
                    result.Priority = 2;
                    break;
                case EffectType.EnemyTactic:
                    result.Parameters["R"] = 1f;
                    result.Parameters["G"] = 1f;
                    result.Parameters["B"] = 1f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    //result.Parameters["Saturation"] = 0f;
                    result.Priority = 2;
                    break;
                case EffectType.PartyTactic:
                    result.Parameters["R"] = 1f;
                    result.Parameters["G"] = 1f;
                    result.Parameters["B"] = 1f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    //result.Parameters["Saturation"] = 0f;
                    result.Priority = 2;
                    break;
                case EffectType.PartyStrategy:
                    result.Parameters["R"] = 1f;
                    result.Parameters["G"] = 1f;
                    result.Parameters["B"] = 1f;
                    result.Type = EffectAgentType.ColorShift;
                    result.Effect = Effects["color_shift"];
                    //result.Parameters["Saturation"] = 0f;
                    result.Priority = 2;
                    break;
                case EffectType.Wonder:
                    result.Effect = Effects["wonder"];
                    result.Type = EffectAgentType.Wonder;
                    result.TimeScale = .05f;
                    result.Parameters["scale"] = 1f;
                    result.Priority = 2;
                    break;
                case EffectType.WonderAnvil:
                    result.Effect = Effects["wonder"];
                    result.Type = EffectAgentType.Wonder;
                    result.TimeScale = .05f;
                    result.Parameters["scale"] = .25f;
                    result.Priority = 2;
                    break;
                case EffectType.Static:
                    result.Type = EffectAgentType.TvStatic;
                    result.Effect = Effects["static"];
                    result.TimeScale = .01f;
                    result.Priority = 2;
                    break;
                // skew
                case EffectType.Skew:
                    result.Effect = Effects["skew"];
                    result.Type = EffectAgentType.Skew;
                    result.Priority = 2;
                    break;
                // glows
                case EffectType.StrokeGlow:
                    BlendState = BlendState.Additive;
                    result.Parameters["G"] = 118 / 255f;
                    result.Parameters["B"] = 64 / 255f;
                    result.Parameters["Alpha1"] = 1f;
                    result.Parameters["X"] = 0f;
                    result.Parameters["Radius"] = .016f;
                    result.Parameters["R"] = 167 / 255f;
                    result.Type = EffectAgentType.StrokeGlow;
                    result.Effect = Effects["strokeGlow"];
                    break;
                case EffectType.Aura:
                    BlendState = BlendState.Additive;
                    result.Parameters["R"] = 167 / 255f;
                    result.Parameters["G"] = 118 / 255f;
                    result.Parameters["B"] = 64 / 255f;
                    result.Parameters["Alpha1"] = 1;
                    result.Parameters["X"] = 0;
                    result.Parameters["Radius"] = .016f;
                    result.TimeScale = 100f;
                    result.Type = EffectAgentType.StrokeGlow;
                    result.Effect = Effects["strokeGlow"];
                    break;
                case EffectType.EventGlow:
                    BlendState = BlendState.Additive;
                    result.Parameters["G"] = 118 / 255f;
                    result.Parameters["B"] = 64 / 255f;
                    result.Parameters["X"] = 0f;
                    result.TimeOffset = 60000 * (float)Random.NextDouble();
                    result.Parameters["R"] = 167 / 255f;
                    result.Type = EffectAgentType.ColorSmoke;
                    result.Effect = Effects["colorSmoke"];
                break;
                case EffectType.SquareEventGlow:
                    BlendState = BlendState.Additive;
                    result.Parameters["G"] = 118 / 255f;
                    result.Parameters["B"] = 64 / 255f;
                    result.Parameters["Alpha1"] = 1f;
                    result.Parameters["X"] = 0f;
                    result.Parameters["Radius"] = 40f;
                    result.Parameters["R"] = 167 / 255f;
                    result.Type = EffectAgentType.RectColorSmoke;
                    result.Effect = Effects["colorSmoke2"];
                break;
                case EffectType.NewItemGlow:
                    BlendState = BlendState.Additive;
                    result.Parameters["G"] = 118 / 255f * 2;
                    result.Parameters["B"] = 64 / 255f * 2;
                    result.Parameters["Alpha1"] = 1f;
                    result.Parameters["X"] = 0f;
                    result.Parameters["Radius"] = 30f;
                    result.Parameters["R"] = 167 / 255f * 2;
                    result.Type = EffectAgentType.RectColorSmoke;
                    result.Effect = Effects["colorSmoke2"];
                break; 
                case EffectType.LegendaryDescGlow:
                    BlendState = BlendState.Additive;
                    result.Parameters["R"] = 1f;
                    result.Parameters["G"] = .8f;
                    result.Parameters["B"] = .2f;
                    result.Parameters["Alpha1"] = .6f;
                    result.Parameters["X"] = 0f;
                    result.Parameters["Radius"] = 40f;
                    result.Type = EffectAgentType.RectColorSmoke;
                    result.Effect = Effects["colorSmoke2"];
                break;
                case EffectType.DivineTitleBar:
                    result.Parameters["R"] = 180 / 255f;
                    result.Parameters["G"] = 204 / 255f;
                    result.Parameters["B"] = 214 / 255f;
                    result.Parameters["Alpha1"] = 1f;
                    result.TimeScale = .0002f;
                    result.Parameters["Radius"] = 1f;
                    result.TimeOffset = MsEllapsed;
                    result.Type = EffectAgentType.Portal;
                    result.Effect = Effects["portalEffect2"];

                    GetScreen().Animations["effectAnim" + Hash++] = new CustomAnimation(0, delegate
                    {
                        result.TimeOffset = MsEllapsed;
                    });
                    break;
                case EffectType.DivineItemBg:
                    result.Parameters["R"] = 166 / 255f;
                    result.Parameters["G"] = 223 / 255f;
                    result.Parameters["B"] = 222 / 255f;
                    result.Parameters["Alpha1"] = .45f;
                    result.TimeScale = .0002f;
                    result.Parameters["Radius"] = 1f;
                    result.TimeOffset = MsEllapsed;
                    result.Type = EffectAgentType.Portal;
                    result.Effect = Effects["portalEffect2"];

                    GetScreen().Animations["effectAnim" + Hash++] = new CustomAnimation(0, delegate
                    {
                        result.TimeOffset = MsEllapsed;
                    });
                    break;
                case EffectType.FightButton:
                    result.Type = EffectAgentType.RuneEffect;
                    result.Effect = Effects["fightButtonEffect"];
                    result.TimeScale = .001f + (.00025f * (float)Random.NextDouble() - .000125f);
                    result.TimeOffset = Random.Next(50000);
                    result.Parameters["R"] = .61f;
                    result.Parameters["G"] = .6f;
                    result.Parameters["B"] = .8f;
                    break;
                case EffectType.ButtonEffect1:
                    result.Type = EffectAgentType.ButtonEffect;
                    result.Effect = Effects["button_effect"];
                    result.Parameters["Distortion"] = 1f;
                    result.TimeScale = .0002f;
                    result.TimeOffset = -MsEllapsed;
                    break;
                case EffectType.ButtonEffect2:
                    result.Type = EffectAgentType.ButtonEffect2;
                    result.Effect = Effects["button_effect2"];
                    result.Parameters["Distortion"] = 1f;
                    result.TimeScale = .0002f;
                    result.TimeOffset = -MsEllapsed + Random.Next(20000);
                    break;
                case EffectType.ButtonEffect3:
                    result.Type = EffectAgentType.ButtonEffect2;
                    result.Effect = Effects["button_effect3"];
                    result.Parameters["Distortion"] = 1f;
                    result.TimeScale = .0002f;
                    result.TimeOffset = -MsEllapsed + Random.Next(20000);
                    break;
                case EffectType.FancyButtonGlow:
                    result.Type = EffectAgentType.ButtonEffect;
                    result.Effect = Effects["fancy_button_glow"];
                    result.Parameters["Distortion"] = 1f;
                    result.TimeScale = .0002f;
                    result.TimeOffset = -MsEllapsed + Random.Next(20000);
                    break;
                case EffectType.Fisheye:
                    result.Type = EffectAgentType.Fisheye;
                    result.Effect = Effects["fisheye_distort"];
                    result.Priority = 12;
                    break;
                case EffectType.Fisheye2:
                    result.Type = EffectAgentType.Fisheye;
                    result.Effect = Effects["fisheye_distort2"];
                    result.Priority = 12;
                    break;
                case EffectType.FatigueAura:
                    result.Type = EffectAgentType.ColorSmoke;
                    result.Effect = Effects["colorSmoke"];
                    result.Parameters["R"] = .95f * 4f;
                    result.Parameters["G"] = .25f * 4f;
                    result.Parameters["B"] = .1f * 4f;
                    result.Parameters["Alpha1"] = 4f;
                    result.Parameters["X"] = 3f;
                    break;
                case EffectType.FocusSmoke:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Portal;
                    result.Effect = Effects["portalEffect"];
                    result.TimeScale = .00004f;
                    result.TimeOffset = 60000 * (float)Random.NextDouble();
                    result.Parameters["Radius"] = 2f;
                    result.Parameters["R"] = .17f;
                    result.Parameters["G"] = .11f;
                    result.Parameters["B"] = .19f;
                    result.Parameters["Alpha1"] = .9f;
                    GetScreen().Animations["effectAnim" + Hash++] = new CustomAnimation(0, delegate
                    {
                        result.TimeOffset = Root.MSElapsed;
                    })
                    { FrameLength = 80 };
                    break;
                case EffectType.Snow1:
                    result.Type = EffectAgentType.Snow1;
                    result.Effect = Effects["snow1"];
                    result.TimeOffset = 0;
                    result.TimeScale = .0000000001f;
                    result.Parameters["l1a"] = .75f;
                    result.Parameters["l2a"] = .85f;
                    result.Parameters["l3a"] = 0;
                    result.Parameters["l4a"] = 0;
                    result.Parameters["l5a"] = 0;
                    result.Parameters["l1x"] = -.8f * 0.1f;
                    result.Parameters["l1y"] = 1.8f * 0.1f;
                    result.Parameters["l2x"] = -.8f * 0.2f;
                    result.Parameters["l2y"] = 1.8f * 0.2f;
                    result.Parameters["l3x"] = 0;
                    result.Parameters["l3y"] = 0;
                    result.Parameters["l4x"] = 0;
                    result.Parameters["l4y"] = 0;
                    result.Parameters["l5x"] = 0;
                    result.Parameters["l5y"] = 0;
                    // time trackers
                    result.Parameters["LastMsEllapsed"] = MsEllapsed * .000000001f;
                    result.Parameters["l1xt"] = MsEllapsed * .000000001f;
                    result.Parameters["l1xt_scale"] = 1000000;
                    result.Parameters["l1yt"] = MsEllapsed * .000000001f;
                    result.Parameters["l1yt_scale"] = 1000000;
                    result.Parameters["l2xt"] = MsEllapsed * .000000001f;
                    result.Parameters["l2xt_scale"] = 1000000;
                    result.Parameters["l2yt"] = MsEllapsed * .000000001f;
                    result.Parameters["l2yt_scale"] = 1000000;
                    result.Parameters["l3xt"] = MsEllapsed * .000000001f;
                    result.Parameters["l3xt_scale"] = 1000000;
                    result.Parameters["l3yt"] = MsEllapsed * .000000001f;
                    result.Parameters["l3yt_scale"] = 1000000;
                    result.Parameters["l4xt"] = MsEllapsed * .000000001f;
                    result.Parameters["l4xt_scale"] = 1000000;
                    result.Parameters["l4yt"] = MsEllapsed * .000000001f;
                    result.Parameters["l4yt_scale"] = 1000000;
                    result.Parameters["l5xt"] = MsEllapsed * .000000001f;
                    result.Parameters["l5xt_scale"] = 1000000;
                    result.Parameters["l5yt"] = MsEllapsed * .000000001f;
                    result.Parameters["l5yt_scale"] = 1000000;
                    break;
                case EffectType.Snow2:
                    result.Type = EffectAgentType.Snow1;
                    result.Effect = Effects["snow2"];
                    result.TimeOffset = 0;
                    result.TimeScale = 2f;
                    break;
                // door effects
                case EffectType.Portal:
                    result.Type = EffectAgentType.Portal;
                    result.Effect = Effects["portalEffect"];
                    result.TimeScale = .002f;
                    result.TimeOffset = 60000 * (float)Random.NextDouble();
                    result.Parameters["Radius"] = 2f;
                    result.Parameters["R"] = .7f;
                    result.Parameters["G"] = .4f;
                    result.Parameters["B"] = .9f;
                    result.Parameters["Alpha1"] = .9f;
                    GetScreen().Animations["effectAnim" + Hash++] = new CustomAnimation(0, delegate
                    {
                        result.TimeOffset = MsEllapsed;
                    }) { FrameLength = 100 };
                    break;
                case EffectType.DoorGlow:
                    result.Type = EffectAgentType.ColorSmoke;
                    result.Effect = Effects["colorSmoke"];
                    result.Parameters["R"] = .7f;
                    result.Parameters["G"] = .2f;
                    result.Parameters["B"] = .65f;
                    result.Parameters["X"] = 0f;
                    break;
                case EffectType.DoorGlow2:
                    result.Type = EffectAgentType.Beam2;
                    result.Effect = Effects["beam3"];
                    result.Parameters["R"] = .7f;
                    result.Parameters["G"] = .2f;
                    result.Parameters["B"] = .65f;
                    result.Parameters["Alpha1"] = .07f;
                    result.TimeScale = .01f;
                    result.TimeOffset = 60000 * (float)Random.NextDouble();
                    break;
                // light
                case EffectType.TorchLight:
                    BlendState = BlendState.Additive;

                    result.Type = EffectAgentType.Light1;
                    result.Effect = Effects["light1"];
                    result.Parameters["R"] = 1.2f;
                    result.Parameters["G"] = 1f;
                    result.Parameters["B"] = .75f;
                    result.Parameters["Radius"] = 1f;

                    GetScreen().Animations["effectAnim" + Hash++] = new CustomAnimation(0, delegate
                    {
                        Alpha = (float)Random.NextDouble() * .1f + .45f;
                    }) { FrameLength = 100 };

                break;
                case EffectType.WindowLight:
                    BlendState = BlendState.Additive;

                    result.Type = EffectAgentType.Light1;
                    result.Effect = Effects["light1"];
                    result.Parameters["R"] = .55f;
                    result.Parameters["G"] = 1.2f;
                    result.Parameters["B"] = .7f;
                    result.Parameters["Radius"] = 1f;

                    GetScreen().Animations["effectAnim" + Hash++] = new CustomAnimation(0, delegate
                    {
                        Alpha = (float)Math.Sin(MsEllapsed * .0008f) * .05f + .55f;
                    }) { FrameLength = 100 };

                break;
                case EffectType.CandleLight:
                    BlendState = BlendState.Additive;

                    result.Type = EffectAgentType.Light1;
                    result.Effect = Effects["light1"];
                    result.Parameters["R"] = 1.2f;
                    result.Parameters["G"] = 1f;
                    result.Parameters["B"] = .75f;
                    result.Parameters["Radius"] = 1f;

                    GetScreen().Animations["effectAnim" + Hash++] = new CustomAnimation(0, delegate
                    {
                        Alpha = (float)Math.Sin(MsEllapsed * .001f) * .1f + .45f;
                    }) { FrameLength = 100 };

                break;
                case EffectType.EndCap:
                    result.Type = EffectAgentType.EndCap;
                    result.Effect = Effects["organicEndCap"];
                    result.Parameters["xOffset"] = 20;
                    result.TimeScale = .001f;
                    result.TimeOffset = Random.Next(10000);
                    result.Priority = 95;
                    break;
                // fow
                case EffectType.FoW:
                    result.Type = EffectAgentType.FoW;
                    result.Effect = Effects["fow"];
                break;
                // fog
                case EffectType.Fog1:
                    result.Type = EffectAgentType.Fog1;
                    result.Effect = Effects["fog1"];
                    result.TimeScale = .1f;
                    result.Parameters["CenterX"] = 320;
                    result.Parameters["CenterY"] = -400;
                    break;
                case EffectType.Fog2:
                    result.Type = EffectAgentType.Fog2;
                    result.Effect = Effects["fog2"];
                break;
                case EffectType.PoisonFog:
                    result.Type = EffectAgentType.FieldFog;
                    result.Effect = Effects["poisonFog"];
                    result.TimeScale = .1f * .3f;
                    result.Parameters["CenterX"] = 320;
                    result.Parameters["CenterY"] = 300;
                    result.Parameters["R"] = 1;
                    result.Parameters["G"] = 1.6f;
                    result.Parameters["B"] = 1; // "darkness"
                    result.Parameters["Radius"] = 1.47f;
                    result.Parameters["yShift"] = 0;
                    // sprite, renderscale if box
                    Scale = 3;
                    Alpha = .35f;
                    break;
                case EffectType.Miasma:
                    result.Type = EffectAgentType.FieldFog;
                    result.Effect = Effects["poisonFog"];
                    result.TimeScale = .1f * .3f;
                    result.Parameters["CenterX"] = 320;
                    result.Parameters["CenterY"] = 300;
                    result.Parameters["R"] = 1.7f;
                    result.Parameters["G"] = 1;
                    result.Parameters["B"] = 1.5f; // "darkness"
                    result.Parameters["Radius"] = 1.47f;
                    result.Parameters["yShift"] = 0;
                    // sprite, renderscale if box
                    Scale = 3;
                    Alpha = .35f;
                    break;
                case EffectType.Thinking:
                    result.Type = EffectAgentType.FieldFog;
                    result.Effect = Effects["poisonFog"];
                    result.TimeScale = .1f * .6f;
                    result.Parameters["CenterX"] = 320;
                    result.Parameters["CenterY"] = 300;
                    result.Parameters["R"] = 1f;
                    result.Parameters["G"] = .8f;
                    result.Parameters["B"] = .6f; // "darkness"
                    result.Parameters["Radius"] = 1.47f;
                    result.Parameters["yShift"] = 0;
                    // sprite, renderscale if box
                    Scale = 3;
                    Alpha = 1f;
                    break;
                case EffectType.LynchianNoise:
                    // MAKE SURE in the shader we are using float4(colormap(shade).rgb, shade); and not float4(colormap(shade).rgb, 1);
                    // use the lynchian noise shader and not fmb1.fx
                    result.Type = EffectAgentType.FBM1;
                    result.Effect = Effects["fbm1"];
                    result.TimeScale = .001f;
                    break;
                case EffectType.FBM1:
                    result.Type = EffectAgentType.FBM1;
                    result.Effect = Effects["fbm1"];
                    result.TimeScale = .0005f;
                    result.TimeOffset = Random.Next(10000);
                    // how much to blend original color and effect
                    result.Parameters["Alpha1"] = .25f;
                    break;
                case EffectType.MeetingBar:
                    result.Type = EffectAgentType.FBM2;
                    result.Effect = Effects["fbm2"];
                    result.TimeScale = .0003f;
                    // how much to blend original color and effect
                    result.Parameters["Alpha1"] = .75f;
                    break;
                // rune effects
                case EffectType.LunarRune:
                    result.Type = EffectAgentType.RuneEffect;
                    result.Effect = Effects["runeEffect"];
                    result.TimeScale = .001f + (.00025f * (float)Random.NextDouble() - .000125f);
                    result.TimeOffset = Random.Next(50000);
                    result.Parameters["R"] = .61f * 3;
                    result.Parameters["G"] = .6f * 3;
                    result.Parameters["B"] = .8f * 3;
                    BlendState = BlendState.Additive;
                    break;
                case EffectType.TerraRune:
                    result.Type = EffectAgentType.RuneEffect;
                    result.Effect = Effects["runeEffect"];
                    result.TimeScale = .001f + (.00025f * (float)Random.NextDouble() - .000125f);
                    result.TimeOffset = Random.Next(50000);
                    result.Parameters["R"] = .2f;
                    result.Parameters["G"] = .8f;
                    result.Parameters["B"] = .2f;
                    break;
                case EffectType.FleshRune:
                    result.Type = EffectAgentType.RuneEffect;
                    result.Effect = Effects["runeEffect"];
                    result.TimeScale = .001f + (.00025f * (float)Random.NextDouble() - .000125f);
                    result.TimeOffset = Random.Next(50000);
                    result.Parameters["R"] = .8f;
                    result.Parameters["G"] = .2f;
                    result.Parameters["B"] = .2f;
                    break;
                case EffectType.IllusionRune:
                    result.Type = EffectAgentType.RuneEffect;
                    result.Effect = Effects["runeEffect"];
                    result.TimeScale = .001f + (.00025f * (float)Random.NextDouble() - .000125f);
                    result.TimeOffset = Random.Next(50000);
                    result.Parameters["R"] = .4f;
                    result.Parameters["G"] = .2f;
                    result.Parameters["B"] = .45f;
                    break;
                case EffectType.Ritual:
                    result.Type = EffectAgentType.RuneEffect;
                    result.Effect = Effects["runeEffect"];
                    result.TimeScale = .001f + (.00025f * (float)Random.NextDouble() - .000125f);
                    result.TimeOffset = Random.Next(50000);
                    result.Parameters["R"] = .4f;
                    result.Parameters["G"] = .1f;
                    result.Parameters["B"] = .1f;
                    break;
                case EffectType.Device:
                    result.Type = EffectAgentType.RuneEffect;
                    result.Effect = Effects["runeEffect"];
                    result.TimeScale = .001f + (.00025f * (float)Random.NextDouble() - .000125f);
                    result.TimeOffset = Random.Next(50000);
                    result.Parameters["R"] = .6f;
                    result.Parameters["G"] = .4f;
                    result.Parameters["B"] = .4f;
                    break;
                // radial cooldown
                case EffectType.CooldownRadial:
                    result.Type = EffectAgentType.SkillRadial;
                    result.Effect = Effects["radialEffect"];
                    result.Parameters["Alpha1"] = .92f;
                    break;
                case EffectType.CooldownRadial2:
                    result.Type = EffectAgentType.SkillRadial;
                    result.Effect = Effects["radialEffect"];
                    result.Parameters["Alpha1"] = .92f;
                    break; 
                case EffectType.Casting:
                    result.Type = EffectAgentType.Casting;
                    result.Effect = Effects["castingEffect"];
                    break;
                case EffectType.Pencil:
                    result.Type = EffectAgentType.Pencil;
                    result.Effect = Effects["pencil"];
                    result.TimeScale = .000000000f;
                    break;
                // indicator
                case EffectType.Indicator:
                    result.Type = EffectAgentType.Indicator;
                    result.Effect = Effects["indicator"];
                    break;
                case EffectType.Deploy_Indicator:
                    result.Type = EffectAgentType.Deploy_Indicator;
                    result.Effect = Effects["deploy"];
                    result.TimeScale = 2f;
                    break; 
                case EffectType.TrinketInidicator:
                    result.Type = EffectAgentType.Deploy_Indicator;
                    result.Effect = Effects["trinketIndicator"];
                    result.TimeScale = 2f;
                    break;
                case EffectType.UnFitInidicator:
                    result.Type = EffectAgentType.Deploy_Indicator;
                    result.Effect = Effects["trinketIndicator2"];
                    result.TimeScale = 2f;
                    break;
                // chest loot beam
                case EffectType.StaticLootBeam:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LootBeam2;
                    result.Effect = Effects["lootBeam"];
                    //TimeOffset = (float)Math.PI * 3/2f,
                    result.TimeOffset = 100000 * (float)Random.NextDouble();
                    result.Parameters["R"] = 165 / 255f;
                    result.Parameters["G"] = 118 / 255f;
                    result.Parameters["B"] = 64 / 255f;
                    break;
                case EffectType.LootBeam:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LootBeam;
                    result.Effect = Effects["lootBeam"];
                    result.TimeScale = .0006f;
                    result.TimeOffset = 100000 * (float)Random.NextDouble();
                    result.Parameters["R"] = 165/255f;
                    result.Parameters["G"] = 118/255f;
                    result.Parameters["B"] = 64/255f;
                    break;
                case EffectType.ChestLootBeam:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Beam2;
                    result.Effect = Effects["beam2"];
                    result.TimeScale = .0016f;
                    result.TimeOffset = 60000 * (float)Random.NextDouble();
                    result.Parameters["R"] = .9f; // .7
                    result.Parameters["G"] = .7f; // .5
                    result.Parameters["B"] = .2f;
                    break;
                case EffectType.ItemLootBeam:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Beam2;
                    result.Effect = Effects["beam2_2"];
                    result.TimeScale = .0016f;
                    result.TimeOffset = 60000 * (float)Random.NextDouble();
                    result.Parameters["R"] = .7f;
                    result.Parameters["G"] = .5f;
                    result.Parameters["B"] = .2f;
                    break;
                case EffectType.BossTransitionBeam:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Beam2;
                    result.Effect = Effects["beam5"];
                    result.TimeScale = .0006f;
                    result.TimeOffset = 60000 * (float)Random.NextDouble();
                    result.Parameters["R"] = .6f;
                    result.Parameters["G"] = .2f;
                    result.Parameters["B"] = .5f;
                    break;
                case EffectType.HeroTransitionBeam:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Beam2;
                    result.Effect = Effects["beam5"];
                    result.TimeScale = .0006f;
                    result.TimeOffset = 60000 * (float)Random.NextDouble();
                    result.Parameters["R"] = .2f;
                    result.Parameters["G"] = .3f;
                    result.Parameters["B"] = .6f;
                    break;
                case EffectType.LegendaryBeam:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Beam2;
                    result.Effect = Effects["beam6"];
                    result.TimeScale = .00002f;
                    result.TimeOffset = 60000 * (float)Random.NextDouble();
                    result.Parameters["R"] = .7f;
                    result.Parameters["G"] = .4f;
                    result.Parameters["B"] = .1f;
                    break;
                case EffectType.LevelUp1Front:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LvlUpBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 0;
                    result.Parameters["Y"] = 0;
                    result.Parameters["R"] = .9f;
                    result.Parameters["G"] = .6f;
                    result.Parameters["B"] = .4f;
                    result.TimeScale = .001f;
                    result.TimeOffset = -MsEllapsed;
                    break;
                case EffectType.LevelUp1Back:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LvlUpBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 1;
                    result.Parameters["Y"] = 0;
                    result.Parameters["R"] = .9f;
                    result.Parameters["G"] = .6f;
                    result.Parameters["B"] = .4f;
                    result.TimeScale = .001f;
                    result.TimeOffset = -MsEllapsed;
                    break;
                case EffectType.LevelUp2Front:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LvlUpBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 0;
                    result.Parameters["Y"] = 1;
                    result.Parameters["R"] = .9f;
                    result.Parameters["G"] = .6f;
                    result.Parameters["B"] = .4f;
                    result.TimeScale = .001f;
                    result.TimeOffset = -MsEllapsed;
                    break;
                case EffectType.LevelUp2Back:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LvlUpBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 1;
                    result.Parameters["Y"] = 1;
                    result.Parameters["R"] = .9f;
                    result.Parameters["G"] = .6f;
                    result.Parameters["B"] = .4f;
                    result.TimeScale = .001f;
                    result.TimeOffset = -MsEllapsed;
                    break;
                case EffectType.LevelUp3Front:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LvlUpBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 0;
                    result.Parameters["Y"] = 0;
                    result.Parameters["R"] = .9f;
                    result.Parameters["G"] = .6f;
                    result.Parameters["B"] = .4f;
                    result.TimeScale = .001f;
                    result.TimeOffset = -MsEllapsed;
                    break;
                case EffectType.LevelUp3Back:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LvlUpBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 1;
                    result.Parameters["Y"] = 0;
                    result.Parameters["R"] = .9f;
                    result.Parameters["G"] = .6f;
                    result.Parameters["B"] = .4f;
                    result.TimeScale = .001f;
                    result.TimeOffset = -MsEllapsed;
                    break;
                case EffectType.LevelUp4Front:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LvlUpBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 0;
                    result.Parameters["Y"] = 1;
                    result.Parameters["R"] = .9f;
                    result.Parameters["G"] = .6f;
                    result.Parameters["B"] = .4f;
                    result.TimeScale = .001f;
                    result.TimeOffset = -MsEllapsed;
                    break;
                case EffectType.LevelUp4Back:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LvlUpBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 1;
                    result.Parameters["Y"] = 1;
                    result.Parameters["R"] = .9f;
                    result.Parameters["G"] = .6f;
                    result.Parameters["B"] = .4f;
                    result.TimeScale = .001f;
                    result.TimeOffset = -MsEllapsed;
                    break;
                case EffectType.Buff1Front:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LvlUpBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 0;
                    result.Parameters["Y"] = 0;
                    result.Parameters["R"] = .1f;
                    result.Parameters["G"] = .2f;
                    result.Parameters["B"] = .7f;
                    result.TimeScale = .001f;
                    result.TimeOffset = -MsEllapsed;
                    break;
                case EffectType.Buff1Back:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LvlUpBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 1;
                    result.Parameters["Y"] = 0;
                    result.Parameters["R"] = .1f;
                    result.Parameters["G"] = .2f;
                    result.Parameters["B"] = .7f;
                    result.TimeScale = .001f;
                    result.TimeOffset = -MsEllapsed;
                    break;
                case EffectType.Buff2Front:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LvlUpBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 0;
                    result.Parameters["Y"] = 1;
                    result.Parameters["R"] = .1f;
                    result.Parameters["G"] = .2f;
                    result.Parameters["B"] = .7f;
                    result.TimeScale = .001f;
                    result.TimeOffset = -MsEllapsed;
                    break;
                case EffectType.Buff2Back:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LvlUpBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 1;
                    result.Parameters["Y"] = 1;
                    result.Parameters["R"] = .1f;
                    result.Parameters["G"] = .2f;
                    result.Parameters["B"] = .7f;
                    result.TimeScale = .001f;
                    result.TimeOffset = -MsEllapsed;
                    break;
                case EffectType.Buff3Front:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.CombatLvlBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 0;
                    result.Parameters["Y"] = 0;
                    result.Parameters["R"] = .2f;
                    result.Parameters["G"] = .7f;
                    result.Parameters["B"] = .3f;
                    break;
                case EffectType.Buff3Back:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.CombatLvlBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 1;
                    result.Parameters["Y"] = 0;
                    result.Parameters["R"] = .2f;
                    result.Parameters["G"] = .7f;
                    result.Parameters["B"] = .3f;
                    break;
                case EffectType.Buff4Front:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.CombatLvlBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 0;
                    result.Parameters["Y"] = 1;
                    result.Parameters["R"] = .2f;
                    result.Parameters["G"] = .7f;
                    result.Parameters["B"] = .3f;
                    break;
                case EffectType.Buff4Back:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.CombatLvlBeam;
                    result.Effect = Effects["beam8"];
                    result.Parameters["X"] = 1;
                    result.Parameters["Y"] = 1;
                    result.Parameters["R"] = .2f;
                    result.Parameters["G"] = .7f;
                    result.Parameters["B"] = .3f;
                    break;
                // gradient
                case EffectType.Gradient1:
                    // int borderRadius = 0, Vector2 center = new Vector2(), float radius = 0, float alpha1 = 0, float alpha2 = 0)
                    result.Parameters["Alpha1"] = 1f;
                    result.Parameters["Alpha2"] = 0f;
                    result.Parameters["Radius"] = 1f;
                    result.Parameters["CenterX"] = .5f;
                    result.Parameters["CenterY"] = .5f;
                    result.Type = EffectAgentType.Gradient;
                    result.Effect = Effects["gradientEffect"];
                    break;
                case EffectType.Gradient2:
                    result.Parameters["Alpha1"] = 1f;
                    result.Parameters["Alpha2"] = 0f;
                    result.Parameters["Radius"] = 1f;
                    result.Parameters["CenterX"] = .5f;
                    result.Parameters["CenterY"] = .4f;
                    result.Type = EffectAgentType.Gradient;
                    result.Effect = Effects["gradientEffect2"];
                    break;
                case EffectType.Gradient3:
                    result.Parameters["Alpha1"] = 1f;
                    result.Parameters["Alpha2"] = 0f;
                    result.Parameters["Radius"] = .7f;
                    result.Parameters["CenterX"] = .5f;
                    result.Parameters["CenterY"] = .5f;
                    result.Type = EffectAgentType.Gradient;
                    result.Effect = Effects["gradientEffect"];
                    break;
                case EffectType.Gradient4:
                    result.Parameters["Alpha1"] = 1f;
                    result.Parameters["Alpha2"] = 0f;
                    result.Parameters["Radius"] = .7f;
                    result.Parameters["CenterX"] = .5f;
                    result.Parameters["CenterY"] = .5f;
                    result.Type = EffectAgentType.Gradient;
                    result.Effect = Effects["gradientEffect"];
                    break;
                case EffectType.Gradient5:
                    result.Parameters["Alpha1"] = 1f;
                    result.Parameters["Alpha2"] = .6f;
                    result.Parameters["Radius"] = 1f;
                    result.Parameters["CenterX"] = .5f;
                    result.Parameters["CenterY"] = 1.1f;
                    result.Type = EffectAgentType.Gradient2;
                    result.Effect = Effects["gradientEffect3"];
                    break;
                case EffectType.Linear_Gradient:
                    result.Type = EffectAgentType.Linear_Gradient;
                    result.Effect = Effects["linear_gradient"];
                    break;
                // misc
                case EffectType.RightBookPage:
                    result.Type = EffectAgentType.BookPage;
                    result.Effect = Effects["bookPage"];
                    break;
                case EffectType.LeftBookPage:
                    result.Type = EffectAgentType.BookPage;
                    result.Effect = Effects["bookPage2"];
                    break;
                case EffectType.TacticsPage:
                    result.Type = EffectAgentType.Skew;
                    result.Effect = Effects["tacticsPage"];
                    break;
                case EffectType.ZapDistort:
                    result.Type = EffectAgentType.ZapDistort;
                    result.Effect = Effects["zapDistort"];
                    result.Parameters["X"] = (float)Random.NextDouble() * 10;
                    result.Parameters["Y"] = Random.Next(2) - 1;
                    break;
                // projectile effects
                case EffectType.Stealth:
                    result.Type = EffectAgentType.Stealth;
                    result.Effect = Effects["stealth"];
                    break;
                case EffectType.VoidShell:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Shell;
                    result.Effect = Effects["shell"];
                    result.Parameters["R"] = .4f * .6f;
                    result.Parameters["G"] = .3f * .4f;
                    result.Parameters["B"] = .5f * .6f;
                    break;
                case EffectType.VoidBlessing:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Sphere;
                    result.Effect = Effects["shield"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = .4f * .6f;
                    result.Parameters["G"] = .3f * .4f;
                    result.Parameters["B"] = .5f * .6f;
                    break;
                case EffectType.VoidSphere:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Sphere;
                    result.Effect = Effects["sphere"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = .4f * .6f;
                    result.Parameters["G"] = .3f * .4f;
                    result.Parameters["B"] = .5f * .6f;
                    break;
                case EffectType.LightShell:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Shell;
                    result.Effect = Effects["shell"];
                    result.Parameters["R"] = .5f;
                    result.Parameters["G"] = .6f;
                    result.Parameters["B"] = .7f;
                    break;
                case EffectType.Penumbra:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Shield;
                    result.Effect = Effects["shield"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = .11f;
                    result.Parameters["G"] = .02f;
                    result.Parameters["B"] = .14f;
                    break;
                case EffectType.FireCore:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Shield;
                    result.Effect = Effects["shield"];
                    result.Parameters["R"] = .4f;
                    result.Parameters["G"] = .2f;
                    result.Parameters["B"] = .1f;
                    break;
                case EffectType.Shielded:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Shield;
                    result.Effect = Effects["shield"];
                    result.Parameters["R"] = .1f;
                    result.Parameters["G"] = .12f;
                    result.Parameters["B"] = .18f;
                    break;
                case EffectType.IceCore:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Sphere;
                    result.Effect = Effects["sphere"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = .4f * .6f;
                    result.Parameters["G"] = .5f * .6f;
                    result.Parameters["B"] = .8f * .6f;
                    break;
                case EffectType.ArcaneMissile:
                    BlendState = BlendState.Additive;
                    Alpha = .9f;
                    result.Type = EffectAgentType.Missile;
                    result.Effect = Effects["missile1"];
                    result.Parameters["R"] = .6f;
                    result.Parameters["G"] = .4f;
                    result.Parameters["B"] = .7f;
                    break;
                case EffectType.HealingMissile:
                    BlendState = BlendState.Additive;
                    Alpha = .9f;
                    result.Type = EffectAgentType.Missile;
                    result.Effect = Effects["missile1"];
                    result.TimeScale = .8f;
                    result.Parameters["R"] = .4f;
                    result.Parameters["G"] = .7f;
                    result.Parameters["B"] = .6f;
                    break;
                case EffectType.BallLighting:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LootBeam;
                    result.Effect = Effects["lightBall"];
                    result.TimeScale = .001f;
                    result.TimeOffset = 100000 * (float)Random.NextDouble();
                    result.Parameters["R"] = COLORS.Zap.R / 255f;
                    result.Parameters["G"] = COLORS.Zap.G / 255f;
                    result.Parameters["B"] = COLORS.Zap.B / 255f;
                    break;
                case EffectType.FrozenOrb:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LootBeam;
                    result.Effect = Effects["lightBall"];
                    result.TimeScale = .0001f;
                    result.TimeOffset = 100000 * (float)Random.NextDouble();
                    result.Parameters["R"] = 30 / 255f;
                    result.Parameters["G"] = 50 / 255f;
                    result.Parameters["B"] = 160 / 255f;
                    break;
                case EffectType.Petrified:
                    result.Type = EffectAgentType.TextureMask;
                    result.Effect = Effects["textureMask"];
                    result.Parameters["Alpha1"] = .9f;
                    result.Texture = Textures["combat_effect_petrified"].Texture;
                    break;
                case EffectType.Healing_Orb:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.LootBeam;
                    result.Effect = Effects["lightBall"];
                    result.TimeScale = .0001f;
                    result.TimeOffset = 100000 * (float)Random.NextDouble();
                    result.Parameters["R"] = 30 / 255f;
                    result.Parameters["G"] = 160 / 255f;
                    result.Parameters["B"] = 50 / 255f;
                    break;
                case EffectType.Lazer:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Lazer;
                    result.Effect = Effects["lazer"];
                    result.Parameters["R"] = .9f;
                    result.Parameters["G"] = .2f;
                    result.Parameters["B"] = .1f;
                    result.Parameters["Radius"] = 7;
                    break;
                case EffectType.StarBeam:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Beam;
                    result.Effect = Effects["beam"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = .6f;
                    result.Parameters["G"] = .7f;
                    result.Parameters["B"] = .8f;
                    break;
                case EffectType.IceBeam:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Beam;
                    result.Effect = Effects["beam"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = .4f;
                    result.Parameters["G"] = .5f;
                    result.Parameters["B"] = .8f;
                    break;
                case EffectType.ChaosBeam:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Beam;
                    result.Effect = Effects["beam"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = .4f;
                    result.Parameters["G"] = .2f;
                    result.Parameters["B"] = .38f;
                    break;
                case EffectType.IcePulse1:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Pulse;
                    result.Effect = Effects["pulse"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = .4f;
                    result.Parameters["G"] = .5f;
                    result.Parameters["B"] = .8f;
                    result.Parameters["Alpha1"] = .6f;
                    result.Parameters["X"] = 1;
                    break;
                case EffectType.IcePulse2:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Pulse;
                    result.Effect = Effects["pulse"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = .35f;
                    result.Parameters["G"] = .33f;
                    result.Parameters["B"] = .42f;
                    result.Parameters["Alpha1"] = .6f;
                    result.Parameters["X"] = 0;
                    break;
                case EffectType.LunarPulse1:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Pulse;
                    result.Effect = Effects["pulse"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = .35f;
                    result.Parameters["G"] = .33f;
                    result.Parameters["B"] = .42f;
                    result.Parameters["Alpha1"] = .6f;
                    result.Parameters["X"] = 1;
                    break;
                case EffectType.LunarPulse2:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Pulse;
                    result.Effect = Effects["pulse"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = .35f;
                    result.Parameters["G"] = .33f;
                    result.Parameters["B"] = .42f;
                    result.Parameters["Alpha1"] = .6f;
                    result.Parameters["X"] = 0;
                    break;
                case EffectType.FirePulse1:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Pulse;
                    result.Effect = Effects["pulse"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = .33f;
                    result.Parameters["G"] = .22f;
                    result.Parameters["B"] = .18f;
                    result.Parameters["Alpha1"] = .6f;
                    result.Parameters["X"] = 1;
                    break;
                case EffectType.FirePulse2:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Pulse;
                    result.Effect = Effects["pulse"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = .65f;
                    result.Parameters["G"] = .43f;
                    result.Parameters["B"] = .33f;
                    result.Parameters["Alpha1"] = .6f;
                    result.Parameters["X"] = 0;
                    break;
                case EffectType.Zap:
                    BlendState = BlendState.Additive;
                    result.Type = EffectAgentType.Zap;
                    result.Effect = Effects["zap"];
                    result.TimeScale = .001f;
                    result.Parameters["R"] = 1f;
                    result.Parameters["G"] = 1f;
                    result.Parameters["B"] = 1f;
                    break;
                case EffectType.Blue:
                    result.Type = EffectAgentType.Blueshift;
                    result.Effect = Effects["blueshift"];
                    result.Priority = 31;
                    break;
                default: return null;
            }
            result.EffectType = type;
            EffectAgents.Add(result);

            return result;
        }

        public virtual EffectAgent AddMask(EffectType mask, float x = 0, float y = 0, float w = 0, float h = 0, string scrollKey = "", Texture2D texture = null, bool textureDisposable = false, Element textureTarget = null)
        {
            EffectAgent result = new EffectAgent();
            result.Priority = 30;
            switch (mask)
            {
                case EffectType.IncludeMask:
                    result.Type = EffectAgentType.RectangleMask;
                    result.Effect = Effects["include_mask"];
                    result.Parameters["X"] = x;
                    result.Parameters["Y"] = y;
                    result.Parameters["W"] = w;
                    result.Parameters["H"] = h;
                    result.ScrollKey = scrollKey;
                    break;
                
                case EffectType.InverseRectangleMask:
                    result.Type = EffectAgentType.RectangleMask;
                    result.Effect = Effects["inverseMask"];
                    result.Parameters["X"] = x;
                    result.Parameters["Y"] = y;
                    result.Parameters["W"] = w;
                    result.Parameters["H"] = h;
                    result.ScrollKey = scrollKey;
                    break;
                
                case EffectType.RoundMask:

                    break;
                
                case EffectType.BWMask:

                    if (texture == null)
                        Oops();

                    result = new EffectAgent { Texture = texture };
                    result.Type = EffectAgentType.BWMask;
                    result.Effect = Effects["bwMask"];
                    break;
                
                case EffectType.ActiveBWMask:
                    result = new EffectAgent { TextureTarget = textureTarget };
                    result.Type = EffectAgentType.ActiveBWMask;
                    result.Effect = Effects["bwMask"];
                    break;
            }
            
            // default priority
            result.TextureDisposable = textureDisposable;
            result.EffectType = mask;
            EffectAgents.Add(result);

            return result;
        }

        public virtual EffectAgent AddPattern(EffectType pattern, Texture2D texture)
        {
            if (texture == null)
            {
                Oops();
                return null;
            }

            EffectAgent result = new EffectAgent();
            result.Priority = 1;
            switch (pattern)
            {
                case EffectType.Pattern1:
                    result.Texture = texture;
                    result.TimeScale = 3f;
                    result.Parameters["X"] = (float)Random.NextDouble() * 4 - 2;
                    result.Parameters["Y"] = (float)Random.NextDouble() * 4 - 2;
                    result.Type = EffectAgentType.Pattern;
                    result.Effect = Effects["pattern"];
                    result.Parameters["X"] = result.Parameters["X"] > 0 ? Math.Max(result.Parameters["X"], .4f) : Math.Min(result.Parameters["X"], -.4f);
                    result.Parameters["Y"] = result.Parameters["Y"] > 0 ? Math.Max(result.Parameters["Y"], .4f) : Math.Min(result.Parameters["Y"], -.4f);
                    result.Parameters["Radius"] = 10;
                    break;
                case EffectType.Pattern2:
                    result.Texture = texture;
                    result.TimeScale = 3f;
                    result.Parameters["X"] = (float)Random.NextDouble() * 4 - 2;
                    result.Parameters["Y"] = (float)Random.NextDouble() * 4 - 2;
                    result.Type = EffectAgentType.Pattern;
                    result.Effect = Effects["pattern"];
                    result.Parameters["X"] = result.Parameters["X"] > 0 ? Math.Max(result.Parameters["X"], .4f) : Math.Min(result.Parameters["X"], -.4f);
                    result.Parameters["Y"] = result.Parameters["Y"] > 0 ? Math.Max(result.Parameters["Y"], .4f) : Math.Min(result.Parameters["Y"], -.4f);
                    result.Parameters["Radius"] = 3;
                    break;
                case EffectType.Pattern3:
                    result.Texture = texture;
                    result.TimeScale = 2f;
                    result.Parameters["X"] = (float)Random.NextDouble() * 2;
                    result.Parameters["Y"] = (float)Random.NextDouble() * 2;
                    result.Type = EffectAgentType.Pattern;
                    result.Effect = Effects["pattern2"];
                    result.Parameters["X"] = result.Parameters["X"] > 0 ? Math.Max(result.Parameters["X"], .4f) : Math.Min(result.Parameters["X"], -.4f);
                    result.Parameters["Y"] = result.Parameters["Y"] > 0 ? Math.Max(result.Parameters["Y"], .4f) : Math.Min(result.Parameters["Y"], -.4f);
                    result.Parameters["Radius"] = 25;
                    break;
                case EffectType.Pattern4:
                    result.Texture = texture;
                    result.TimeScale = 0f;
                    result.TimeOffset = Random.Next(100000);
                    result.Parameters["X"] = (float)Random.NextDouble() * 2;
                    result.Parameters["Y"] = (float)Random.NextDouble() * 2;
                    result.Type = EffectAgentType.Pattern;
                    result.Effect = Effects["pattern2"];
                    result.Parameters["X"] = result.Parameters["X"] > 0 ? Math.Max(result.Parameters["X"], .4f) : Math.Min(result.Parameters["X"], -.4f);
                    result.Parameters["Y"] = result.Parameters["Y"] > 0 ? Math.Max(result.Parameters["Y"], .4f) : Math.Min(result.Parameters["Y"], -.4f);
                    result.Parameters["Radius"] = 35;
                    break;
                case EffectType.Pattern5:
                    result.Texture = texture;
                    result.TimeScale = 2f;
                    result.Parameters["X"] = 1.5f;
                    result.Parameters["Y"] = 2f;
                    result.Type = EffectAgentType.Pattern;
                    result.Effect = Effects["pattern2"];
                    result.Parameters["Radius"] = 30;
                    break;
                case EffectType.Pattern6:
                    result.Texture = texture;
                    result.TimeScale = 2f;
                    result.Parameters["X"] = 1.5f;
                    result.Parameters["Y"] = 2f;
                    result.Type = EffectAgentType.Pattern;
                    result.Effect = Effects["pattern3"];
                    result.Parameters["Radius"] = 30;
                    break;
                case EffectType.Pattern7:
                    result.Texture = texture;
                    result.TimeScale = 2f;
                    result.Parameters["X"] = 1.5f;
                    result.Parameters["Y"] = -4f;
                    result.Type = EffectAgentType.Pattern;
                    result.Effect = Effects["pattern3"];
                    result.Parameters["Radius"] = 30;
                    break;
            }
            // default priority
            result.EffectType = pattern;
            EffectAgents.Add(result);

            return result;
        }

        public virtual EffectAgent AddBorder(EffectType type, int radius)
        {
            if (this is CompoundElement || this is Button)
            {
                Oops();
                return null;
            }

            EffectAgent result = new EffectAgent();
            result.Priority = 99;

            switch (type)
            {
                case EffectType.Border:

                    result.Effect = Effects["border_only"];
                    result.Type = EffectAgentType.Border;
                    result.Parameters["BorderRadius"] = radius;

                    break;
            }

            result.EffectType = type;
            EffectAgents.Add(result);

            return result;
        }

        public virtual EffectAgent AddBorderRadius(EffectType type, int radius)
        {
            if (this is CompoundElement || this is Button)
            {
                Oops();
                return null;
            }

            EffectAgent result = new EffectAgent();
            result.Priority = 99;

            switch (type)
            {
                case EffectType.BorderRadius:

                    result.Effect = Effects["borderRadiusEffect"];
                    result.Type = EffectAgentType.BorderRadius;
                    result.Parameters["BorderRadius"] = radius;

                    break;
            }

            result.EffectType = type;
            EffectAgents.Add(result);

            return result;
        }

        public virtual EffectAgent AddBlur(EffectType blur, float amount = 0)
        {
            if (this is CompoundElement || this is Button)
            {
                Oops();
                return null;
            }

            EffectAgent result = new EffectAgent();
            result.Priority = 89;

            switch (blur)
            {
                case EffectType.Blur:

                    result.Type = EffectAgentType.Blur;
                    result.Effect = Effects["blur2"];
                    result.Parameters["Radius"] = amount;

                    break;

                case EffectType.Pixelate:

                    result.Type = EffectAgentType.Pixelate;
                    result.Effect = Effects["pixelate"];
                    result.Parameters["Radius"] = amount;

                    break;

                case EffectType.Noise:

                    result.Type = EffectAgentType.Noise;
                    result.Effect = Effects["noise"];
                    result.Parameters["Amount"] = amount;

                    break;
            }

            result.EffectType = blur;
            EffectAgents.Add(result);

            return null;
        }

        public virtual EffectAgent AddStroke(EffectType stroke, float radius, Color color, float a = 1)
        {
            float r = color.R / 255f;
            float g = color.G / 255f;
            float b = color.B / 255f;

            return AddStroke(stroke, radius, r, g, b, a);
        }

        public virtual EffectAgent AddStroke(EffectType stroke, float radius, float r = 0, float g = 0, float b = 0, float a = 1)
        {
            if (this is CompoundElement || this is Button)
            {
                Oops();
                return null;
            }

            EffectAgent result = new EffectAgent();
            result.Priority = 3;

            switch (stroke)
            {
                case EffectType.Stroke:

                    result.TimeScale = 0;
                    result.Type = EffectAgentType.Stroke;
                    result.Effect = Effects["stroke"];
                    result.Parameters["Radius"] = radius;
                    result.Parameters["R"] = r;
                    result.Parameters["G"] = g;
                    result.Parameters["B"] = b;
                    result.Parameters["A"] = a;
                    result.Effect = Effects["stroke"];

                    break;
                case EffectType.HeroStroke:

                    result.TimeScale = 0;
                    result.Type = EffectAgentType.Stroke;
                    result.Effect = Effects["stroke"];
                    result.Parameters["Radius"] = radius;
                    result.Parameters["R"] = .1f;
                    result.Parameters["G"] = .1f;
                    result.Parameters["B"] = .2f;
                    result.Parameters["A"] = a;
                    result.Effect = Effects["stroke"];
                    result.Priority = 3;

                    break;
                case EffectType.ItemStroke:

                    result.TimeScale = 0;
                    result.Type = EffectAgentType.Stroke;
                    result.Effect = Effects["stroke"];
                    result.Parameters["Radius"] = radius;
                    result.Parameters["R"] = .08f;
                    result.Parameters["G"] = .06f;
                    result.Parameters["B"] = .06f;
                    result.Parameters["A"] = a;
                    result.Effect = Effects["stroke"];
                    result.Priority = 3;

                    break;
                case EffectType.TextStroke:

                    result.TimeScale = 0;
                    result.Type = EffectAgentType.Stroke;
                    result.Effect = Effects["stroke"];
                    result.Parameters["Radius"] = radius;
                    result.Parameters["R"] = .1f;
                    result.Parameters["G"] = .1f;
                    result.Parameters["B"] = .1f;
                    result.Parameters["A"] = a;
                    result.Effect = Effects["stroke"];
                    result.Priority = 3;

                    break;
                case EffectType.BlackStroke:

                    result.TimeScale = 0;
                    result.Type = EffectAgentType.Stroke;
                    result.Effect = Effects["stroke"];
                    result.Parameters["Radius"] = radius;
                    result.Parameters["R"] = .06f;
                    result.Parameters["G"] = .06f;
                    result.Parameters["B"] = .06f;
                    result.Parameters["A"] = a;
                    result.Effect = Effects["stroke"];
                    result.Priority = 3;

                    break;
                case EffectType.SummonStroke:

                    result.TimeScale = 0;
                    result.Type = EffectAgentType.Stroke;
                    result.Effect = Effects["stroke"];
                    result.Parameters["Radius"] = radius;
                    result.Parameters["R"] = .1f;
                    result.Parameters["G"] = .1f;
                    result.Parameters["B"] = .2f;
                    result.Parameters["A"] = a;
                    result.Effect = Effects["stroke"];
                    result.Priority = 3;

                    break;
                case EffectType.EnemySummonStroke:

                    result.TimeScale = 0;
                    result.Type = EffectAgentType.Stroke;
                    result.Effect = Effects["stroke"];
                    result.Parameters["Radius"] = radius;
                    result.Parameters["R"] = .17f;
                    result.Parameters["G"] = .1f;
                    result.Parameters["B"] = .1f;
                    result.Parameters["A"] = a;
                    result.Effect = Effects["stroke"];
                    result.Priority = 3;

                    break;
                case EffectType.EnemyStroke:

                    result.TimeScale = 0;
                    result.Type = EffectAgentType.Stroke;
                    result.Effect = Effects["stroke"];
                    result.Parameters["Radius"] = radius;
                    result.Parameters["R"] = .13f;
                    result.Parameters["G"] = .1f;
                    result.Parameters["B"] = .1f;
                    result.Parameters["A"] = a;
                    result.Effect = Effects["stroke"];
                    result.Priority = 3;

                    break; 
                case EffectType.LegendaryItemStroke:

                    result.TimeScale = 0;
                    result.Type = EffectAgentType.Stroke;
                    result.Effect = Effects["stroke"];
                    result.Parameters["Radius"] = radius;
                    result.Parameters["R"] = .02f;
                    result.Parameters["G"] = .02f;
                    result.Parameters["B"] = .02f;
                    result.Parameters["A"] = a;
                    result.Effect = Effects["stroke"];
                    result.Priority = 3;

                    break;
                case EffectType.CursedStroke:

                    result.TimeScale = 0;
                    result.Type = EffectAgentType.Stroke;
                    result.Effect = Effects["stroke"];
                    result.Parameters["Radius"] = radius;
                    result.Parameters["R"] = .5f;
                    result.Parameters["G"] = .0f;
                    result.Parameters["B"] = .0f;
                    result.Parameters["A"] = a;
                    result.Effect = Effects["stroke"];
                    result.Priority = 3;

                    break;
                case EffectType.DeviceStroke:

                    result.TimeScale = 0;
                    result.Type = EffectAgentType.Stroke;
                    result.Effect = Effects["stroke"];
                    result.Parameters["Radius"] = radius;
                    result.Parameters["R"] = .15f;
                    result.Parameters["G"] = .1f;
                    result.Parameters["B"] = .0f;
                    result.Parameters["A"] = a;
                    result.Effect = Effects["stroke"];
                    result.Priority = 3;

                    break;
                case EffectType.MadnessStroke:

                    result.TimeScale = 0;
                    result.Type = EffectAgentType.Stroke;
                    result.Effect = Effects["stroke"];
                    result.Parameters["Radius"] = radius;
                    result.Parameters["R"] = .5f;
                    result.Parameters["G"] = .0f;
                    result.Parameters["B"] = .0f;
                    result.Parameters["A"] = a;
                    result.Effect = Effects["stroke"];
                    result.Priority = 3;

                    break;
            }

            result.EffectType = stroke;
            EffectAgents.Add(result);

            return result;
        }

        public virtual EffectAgent GetEffect(EffectType type)
        {
            foreach (EffectAgent ea in EffectAgents)
            {
                if (ea.EffectType == type)
                {
                    return ea;
                }
            }
            return null;
        }

        public virtual bool HasEffect(EffectType type)
        {
            return EffectAgents.Any(ea => ea.EffectType == type);
        }

        public void RemoveEffect(EffectType type)
        {
            EffectAgents.RemoveAll(ea => ea.EffectType == type);
        }

        public void RemoveEffect(EffectAgentType type)
        {
            EffectAgents.RemoveAll(ea => ea.Type == type);
        }

        public void RemoveAllEffects()
        {
            EffectAgents.RemoveAll(ea => true);
        }

        public void RemoveAllEffectsBut(EffectType type)
        {
            EffectAgents.RemoveAll(ea => ea.EffectType != type);
        }

        public virtual List<EffectAgent> GetAllEffects()
        {
            return EffectAgents;
        }

    }
}