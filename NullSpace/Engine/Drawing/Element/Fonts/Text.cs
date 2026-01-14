using Microsoft.Xna.Framework.Graphics;

#pragma warning disable IDE0017 // Simplify object initialization
#pragma warning disable IDE0028 // 

namespace NullSpace
{
    public partial class NullSpace
    {
        public class Text : Sprite
        {
            public float StrokeSize = 0;
            public Color StrokeColor = Color.Black;

            public override string ToString()
            {
                return "Text " + Key;
            }

            public Text(string text, DTSpriteFont font, Color color, float x = 0, float y = 0, float zIndex = 1f)
            {
                Position = new Vector2(x, y);
                String = text;
                Font = font;
                Color = color;
                this.zIndex = zIndex;
            
                BlendState = BlendState.AlphaBlend;
            
                Resize();
            
                TextureDisposable = true;
            
                TextOffset = new Vector2(-20, -20);
            }

            public Text(string text, DTSpriteFont font, float x = 0, float y = 0, float zIndex = 1f)
            {
                Position = new Vector2(x, y);
                String = text;
                Font = font;
                Color = COLORS.text_bright_1;
                this.zIndex = zIndex;
            
                BlendState = BlendState.AlphaBlend;
            
                Resize();
            
                TextureDisposable = true;
            
                TextOffset = new Vector2(-20, -20);
            }
            
            public Text(string text, SDFFont font, int fontSize, Color color, float x = 0, float y = 0, float zIndex = 1f)
            {
                Position = new Vector2(x, y);
                String = text;
                Font = font.Clone();
                Font.FontSize = fontSize;
                Color = color;
                this.zIndex = zIndex;

                BlendState = BlendState.AlphaBlend;

                Resize();

                TextureDisposable = true;

                TextOffset = new Vector2(-20, -20);
            }

            public Text(string text, SDFFont font, int fontSize, float x = 0, float y = 0, float zIndex = 1f)
            {
                Position = new Vector2(x, y);
                String = text;
                Font = font.Clone();
                Font.FontSize = fontSize;
                Color = COLORS.text_bright_1;
                this.zIndex = zIndex;

                BlendState = BlendState.AlphaBlend;

                Resize();

                TextureDisposable = true;

                TextOffset = new Vector2(-20, -20);
            }
            
            public override void Fit(int width, bool expand = false)
            {
                if (Font is SDFFont)
                {
                    if (expand)
                    {
                        // bring it up to the limit
                        while (Width <= width)
                        {
                            Font.FontSize++;
                            Resize();

                            // if we crossed the line, go back one
                            if (Width > width)
                            {
                                Font.FontSize--;
                                Resize();
                            }
                        }
                    }
                    else
                    {
                        while (Width > width)
                        {
                            Font.FontSize--;
                            Resize();
                        }
                    }
                }
                else
                {
                    base.Fit(width, expand);
                }
            }

            public override bool IsVisible()
            {
                if (String == "")
                    return false;

                if (Visible && Parent != null)
                    return Parent.IsVisible();
                return Visible;
            }

            public override bool IsStale()
            {
                return IsTextStale();
            }

            // text stale
            //  if the font / string / font size / color
            public Dictionary<string, string> TextStateSnapshot = [];
            public bool IsTextStale()
            {
                if (TextStateSnapshot.Count == 0)
                    return true;

                if (TextStateSnapshot["FontName"] != Font.Name)
                    return true;

                if (TextStateSnapshot["FontSize"] != Font.FontSize + "")
                    return true;

                if (TextStateSnapshot["String"] != String)
                    return true;

                if (TextStateSnapshot["ColorR"] != Color.R + "")
                    return true;

                if (TextStateSnapshot["ColorG"] != Color.G + "")
                    return true;

                if (TextStateSnapshot["ColorB"] != Color.B + "")
                    return true;

                return false;
            }

            public void TakeTextRenderSnapshot()
            {
                TextStateSnapshot.Clear();
                TextStateSnapshot["FontName"] = Font.Name;
                TextStateSnapshot["FontSize"] = Font.FontSize + "";
                TextStateSnapshot["String"] = String;
                TextStateSnapshot["ColorR"] = Color.R + "";
                TextStateSnapshot["ColorG"] = Color.G + "";
                TextStateSnapshot["ColorB"] = Color.B + "";
            }

            public override Text Clone()
            {
                if (Font is DTSpriteFont)
                    return new Text(String, (DTSpriteFont)Font, Color, Position.X, Position.Y, zIndex);
                return new Text(String, (SDFFont)Font, Font.FontSize, Color, Position.X, Position.Y, zIndex);
            }

            public override void Resize()
            {
                if (Font is SDFFont sdfFont)
                {
                    Vector2 dimensions = Font.FieldFont.MeasureString(String, false) * sdfFont.FontSize;
                    Width = (int)Math.Ceiling(dimensions.X);
                    Height = (int)Math.Ceiling(dimensions.Y);
                }
                else
                {
                    Vector2 dimensions = Font.SpriteFont.MeasureString(String);
                    Width = (int)Math.Ceiling(dimensions.X);
                    Height = (int)Math.Ceiling(dimensions.Y);
                }
            }

            public void RenderText()
            {
                TakeTextRenderSnapshot();

                if (Font is SDFFont)
                    RenderSDF();
                else
                    RenderSpritefont();
            }

            public void RenderSDF()
            {
                if (Texture != null)
                    Texture.Dispose();

                // render our the text to a texture
                graphics.SetRenderTarget(TextCanvas);
                graphics.Clear(RenderColor);

                Font.TextRenderer.ResetLayout();
                Font.TextRenderer.OptimizeForTinyText = Font.FontSize <= 20;
                
                float localSize = Font.FontSize;
                
                if (StrokeSize > 0)
                {
                    Font.TextRenderer.StrokeSize = StrokeSize * 1.5f * localSize / 64.0f;
                    Font.TextRenderer.LayoutText(String, Vector2.Zero, Color, StrokeColor, localSize, 0, Vector2.Zero);
                    Font.TextRenderer.RenderStrokedText();
                }
                else
                {
                    Font.TextRenderer.SimpleLayoutText(String, Vector2.Zero, Color, Color.Black, localSize);
                    Font.TextRenderer.RenderText();
                }

                spriteBatch.Begin(SpriteSortMode.Immediate, BlendState);
                Font.TextRenderer.DrawSprites(spriteBatch);
                spriteBatch.End();

                // make us a little fatter if we are stroking
                Texture = new RenderTarget2D(graphics, Width + 40, Height + 40);

                graphics.SetRenderTarget((RenderTarget2D)Texture);
                graphics.Clear(RenderColor);

                spriteBatch.Begin(SpriteSortMode.Immediate, BlendState);
                spriteBatch.Draw(TextCanvas, new Vector2(20, 20), null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 1f);
                spriteBatch.End();

                graphics.SetRenderTarget(null);
            }

            public void RenderSpritefont(bool direct = false)
            {
                if (Texture != null)
                    Texture.Dispose();

                Texture = new RenderTarget2D(graphics, Width + 40, Height + 40);

                // draw the text out first to a texture
                graphics.SetRenderTarget((RenderTarget2D)Texture);
                graphics.Clear(RenderColor);

                spriteBatch.Begin(SpriteSortMode.Immediate, BlendState);
                spriteBatch.DrawString(Font.SpriteFont, String, new Vector2(20, 20), Color, 0f, Vector2.Zero, Scale, SpriteEffects.None, 1f);
                spriteBatch.End();

                graphics.SetRenderTarget(null);
            }
        }
    }
}
