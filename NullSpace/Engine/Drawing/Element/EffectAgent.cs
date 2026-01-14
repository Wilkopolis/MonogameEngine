using Microsoft.Xna.Framework.Graphics;

#pragma warning disable IDE0017 // Simplify object initialization

namespace NullSpace
{
    public partial class NullSpace
    {
        public enum EffectAgentType { 
            // blurs
            Blur,
            Pixelate,
            ColorShift,
            Color,
            Noise,
            BookPage,
            StrokeGlow,
            Stroke2,
            Stroke3,
            ZapDistort,
            Stealth,
            LootBeam2,
            Lazer,
            LvlUpBeam,
            Gradient2,
            CombatLvlBeam,
            TextureMask,
            FieldFog,
            FBM1, FBM2,
            Pattern,
            Linear_Gradient,
            Snow1,
            Pencil,
            RectangleMask,
            TvStatic,
            BorderRadius, Border, Gradient, Casting, SkillRadial, RoundRadial, Blueshift,
            IntRadial, Smoke, Smoke2, Ray, TimeRemaining, Mimic, FoW, Fog1, Fog2, PolygonMask, RectColorSmoke,
            BWMask, IterativeMask, Indicator, Missile, Frost, Illusory, ColorSmoke, TimeScale, RuneEffect, Shell,
            Pulse, Beam, RoundMask, Storm, Zap, Stroke, LootBeam, Beam2, Portal, Light1, Shield, Sphere, Skew,
            Deploy_Indicator, DeathFade, Wonder, EndCap, ActiveBWMask, ButtonEffect, Fisheye, ButtonEffect2
        }

        public class EffectAgent
        {
            public Dictionary<string, float> Parameters = new Dictionary<string, float>
            {
                { "RContrast", 1f },
                { "GContrast", 1f },
                { "BContrast", 1f },
                { "Saturation", 1f },
                { "CenterX", 0 },
                { "CenterY", 0 },
                { "Alpha1", 1f },
                { "Alpha2", 1f },
                { "X", 0 },
                { "Y", 0 },
                { "W", 0 },
                { "H", 0 },
                { "Radius", 0 },
                { "BorderRadius", 0 },
                { "R", 0 },
                { "G", 0 },
                { "B", 0 },
            };
            public Effect Effect;
            public EffectAgentType Type;
            // for tracking frost and stuff
            public EffectType EffectType;
            // Vertices for FoW
            public List<Vector2> Vertices = new List<Vector2>();
            public float Priority = 10;
            // for mask stuff
            public bool Relative;
            public bool TextureDisposable;
            // for offsetting multiple ones
            public float TimeScale = 1;
            public float TimeOffset = 0;
            // for a black/white mask
            public Texture2D Texture;
            public Element TextureTarget;
            // Render only (only is applied during a render)
            public bool RenderOnly = false;
            public bool DrawOnly = false;
            // for some time based ones
            public long StartTime;
            public long Elapsed = 0;
            public bool Paused = false;
            public long LastFrame;

            // in case we have a scroll key
            public string ScrollKey = "";

            public override string ToString()
            {
                return Effect.Name + " " + Type;    
            }
            
            public Dictionary<string, float> LastFrameParameters = new Dictionary<string, float>();
            public Texture2D LastFrameTexture;
            public float LastTimeOffset = 0;
            public bool IsStale()
            {
                // if our timescale > 0
                if (TimeScale > 0)
                    return true;

                if (LastFrameParameters.Count != Parameters.Count)
                    return true;

                // if any parameter is different from last run
                foreach (string key in Parameters.Keys) 
                {
                    if (LastFrameParameters[key] != Parameters[key])
                        return true;
                }

                if (LastFrameTexture != Texture)
                    return true;

                if (LastTimeOffset != TimeOffset)
                    return true;

                return false;
            }
            
            public EffectAgent Clone()
            {
                EffectAgent result = new EffectAgent();
                result.Effect = Effect;
                result.Type = Type;
                result.Parameters = new Dictionary<string, float>(Parameters);
                result.Priority = Priority;
                result.StartTime = StartTime;
                result.LastFrame = LastFrame;
                result.EffectType = EffectType;
                result.ScrollKey = ScrollKey;
                result.Relative = Relative;
                result.TextureDisposable = TextureDisposable;

                return result;
            }

            public void Unload()
            {
                if (Texture != null && TextureDisposable)
                {
                    Texture.Dispose();
                    Texture = null;
                }

                if (TextureTarget != null && TextureDisposable)
                {
                    TextureTarget.Unload();
                }
            }

            public void Render(bool direct)
            {
                if (TextureTarget != null)
                    TextureTarget.Render(direct);
            }

            public void TakeEASnapshot(Element element)
            {
                LastFrameTexture = Texture;
                LastTimeOffset = TimeOffset;
                LastFrameParameters.Clear();
                foreach (string key in Parameters.Keys) 
                    LastFrameParameters[key] = Parameters[key];

                if (Type == EffectAgentType.RectangleMask || Type == EffectAgentType.Wonder)
                {
                    LastFrameParameters["PosX"] = element.GlobalPos().X;
                    LastFrameParameters["PosY"] = element.GlobalPos().Y;
                }
            }

            public void Apply(Element element)
            {
                // for staleness
                TakeEASnapshot(element);

                long MsEllapsed = Root.MSElapsed;
                if (element.GetScreen() != null)
                    MsEllapsed = element.GetScreen().MSElapsed;
                
                float width = element.Width;
                float height = element.Height;
                switch (Type)
                {
                    case EffectAgentType.IntRadial:
                        float gold = (float)element.Target;
                        float percent = gold % 100 / 100f;
                        float adjustedPer = (1 - percent) * 2f * (float)Math.PI;
                        Effect.Parameters["p1"].SetValue(adjustedPer);
                        Effect.Parameters["alpha"].SetValue(Parameters["Alpha1"]);
                        break;
                    case EffectAgentType.SkillRadial:
                        IDurable target = element.Target as IDurable;
                        percent = target.GetPercentCooldown();
                        adjustedPer = (1 - percent) * 2f * (float)Math.PI;
                        Effect.Parameters["p1"].SetValue(adjustedPer);
                        Effect.Parameters["alpha"].SetValue(1f);
                        break;
                    case EffectAgentType.RoundRadial:
                        // float adjustedPer2 = percent2 * 2f * (float)Math.PI;
                        // Effect.Parameters["p1"].SetValue(adjustedPer2);
                        // Effect.Parameters["alpha"].SetValue(Parameters["Alpha1"]);
                        break;
                    // its a box where we set the height to the percent remining
                    case EffectAgentType.TimeRemaining:
                        target = element.Target as IDurable;
                        element.Height = (int)Math.Round(Parameters["H"] * target.GetPercentCooldown());
                        break;
                    case EffectAgentType.Casting:
                        // float adjusted = MsEllapsed / 2000f / GlobalFlags["CombatSpeed"];
                        // Effect.Parameters["p1"].SetValue(adjusted);
                        break;
                    case EffectAgentType.Smoke:
                        Effect.Parameters["time"].SetValue(MsEllapsed);

                        Vector2[] positions = new Vector2[12];
                        positions[0] = new Vector2(.3f, .4f);
                        positions[1] = new Vector2(.35f, .65f);
                        positions[2] = new Vector2(.4f, .45f);
                        positions[3] = new Vector2(.45f, .55f);
                        positions[4] = new Vector2(.5f, .45f);
                        positions[5] = new Vector2(.5f, .65f);
                        positions[6] = new Vector2(.55f, .4f);
                        positions[7] = new Vector2(.55f, .65f);
                        positions[8] = new Vector2(.6f, .4f);
                        positions[9] = new Vector2(.6f, .45f);
                        positions[10] = new Vector2(.65f, .4f);
                        positions[11] = new Vector2(.7f, .55f);
                        Effect.Parameters["p"].SetValue(positions);

                        float[] radius = new float[12];
                        radius[0] = .14f;
                        radius[1] = .2f;
                        radius[2] = .13f;
                        radius[3] = .09f;
                        radius[4] = .1f;
                        radius[5] = .16f;
                        radius[6] = .26f;
                        radius[7] = .14f;
                        radius[8] = .08f;
                        radius[9] = .12f;
                        radius[10] = .14f;
                        radius[11] = .1f;
                        Effect.Parameters["r"].SetValue(radius);

                        Effect.Parameters["alpha"].SetValue(Parameters["alpha"]);
                        Effect.Parameters["colorr"].SetValue(Parameters["colorr"]);
                        Effect.Parameters["colorg"].SetValue(Parameters["colorg"]);
                        Effect.Parameters["colorb"].SetValue(Parameters["colorb"]);
                        break;
                    case EffectAgentType.Smoke2:
                        Effect.Parameters["time"].SetValue(MsEllapsed + StartTime);

                        positions = new Vector2[12];
                        positions[0] = new Vector2(.3f, .4f);
                        positions[1] = new Vector2(.35f, .65f);
                        positions[2] = new Vector2(.4f, .45f);
                        positions[3] = new Vector2(.45f, .55f);
                        positions[4] = new Vector2(.5f, .45f);
                        positions[5] = new Vector2(.5f, .65f);
                        positions[6] = new Vector2(.55f, .4f);
                        positions[7] = new Vector2(.55f, .65f);
                        positions[8] = new Vector2(.6f, .4f);
                        positions[9] = new Vector2(.6f, .45f);
                        positions[10] = new Vector2(.65f, .4f);
                        positions[11] = new Vector2(.7f, .55f);
                        Effect.Parameters["p"].SetValue(positions);

                        radius = new float[12];
                        radius[0] = .2f;
                        radius[1] = .26f;
                        radius[2] = .19f;
                        radius[3] = .15f;
                        radius[4] = .16f;
                        radius[5] = .22f;
                        radius[6] = .32f;
                        radius[7] = .2f;
                        radius[8] = .14f;
                        radius[9] = .18f;
                        radius[10] = .2f;
                        radius[11] = .16f;
                        Effect.Parameters["r"].SetValue(radius);

                        Effect.Parameters["alpha"].SetValue(Parameters["alpha"]);
                        Effect.Parameters["colorr"].SetValue(Parameters["colorr"]);
                        Effect.Parameters["colorg"].SetValue(Parameters["colorg"]);
                        Effect.Parameters["colorb"].SetValue(Parameters["colorb"]);
                        break;

                    case EffectAgentType.Indicator:

                        float adjusted = MsEllapsed / 1000f * TimeScale;
                        Effect.Parameters["time"].SetValue(adjusted);
                        Effect.Parameters["offsetX"].SetValue(element.Position.X);
                        Effect.Parameters["offsetY"].SetValue(element.Position.Y);
                        Effect.Parameters["w"].SetValue(element.Width);
                        Effect.Parameters["h"].SetValue(element.Height);

                        break;

                    case EffectAgentType.Deploy_Indicator:

                        adjusted = MsEllapsed / 1000f * TimeScale;
                        Effect.Parameters["time"].SetValue(adjusted);
                        Effect.Parameters["offsetX"].SetValue(element.Position.X);
                        Effect.Parameters["offsetY"].SetValue(element.Position.Y);
                        Effect.Parameters["pixelWidth"].SetValue(element.Width);
                        Effect.Parameters["pixelHeight"].SetValue(element.Height);

                    break;

                    case EffectAgentType.ButtonEffect:

                        adjusted = (MsEllapsed + TimeOffset) * TimeScale;
                        Effect.Parameters["time"].SetValue(adjusted);
                        Effect.Parameters["Mask"].SetValue(element.Texture);
                        Effect.Parameters["pixelWidth"].SetValue(element.Width);
                        Effect.Parameters["pixelHeight"].SetValue(element.Height);

                        break;

                    case EffectAgentType.ButtonEffect2:

                        adjusted = (MsEllapsed + TimeOffset) * TimeScale;
                        Effect.Parameters["time"].SetValue(adjusted);
                        Effect.Parameters["Mask"].SetValue(element.Texture);
                        Effect.Parameters["pixelWidth"].SetValue(element.Width);
                        Effect.Parameters["pixelHeight"].SetValue(element.Height);

                        break;

                    case EffectAgentType.Fisheye:

                        // Effect.Parameters["pixelWidth"].SetValue(element.Width);
                        // Effect.Parameters["pixelHeight"].SetValue(element.Height);

                        break;

                    case EffectAgentType.BWMask:

                        Effect.Parameters["Mask"].SetValue(Texture);
                        Effect.Parameters["offsetX"].SetValue(Parameters["X"]);
                        Effect.Parameters["offsetY"].SetValue(Parameters["Y"]);
                        Effect.Parameters["alphaCorrect"].SetValue((int)Parameters["Alpha1"]);

                        break;

                    case EffectAgentType.ActiveBWMask:

                        Effect.Parameters["Mask"].SetValue(TextureTarget.GetTexture());
                        Effect.Parameters["offsetX"].SetValue(Parameters["X"]);
                        Effect.Parameters["offsetY"].SetValue(Parameters["Y"]);
                        Effect.Parameters["alphaCorrect"].SetValue((int)Parameters["Alpha1"]);

                        break;

                    case EffectAgentType.Pattern:

                        // pattern
                        Effect.Parameters["pattern"].SetValue(Texture);
                        // texture info
                        //this.Effect.Parameters["pos_x"].SetValue(element.Pos().X);
                        //this.Effect.Parameters["pos_y"].SetValue(element.Pos().Y);
                        //this.Effect.Parameters["screen_w"].SetValue(1920);
                        //this.Effect.Parameters["screen_h"].SetValue(1080);
                        Effect.Parameters["tex_w"].SetValue(element.Width);
                        Effect.Parameters["tex_h"].SetValue(element.Height);
                        // pattern params
                        Effect.Parameters["pat_w"].SetValue(Texture.Width);
                        Effect.Parameters["pat_h"].SetValue(Texture.Height);
                        Effect.Parameters["radius"].SetValue(Parameters["Radius"]);

                        adjusted = MsEllapsed / 1000f * TimeScale + TimeOffset;
                        Effect.Parameters["time"].SetValue(adjusted);
                        Effect.Parameters["time_x"].SetValue(Parameters["X"]);
                        Effect.Parameters["time_y"].SetValue(Parameters["Y"]);
                        //this.Effect.Parameters["w"].SetValue(this.W);
                        //this.Effect.Parameters["h"].SetValue(this.H);

                        break; 

                    case EffectAgentType.Snow1:

                        Effect.Parameters["tex_w"].SetValue(element.Width);
                        Effect.Parameters["tex_h"].SetValue(element.Height);

                        float timeStep = MsEllapsed - Parameters["LastMsEllapsed"];
                        timeStep *= TimeScale;
                        Parameters["LastMsEllapsed"] = MsEllapsed;

                        float l1xTime = Parameters["l1xt"];
                        l1xTime += timeStep * Parameters["l1xt_scale"];
                        Parameters["l1xt"] = l1xTime;
                        float l1yTime = Parameters["l1yt"];
                        l1yTime += timeStep * Parameters["l1yt_scale"];
                        Parameters["l1yt"] = l1yTime;

                        float l2xTime = Parameters["l2xt"];
                        l2xTime += timeStep * Parameters["l2xt_scale"];
                        Parameters["l2xt"] = l2xTime;
                        float l2yTime = Parameters["l2yt"];
                        l2yTime += timeStep * Parameters["l2yt_scale"];
                        Parameters["l2yt"] = l2yTime;

                        float l3xTime = Parameters["l3xt"];
                        l3xTime += timeStep * Parameters["l3xt_scale"];
                        Parameters["l3xt"] = l3xTime;
                        float l3yTime = Parameters["l3yt"];
                        l3yTime += timeStep * Parameters["l3yt_scale"];
                        Parameters["l3yt"] = l3yTime;

                        float l4xTime = Parameters["l4xt"];
                        l4xTime += timeStep * Parameters["l4xt_scale"];
                        Parameters["l4xt"] = l4xTime;
                        float l4yTime = Parameters["l4yt"];
                        l4yTime += timeStep * Parameters["l4yt_scale"];
                        Parameters["l4yt"] = l4yTime;

                        float l5xTime = Parameters["l5xt"];
                        l5xTime += timeStep * Parameters["l5xt_scale"];
                        Parameters["l5xt"] = l5xTime;
                        float l5yTime = Parameters["l5yt"];
                        l5yTime += timeStep * Parameters["l5yt_scale"];
                        Parameters["l5yt"] = l5yTime;

                        Effect.Parameters["l1a"].SetValue(Parameters["l1a"]);
                        Effect.Parameters["l2a"].SetValue(Parameters["l2a"]);
                        Effect.Parameters["l3a"].SetValue(Parameters["l3a"]);
                        Effect.Parameters["l4a"].SetValue(Parameters["l4a"]);
                        Effect.Parameters["l5a"].SetValue(Parameters["l5a"]);
                        Effect.Parameters["l1x"].SetValue(Parameters["l1x"] * l1xTime);
                        Effect.Parameters["l1y"].SetValue(Parameters["l1y"] * l1yTime);
                        Effect.Parameters["l2x"].SetValue(Parameters["l2x"] * l2xTime);
                        Effect.Parameters["l2y"].SetValue(Parameters["l2y"] * l2yTime);
                        Effect.Parameters["l3x"].SetValue(Parameters["l3x"] * l3xTime);
                        Effect.Parameters["l3y"].SetValue(Parameters["l3y"] * l3yTime);
                        Effect.Parameters["l4x"].SetValue(Parameters["l4x"] * l4xTime);
                        Effect.Parameters["l4y"].SetValue(Parameters["l4y"] * l4yTime);
                        Effect.Parameters["l5x"].SetValue(Parameters["l5x"] * l5xTime);
                        Effect.Parameters["l5y"].SetValue(Parameters["l5y"] * l5yTime);

                        break;

                    case EffectAgentType.TextureMask:

                        Effect.Parameters["Mask"].SetValue(Texture);
                        Effect.Parameters["offsetX"].SetValue(Parameters["X"]);
                        Effect.Parameters["offsetY"].SetValue(Parameters["Y"]);
                        Effect.Parameters["alphaBalance"].SetValue(Parameters["Alpha1"]);

                        break;

                    case EffectAgentType.BookPage:

                        Effect.Parameters["alpha"].SetValue(1f); // element.Alpha

                        break;

                    case EffectAgentType.ZapDistort:

                        Effect.Parameters["offset"].SetValue(Parameters["X"]);

                        Effect.Parameters["p1"].SetValue(2f * Parameters["Y"]);
                        Effect.Parameters["p2"].SetValue(3f);
                        Effect.Parameters["p3"].SetValue(4f);
                        Effect.Parameters["p4"].SetValue(19f);
                        Effect.Parameters["p5"].SetValue(17f);

                        Effect.Parameters["q1"].SetValue(.5f);
                        Effect.Parameters["q2"].SetValue(.2f);
                        Effect.Parameters["q3"].SetValue(.27f);
                        Effect.Parameters["q4"].SetValue(.02f);
                        Effect.Parameters["q5"].SetValue(.01f);

                        break;

                    case EffectAgentType.PolygonMask:

                        break;

                    case EffectAgentType.IterativeMask:

                        if (Vertices.Count > 0)
                        {
                            // this.Effect.Parameters["LastFrame"].SetValue(this.Texture);
                            Effect.Parameters["vertices"].SetValue(Vertices.ToArray());
                            Effect.Parameters["vertCount"].SetValue(Vertices.Count);
                        }

                        break;

                    case EffectAgentType.ColorSmoke:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        Effect.Parameters["R"].SetValue(Parameters["R"]);
                        Effect.Parameters["G"].SetValue(Parameters["G"]);
                        Effect.Parameters["B"].SetValue(Parameters["B"]);
                        //this.Effect.Parameters["A"].SetValue(this.Alpha1);
                        Effect.Parameters["power"].SetValue(Parameters["X"]);

                        break;

                    case EffectAgentType.StrokeGlow:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        Effect.Parameters["R"].SetValue(Parameters["R"]);
                        Effect.Parameters["G"].SetValue(Parameters["G"]);
                        Effect.Parameters["B"].SetValue(Parameters["B"]);
                        Effect.Parameters["A"].SetValue(Parameters["Alpha1"]);

                        break; 

                    case EffectAgentType.Pencil:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        Effect.Parameters["intensity"].SetValue(Parameters["Alpha1"]);

                        break;

                    case EffectAgentType.TvStatic:

                        Effect.Parameters["time"].SetValue((MsEllapsed * TimeScale + TimeOffset));

                        break;

                    case EffectAgentType.Stroke2:

                        Effect.Parameters["w"].SetValue((int)Parameters["X"]);
                        Effect.Parameters["h"].SetValue((int)Parameters["Y"]);

                        break;

                    case EffectAgentType.RectColorSmoke:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        Effect.Parameters["R"].SetValue(Parameters["R"]);
                        Effect.Parameters["G"].SetValue(Parameters["G"]);
                        Effect.Parameters["B"].SetValue(Parameters["B"]);
                        Effect.Parameters["A"].SetValue(Parameters["Alpha1"]);
                        Effect.Parameters["w"].SetValue(element.Width);
                        Effect.Parameters["h"].SetValue(element.Height);
                        Effect.Parameters["radius"].SetValue(Parameters["Radius"]);
                        Effect.Parameters["power"].SetValue(Parameters["X"]);

                        break;

                    case EffectAgentType.Light1:

                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);
                        Effect.Parameters["radius"].SetValue(Parameters["Radius"]);
                        Effect.Parameters["a"].SetValue(Parameters["Alpha1"]);

                        break;

                    case EffectAgentType.FoW:

                        Effect.Parameters["time"].SetValue(MsEllapsed);

                        break;

                    case EffectAgentType.Skew:

                        Effect.Parameters["x1"].SetValue(Parameters["x1"]);
                        Effect.Parameters["x2"].SetValue(Parameters["x2"]);
                        Effect.Parameters["x3"].SetValue(Parameters["x3"]);
                        Effect.Parameters["x4"].SetValue(Parameters["x4"]);

                        break;

                    case EffectAgentType.Stealth:

                        Effect.Parameters["time"].SetValue(MsEllapsed);

                        // apply our offsets to X and Y
                        float localX = Parameters["X"];
                        float localY = Parameters["Y"];
                        
                        if (ScrollKey != "")
                        {
                            localX += ScrollOffsets[ScrollKey].X;
                            localY += ScrollOffsets[ScrollKey].Y;
                        }

                        float posx = element.GlobalPos().X;
                        float posy = element.GlobalPos().Y;

                        //crop anything outside of the rectangle
                        //this.Effect.Parameters["alpha"].SetValue(this.Alpha1);
                        Effect.Parameters["pos_x"].SetValue(posx);
                        Effect.Parameters["pos_y"].SetValue(posy);
                        Effect.Parameters["screen_w"].SetValue(1);
                        Effect.Parameters["screen_h"].SetValue(1);
                        Effect.Parameters["tex_w"].SetValue(element.Width);
                        Effect.Parameters["tex_h"].SetValue(element.Height);
                        Effect.Parameters["x"].SetValue(localX);
                        Effect.Parameters["y"].SetValue(localY);
                        Effect.Parameters["w"].SetValue(Parameters["W"]);
                        Effect.Parameters["h"].SetValue(Parameters["H"]);
                        Effect.Parameters["flipped"].SetValue(element.FlipHorizontal ? 1 : 0);

                        break;

                    case EffectAgentType.Shell:

                        Effect.Parameters["w"].SetValue((float)element.Width);
                        Effect.Parameters["h"].SetValue((float)element.Height);
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);

                        break;

                    case EffectAgentType.Shield:

                        Effect.Parameters["w"].SetValue((float)element.Width);
                        Effect.Parameters["h"].SetValue((float)element.Height);
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);

                        break;

                    case EffectAgentType.Sphere:

                        //this.Effect.Parameters["time"].SetValue((MsEllapsed + this.TimeOffset) * this.TimeScale);
                        Effect.Parameters["w"].SetValue((float)element.Width);
                        Effect.Parameters["h"].SetValue((float)element.Height);
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);

                        break;

                    case EffectAgentType.Storm:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        Effect.Parameters["w"].SetValue((float)element.Width);
                        Effect.Parameters["h"].SetValue((float)element.Height);

                        break;

                    case EffectAgentType.Beam:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        Effect.Parameters["w"].SetValue((float)element.Width);
                        Effect.Parameters["h"].SetValue((float)element.Height);
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);

                        break;

                    case EffectAgentType.Beam2:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        Effect.Parameters["w"].SetValue((float)element.Width);
                        Effect.Parameters["h"].SetValue((float)element.Height);
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);

                        break;

                    case EffectAgentType.Portal:

                        Effect.Parameters["time"].SetValue(TimeOffset * TimeScale);
                        Effect.Parameters["w"].SetValue((float)element.Width);
                        Effect.Parameters["h"].SetValue((float)element.Height);
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);
                        Effect.Parameters["a"].SetValue(Parameters["Alpha1"]);
                        Effect.Parameters["tileSize"].SetValue(Parameters["Radius"]);

                        break;

                    case EffectAgentType.Pixelate:

                        Effect.Parameters["w"].SetValue((float)element.Width);
                        Effect.Parameters["h"].SetValue((float)element.Height);
                        Effect.Parameters["tileSize"].SetValue(Parameters["Radius"]);

                        break;

                    case EffectAgentType.DeathFade:

                        Effect.Parameters["w"].SetValue((float)element.Width);
                        Effect.Parameters["h"].SetValue((float)element.Height);
                        Effect.Parameters["tileSize"].SetValue(Parameters["Radius"]);
                        Effect.Parameters["t"].SetValue(Parameters["t"]);

                        break;

                    case EffectAgentType.Blur:

                        Effect.Parameters["Size"].SetValue(Parameters["Radius"]);
                        Effect.Parameters["w"].SetValue(element.Width);
                        Effect.Parameters["h"].SetValue(element.Height);

                        break;

                    case EffectAgentType.Noise:

                        Effect.Parameters["noiseAmount"].SetValue(Parameters["Amount"]);

                        break;

                    case EffectAgentType.Pulse:

                        Effect.Parameters["w"].SetValue((float)element.Width);
                        Effect.Parameters["h"].SetValue((float)element.Height);
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);
                        Effect.Parameters["a"].SetValue(Parameters["Alpha1"]);
                        Effect.Parameters["radius"].SetValue(Parameters["Radius"]);
                        Effect.Parameters["top"].SetValue(Parameters["X"]);

                        break;

                    case EffectAgentType.TimeScale:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);

                        break; 

                    case EffectAgentType.FBM1:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        Effect.Parameters["alpha"].SetValue(Parameters["Alpha1"]);

                        break;

                    case EffectAgentType.FBM2:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        Effect.Parameters["alpha"].SetValue(Parameters["Alpha1"]);
                        Effect.Parameters["xPos"].SetValue(element.GlobalPos().X);
                        Effect.Parameters["yPos"].SetValue(element.GlobalPos().Y);
                        Effect.Parameters["width"].SetValue(element.Width);
                        Effect.Parameters["height"].SetValue(element.Height);
                        Effect.Parameters["screenW"].SetValue(1920);
                        Effect.Parameters["screenH"].SetValue(1080);

                        break;

                    case EffectAgentType.RuneEffect:

                        // Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale / GlobalFlags["CombatSpeed"]);
                        // Effect.Parameters["r"].SetValue(Parameters["R"]);
                        // Effect.Parameters["g"].SetValue(Parameters["G"]);
                        // Effect.Parameters["b"].SetValue(Parameters["B"]);
                        
                        break;

                    case EffectAgentType.Missile:

                        float time = Elapsed;

                        time *= (float)Math.Pow(EasingFunc(time / 400, Easing.Sin), 4);
                        Effect.Parameters["time"].SetValue(time);
                        Effect.Parameters["profile"].SetValue(Parameters["Alpha1"]);
                        Effect.Parameters["width"].SetValue(Parameters["W"]);
                        Effect.Parameters["height"].SetValue(Parameters["H"]);
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);

                        break;

                    case EffectAgentType.Fog1:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        //this.Effect.Parameters["alpha"].SetValue(this.Alpha1);
                        Effect.Parameters["center"].SetValue(new Vector2(Parameters["CenterX"], Parameters["CenterY"]));

                        break;

                    case EffectAgentType.FieldFog:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        Effect.Parameters["center"].SetValue(new Vector2(Parameters["CenterX"], Parameters["CenterY"]));
                        Effect.Parameters["darkness"].SetValue(Parameters["Radius"]);
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);
                        Effect.Parameters["yShift"].SetValue(Parameters["yShift"]);

                        break;

                    case EffectAgentType.Fog2:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);

                        break;

                    case EffectAgentType.EndCap:

                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        Effect.Parameters["xOffset"].SetValue(Parameters["xOffset"]);

                        break;

                    case EffectAgentType.Ray:
                        Effect.Parameters["p1"].SetValue(Parameters["p1"]);
                        Effect.Parameters["p2"].SetValue(Parameters["p2"]);
                        Effect.Parameters["q1"].SetValue(Parameters["q1"]);
                        Effect.Parameters["q2"].SetValue(Parameters["q2"]);
                        break;
                    case EffectAgentType.Zap:
                        Effect.Parameters["ColorR"].SetValue(Parameters["R"]);
                        Effect.Parameters["ColorG"].SetValue(Parameters["G"]);
                        Effect.Parameters["ColorB"].SetValue(Parameters["B"]);
                        //this.Effect.Parameters["a"].SetValue(element.Alpha);
                        Effect.Parameters["width"].SetValue(element.Width);
                        Effect.Parameters["height"].SetValue(element.Height);
                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        break;
                    case EffectAgentType.Lazer:
                        Effect.Parameters["ColorR"].SetValue(Parameters["R"]);
                        Effect.Parameters["ColorG"].SetValue(Parameters["G"]);
                        Effect.Parameters["ColorB"].SetValue(Parameters["B"]);
                        Effect.Parameters["w"].SetValue(element.Width);
                        Effect.Parameters["h"].SetValue(element.Height);
                        Effect.Parameters["radius"].SetValue(Parameters["Radius"]);
                        break;
                    case EffectAgentType.Stroke:
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);
                        Effect.Parameters["a"].SetValue(Parameters["A"]);
                        Effect.Parameters["outlineSize"].SetValue(Parameters["Radius"]);
                        Effect.Parameters["w"].SetValue(element.Width);
                        Effect.Parameters["h"].SetValue(element.Height);
                        break;
                    case EffectAgentType.Stroke3:
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);
                        Effect.Parameters["a"].SetValue(Parameters["Alpha1"]);
                        Effect.Parameters["outlineSize"].SetValue(Parameters["Radius"]);
                        break;
                    case EffectAgentType.LootBeam:
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);
                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        break;
                    case EffectAgentType.LootBeam2:
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);
                        Effect.Parameters["time"].SetValue(72f);
                        break;
                    case EffectAgentType.LvlUpBeam:
                        Effect.Parameters["time"].SetValue((MsEllapsed + TimeOffset) * TimeScale);
                        Effect.Parameters["x"].SetValue(Parameters["X"]);
                        Effect.Parameters["y"].SetValue(Parameters["Y"]);
                        Effect.Parameters["w"].SetValue(element.Width);
                        Effect.Parameters["h"].SetValue(element.Height);
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);
                        break;
                    case EffectAgentType.CombatLvlBeam:
                        Effect.Parameters["time"].SetValue(TimeOffset);
                        Effect.Parameters["x"].SetValue(Parameters["X"]);
                        Effect.Parameters["y"].SetValue(Parameters["Y"]);
                        Effect.Parameters["w"].SetValue(element.Width);
                        Effect.Parameters["h"].SetValue(element.Height);
                        Effect.Parameters["r"].SetValue(Parameters["R"]);
                        Effect.Parameters["g"].SetValue(Parameters["G"]);
                        Effect.Parameters["b"].SetValue(Parameters["B"]);
                        break;
                    case EffectAgentType.ColorShift:
                        Effect.Parameters["RScale"].SetValue(Parameters["R"]);
                        Effect.Parameters["GScale"].SetValue(Parameters["G"]);
                        Effect.Parameters["BScale"].SetValue(Parameters["B"]);
                        Effect.Parameters["RContrast"].SetValue(Parameters["RContrast"]);
                        Effect.Parameters["GContrast"].SetValue(Parameters["GContrast"]);
                        Effect.Parameters["BContrast"].SetValue(Parameters["BContrast"]);
                        Effect.Parameters["Saturation"].SetValue(Parameters["Saturation"]);

                        break;

                    case EffectAgentType.Color:

                        Effect.Parameters["R"].SetValue(Parameters["R"]);
                        Effect.Parameters["G"].SetValue(Parameters["G"]);
                        Effect.Parameters["B"].SetValue(Parameters["B"]);
                        //this.Effect.Parameters["forceAlpha"].SetValue(this.Parameters["forceAlpha"]);

                        break;
                    case EffectAgentType.BorderRadius:
                        int borderRadius = (int)Parameters["BorderRadius"];
                        if (element is Sprite)
                        {
                            width = element.Texture.Width;
                            height = element.Texture.Height;
                            borderRadius = (int)Math.Round(Parameters["BorderRadius"] / element.Scale);
                        }
                        Effect.Parameters["a"].SetValue(element.Alpha);
                        Effect.Parameters["isBorder"].SetValue(false);
                        Effect.Parameters["w"].SetValue(width);
                        Effect.Parameters["h"].SetValue(height);
                        Effect.Parameters["borderRadius"].SetValue(borderRadius);
                        Effect.Parameters["borderSize"].SetValue(0);
                        break;
                    case EffectAgentType.Border:
                        if (element is Sprite)
                        {
                            width = element.Texture.Width;
                            height = element.Texture.Height;
                            borderRadius = (int)Math.Round(Parameters["BorderRadius"] / element.Scale);
                        }
                        Effect.Parameters["a"].SetValue(element.Alpha);
                        Effect.Parameters["w"].SetValue(width);
                        Effect.Parameters["h"].SetValue(height);
                        Effect.Parameters["borderSize"].SetValue((int)Parameters["BorderRadius"]);
                        break;
                    case EffectAgentType.Gradient:
                        //position in the text where the gradient is centered
                        Effect.Parameters["x1"].SetValue(Parameters["CenterX"]);
                        Effect.Parameters["y1"].SetValue(Parameters["CenterY"]);
                        // how far before the gradient should hit 0
                        Effect.Parameters["radius"].SetValue(Parameters["Radius"]);
                        // alpha 2
                        Effect.Parameters["a1"].SetValue(Parameters["Alpha1"]);
                        Effect.Parameters["a2"].SetValue(Parameters["Alpha2"]);
                        break;
                    case EffectAgentType.Gradient2:
                        //position in the text where the gradient is centered
                        Effect.Parameters["x1"].SetValue(Parameters["CenterX"]);
                        Effect.Parameters["x2"].SetValue(Parameters["CenterY"]);
                        // alpha 2
                        Effect.Parameters["a1"].SetValue(Parameters["Alpha1"]);
                        Effect.Parameters["a2"].SetValue(Parameters["Alpha2"]);
                        break; 
                    case EffectAgentType.Linear_Gradient:
                        Effect.Parameters["x1"].SetValue(Parameters["x1"]);
                        Effect.Parameters["y1"].SetValue(Parameters["y1"]);
                        Effect.Parameters["x2"].SetValue(Parameters["x2"]);
                        Effect.Parameters["y2"].SetValue(Parameters["y2"]);
                        Effect.Parameters["r1"].SetValue(Parameters["r1"]);
                        Effect.Parameters["g1"].SetValue(Parameters["g1"]);
                        Effect.Parameters["b1"].SetValue(Parameters["b1"]);
                        Effect.Parameters["r2"].SetValue(Parameters["r2"]);
                        Effect.Parameters["g2"].SetValue(Parameters["g2"]);
                        Effect.Parameters["b2"].SetValue(Parameters["b2"]);
                        break;
                    case EffectAgentType.Wonder:
                        Effect.Parameters["xPos"].SetValue(element.GlobalPos().X);
                        Effect.Parameters["YPos"].SetValue(element.GlobalPos().Y);
                        Effect.Parameters["pixelWidth"].SetValue(width);
                        Effect.Parameters["pixelHeight"].SetValue(height);
                        Effect.Parameters["scale"].SetValue(Parameters["scale"]);
                        Effect.Parameters["alpha"].SetValue(Parameters["Alpha1"]);
                        Effect.Parameters["t"].SetValue((MsEllapsed + TimeOffset) * TimeScale); 
                        break;
                    case EffectAgentType.RectangleMask:

                        // apply our offsets to X and Y
                        float maskX = Parameters["X"];
                        float maskY = Parameters["Y"];

                        if (ScrollKey != "")
                        {
                            maskX += ScrollOffsets[ScrollKey].X;
                            maskY += ScrollOffsets[ScrollKey].Y;
                        }

                        float elementX = element.GlobalPos().X;
                        float elementY = element.GlobalPos().Y;
                        if (Relative)
                        {
                            maskX += elementX;
                            maskY += elementY;
                        }

                        //crop anything outside of the rectangle
                        Effect.Parameters["pos_x"].SetValue(elementX);
                        Effect.Parameters["pos_y"].SetValue(elementY);
                        Effect.Parameters["tex_w"].SetValue((int)(element.GetBaseTexture().Width * element.Scale));
                        Effect.Parameters["tex_h"].SetValue((int)(element.GetBaseTexture().Height * element.Scale));
                        Effect.Parameters["x"].SetValue(maskX);
                        Effect.Parameters["y"].SetValue(maskY);
                        Effect.Parameters["w"].SetValue(Parameters["W"]);
                        Effect.Parameters["h"].SetValue(Parameters["H"]);
                        Effect.Parameters["flipped"].SetValue(element.FlipHorizontal ? 1 : 0);

                        break;
                    case EffectAgentType.RoundMask:

                        // apply our offsets to X and Y
                        localX = Parameters["X"];
                        localY = Parameters["Y"];
                        
                        if (ScrollKey != "")
                        {
                            localX += ScrollOffsets[ScrollKey].X;
                            localY += ScrollOffsets[ScrollKey].Y;
                        }

                        posx = element.GlobalPos().X;
                        posy = element.GlobalPos().Y;

                        //crop anything outside of the circle
                        Effect.Parameters["pos_x"].SetValue(posx);
                        Effect.Parameters["pos_y"].SetValue(posy);
                        Effect.Parameters["tex_w"].SetValue(element.Texture.Width);
                        Effect.Parameters["tex_h"].SetValue(element.Texture.Height);
                        Effect.Parameters["x"].SetValue(localX);
                        Effect.Parameters["y"].SetValue(localY);
                        Effect.Parameters["r"].SetValue(Parameters["Radius"]);
                        break;
                }

                foreach (EffectPass pass in Effect.CurrentTechnique.Passes)
                    pass.Apply();
            }
        }
    }
}
