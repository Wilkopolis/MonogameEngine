using Microsoft.Xna.Framework.Graphics;

#pragma warning disable IDE0017 // Simplify object initialization

namespace NullSpace
{
    public partial class NullSpace
    {
        public class Sprite : Element
        {
            public override string ToString()
            {
                return "Sprite " + Key;
            }

            public static Sprite FromTexture(Texture2D texture, float x = 0, float y = 0, float scale = 1f, float zIndex = 1f)
            {
                Sprite result = new Sprite();
                result.Scale = scale;
                result.Texture = texture;
                result.Resize();
                return result;
            }

            public Sprite(float x, float y, TextureEntry t, float scale, float zIndex)
            {
                t.Used = true;
                t.Load();
                Texture = t.Texture;
                TextureDisposable = t.Disposable;
                Scale = scale;
                Position = new Vector2(x, y);
                this.zIndex = zIndex;

                BlendState = BlendState.AlphaBlend;

                Resize();
            }

            public Sprite()
            {

            }

            public override bool IsVisible()
            {
                if (this.GetBaseTexture() == null)
                    return false;

                if (Visible && Parent != null)
                    return Parent.IsVisible();
                return Visible;
            }

            Texture2D LastFrameTexture;
            public override bool IsStale()
            {
                return Texture != LastFrameTexture;
            }

            public override void TakeRenderSnapshot()
            {
                LastFrameTexture = Texture;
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
                        mask.Parameters["H"] = Height;
                    }
                    else
                    {
                        AddMask(EffectType.IncludeMask, 0, 0, Width, Height).Relative = true;
                    }
                }
                else
                {
                    Width = (int)Math.Round(Texture.Width * Scale);
                    Height = (int)Math.Round(Texture.Height * Scale);
                }
            }

            public virtual Sprite Clone()
            {
                Sprite result = FromTexture(Texture, 0, 0, Scale, zIndex);
                result.Scale = Scale;
                result.TextureDisposable = TextureDisposable;
                result.Alpha = Alpha;
                result.Rotation = Rotation;
                result.Origin = Origin;
                result.Position = Position;
                return result;
            }
        }
    }
}
