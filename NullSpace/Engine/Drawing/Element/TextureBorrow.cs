using Microsoft.Xna.Framework.Graphics;

#pragma warning disable IDE0017 // Simplify object initialization

namespace NullSpace
{
    public partial class NullSpace
    {
        public class TextureCopy : Sprite
        {
            public Element Source;

            public override string ToString()
            {
                return "TextureCopy " + Key;
            }

            public TextureCopy(float x, float y, Element s, float scale, float zIndex)
            {
                this.Source = s;
                Scale = scale;
                Position = new Vector2(x, y);
                this.zIndex = zIndex;

                BlendState = BlendState.AlphaBlend;

                Resize();
            }

            public override Texture2D GetBaseTexture()
            {
                return this.Source.GetTexture();
            }

            Texture2D LastFrameTexture;
            public override bool IsStale()
            {
                return this.Source.GetTexture() != LastFrameTexture;
            }

            public override void TakeRenderSnapshot()
            {
                LastFrameTexture = this.Source.GetTexture();
            }
            
            public override void Unload()
            {
                if (CanvasA != null)
                    CanvasA.Dispose();
                if (CanvasB != null)
                    CanvasB.Dispose();

                CanvasA = null;
                CanvasB = null;

                if (TextureDisposable && Texture != null)
                    Texture.Dispose();
                if (TextureDisposable && LastFrameTexture != null)
                    LastFrameTexture.Dispose();
                    
                Texture = null;
                LastFrameTexture = null;

                foreach (EffectAgent agent in EffectAgents)
                    agent.Unload();
            }

            public override void Resize()
            {
                if (Texture == null)
                    return;

                // box behavior ported over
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
                    Width = (int)Math.Round(Texture.Width * Scale);
                    Height = (int)Math.Round(Texture.Height * Scale);
                }
            }
        }
    }
}
