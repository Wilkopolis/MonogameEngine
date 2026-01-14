using Microsoft.Xna.Framework.Graphics;

#pragma warning disable IDE0017 // Simplify object initialization

namespace NullSpace
{
    public partial class NullSpace
    {
        public static Sprite MakeDropShadow(Element element, float strokeRadius = 1f, float blurRadius = 3, Color color = new Color(), int margin = 10)
        {
            // if the element hasn't been rendered yet, render it out
            if (element.GetTexture() == null)
                element.Render(true);

            // 1. Make a RT2D of original texture + some space
            RenderTarget2D rt2d = new RenderTarget2D(graphics, element.Width + margin, element.Height + margin);

            Sprite result = Sprite.FromTexture(rt2d);
            result.TextureDisposable = true;
            result.BlendState = BlendState.AlphaBlend;

            // 2. Render out original texture to the target color
            graphics.SetRenderTarget(rt2d);
            graphics.Clear(Color.Transparent);
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend);

            Vector2 pos = new Vector2(rt2d.Width / 2f, rt2d.Height / 2f) - new Vector2(element.Width / 2f, element.Height / 2f) + element.TextOffset;

            EffectAgent darken = new EffectAgent();
            darken.Effect = Effects["color_in"];
            darken.Parameters["R"] = color.R / 255f;
            darken.Parameters["G"] = color.G / 255f;
            darken.Parameters["B"] = color.B / 255f;
            darken.Parameters["forceAlpha"] = 0;
            darken.Type = EffectAgentType.Color;
            darken.Apply(result);

            spriteBatch.Draw(element.GetTexture(), pos, null, Color.White, 0f, Vector2.Zero, element.Scale, SpriteEffects.None, 1f);

            spriteBatch.End();
            graphics.SetRenderTarget(null);

            result.Texture = rt2d;
            result.Resize();

            // 3. Render out with a stroke
            result.AddStroke(EffectType.Stroke, strokeRadius, Color.Black);
            // 4. Blur the result
            result.AddBlur(EffectType.Blur, blurRadius);
            result.Render(true);

            result.Position = element.Position;
            result.TextOffset = new Vector2(-margin / 2, -margin / 2);
            result.zIndex = element.zIndex - ScreenLayer.Epsilon;

            return result;
        }

        public static Sprite MakeShadowBox(int pixelWidth, int pixelHeight, float r = 0, float g = 0, float b = 0, float blurRadius = 6)
        {
            Color color = new Color(r, g, b);
            Box textBackdrop = new Box(pixelWidth, pixelHeight, color, 0, 0, 1f);

            // make it a render target
            RenderTarget2D rt2dHolder = new RenderTarget2D(graphics, pixelWidth + 20, pixelHeight + 20);
            graphics.SetRenderTarget(rt2dHolder);
            graphics.Clear(Color.Transparent);
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend);
            spriteBatch.Draw(textBackdrop.GetTexture(), new Vector2(10, 10), Color.White);
            spriteBatch.End();
            // set our screen back to normal
            graphics.SetRenderTarget(null);

            Sprite resultantBackdrop = Sprite.FromTexture(rt2dHolder);
            resultantBackdrop.IgnoreDuringSizing = true;
            resultantBackdrop.TextureDisposable = true;
            resultantBackdrop.AddBlur(EffectType.Blur, blurRadius);

            return resultantBackdrop;
        }

        public static Box MakeBorder(Element element, int radius, Color color)
        {
            Box border = new Box(element.Width + 2 * radius, element.Height + 2 * radius, color, 0, 0, 1f);
            border.Clickable = false;
            border.Describable = false;
            border.Clickable = false;
            border.Position = element.Position - new Vector2(radius, radius);
            border.AddBorder(EffectType.Border, radius);
            border.zIndex = element.zIndex - ScreenLayer.Epsilon;
            return border;
        }

        public static Element MakeAuricText(Text text, float alphaAdj = .25f, int margin = 20)
        {
            // if the element hasn't been rendered yet, render it out
            if (text.GetTexture() == null)
                text.Render(true);

            // 1.Make a RT2D of original texture + 50 %
            RenderTarget2D rt2d = new RenderTarget2D(graphics, text.Width + margin, text.Height + margin);

            // 2. Render out original texture at +25% as black and white
            graphics.SetRenderTarget(rt2d);
            graphics.Clear(Color.Black);
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.NonPremultiplied);

            Vector2 pos = new Vector2(rt2d.Width / 2f, rt2d.Height / 2f) - new Vector2(text.Width / 2f, text.Height / 2f);

            Vector2 localPosition = pos + text.TextOffset;

            // its a text element with no effects has no texture
            if (text.Font is DTSpriteFont spriteFont)
                spriteBatch.DrawString(spriteFont.SpriteFont, text.String, localPosition, text.Color * text.Alpha, text.Rotation, text.Origin, 1f, SpriteEffects.None, 1f);
            else
                spriteBatch.Draw(text.GetTexture(), localPosition, null, Color.White * text.Alpha, text.Rotation, text.Origin, 1f, SpriteEffects.None, 1f);
            spriteBatch.End();
            graphics.SetRenderTarget(null);

            Box result = new Box(rt2d.Width, rt2d.Height, Color.Black, 0, 0, 1f);
            result.TextureDisposable = true;
            EffectAgent FBM1 = result.AddEffect(EffectType.FBM1);
            FBM1.Parameters["Alpha1"] = alphaAdj;
            result.AddMask(EffectType.BWMask, texture: rt2d, textureDisposable: true);
            result.Position = text.Position;
            result.IgnoreDuringSizing = true;
            result.TextOffset = new Vector2(-margin / 2, -margin / 2);
            result.zIndex = text.zIndex;
            return result;
        }
        
        public class Box : Element
        {
            public Box(float w, float h, Color color, float x = 0, float y = 0, float zIndex = 1)
            {
                if (w <= 0)
                    throw new ArgumentOutOfRangeException("w", "Box size must be positive.");
                if (h <= 0)
                    throw new ArgumentOutOfRangeException("h", "Box size must be positive.");
                
                Position = new Vector2(x, y);
                Width = (int)Math.Round(w);
                Height = (int)Math.Round(h);
                Color = color;
                this.zIndex = zIndex;
                
                BlendState = BlendState.NonPremultiplied;

                Resize();
            }

            public override void Unload()
            {
                if (Texture != null)
                    Texture.Dispose();

                Texture = null;

                if (CanvasA != null)
                    CanvasA.Dispose();
                if (CanvasB != null)
                    CanvasB.Dispose();

                CanvasA = null;
                CanvasB = null;

                foreach (EffectAgent agent in EffectAgents)
                    agent.Unload();
            }

            public void UnloadKeepMasks()
            {
                if (Texture != null)
                    Texture.Dispose();

                Texture = null;

                if (CanvasA != null)
                    CanvasA.Dispose();
                if (CanvasB != null)
                    CanvasB.Dispose();

                CanvasA = null;
                CanvasB = null;
            }

            public override void Resize()
            {
                if (DontResize)
                    return;

                Width = (int)Math.Round(Width * 1 * Scale);
                Height = (int)Math.Round(Height * 1 * Scale);

                if (ResizeWithMask)
                {
                    if (HasEffect(EffectType.IncludeMask))
                    {
                        EffectAgent mask = GetEffect(EffectType.IncludeMask);
                        mask.Parameters["W"] = Width;
                    }
                    else
                    {
                        AddMask(EffectType.IncludeMask, 0, 0, Width, HEIGHT).Relative = true;
                    }
                }
                else
                {
                    RecalcTexture();
                }
            }

            public void RecalcTexture()
            {
                UnloadKeepMasks();

                if (Height <= 0 || Width <= 0)
                    return;

                RenderTarget2D renderTarget = new RenderTarget2D(graphics, Width, Height);

                graphics.SetRenderTarget(renderTarget);

                graphics.Clear(Color);

                graphics.SetRenderTarget(null);

                Texture = renderTarget;
            }
            
            public override bool IsStale()
            {
                return Texture == null;
            }

            public void RenderBox()
            {
                if (TextureDisposable && Texture != null)
                    Texture.Dispose();

                if (CanvasA != null)
                    CanvasA.Dispose();
                if (CanvasB != null)
                    CanvasB.Dispose();

                CanvasA = null;
                CanvasB = null;

                if (Width <= 0 || Height <= 0)
                    return;

                RenderTarget2D renderTarget = new RenderTarget2D(graphics, Width, Height);

                graphics.SetRenderTarget(renderTarget);
                graphics.Clear(Color);
                graphics.SetRenderTarget(null);

                Texture = renderTarget;
            }
            
            // box stale
            //  if the font / string / font size / color
            public Dictionary<string, string> BoxStateSnapshot = [];
            public bool IsBoxStale()
            {
                if (BoxStateSnapshot.Count == 0)
                    return true;

                if (BoxStateSnapshot["Width"] != Width + "")
                    return true;

                if (BoxStateSnapshot["Height"] != Height + "")
                    return true;

                if (BoxStateSnapshot["ColorR"] != Color.R + "")
                    return true;

                if (BoxStateSnapshot["ColorG"] != Color.G + "")
                    return true;

                if (BoxStateSnapshot["ColorB"] != Color.B + "")
                    return true;

                return false;
            }
            
            public override void TakeRenderSnapshot()
            {
                BoxStateSnapshot.Clear();
                BoxStateSnapshot["Width"] = Width + "";
                BoxStateSnapshot["Height"] = Height + "";
                BoxStateSnapshot["ColorR"] = Color.R + "";
                BoxStateSnapshot["ColorG"] = Color.G + "";
                BoxStateSnapshot["ColorB"] = Color.B + "";
            }
            
            public Box Clone()
            {
                Box result = new Box(Width, Height, Color, 0, 0, zIndex);
                result.Rotation = Rotation;
                result.Origin = Origin;
                result.Position = Position;
                foreach (EffectAgent ea in EffectAgents)
                {
                    result.EffectAgents.Add(ea.Clone());
                }

                result.Target = Target;

                return result;
            }
        }
    }
}
