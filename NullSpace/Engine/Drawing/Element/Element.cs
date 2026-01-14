using Microsoft.Xna.Framework.Graphics;
using Newtonsoft.Json;

#pragma warning disable IDE0017 // Simplify object initialization

namespace NullSpace
{
    public partial class NullSpace
    {
        public enum RotationStyle { 
            Fixed,     // Adds origin to position
            InPlace,   // Adds origin and scales it to sprite scale
            Remote     // Does NOT add origin to pixel position
        }

        public abstract partial class Element
        {
            public Texture2D Texture;
            public bool TextureDisposable;

            public Color Color;

            public int Width;
            public int Height;

            // for linking to dictionaries
            public string Key;

            public Vector2 Position = Vector2.Zero;
            public bool SnapToPixel = true;
            public Vector2 Origin = Vector2.Zero;
            public Vector2 TextOffset = Vector2.Zero;
            public Offset CursorOffset = new Offset();
            public SerializableDictionary<string, Offset> Offsets = new SerializableDictionary<string, Offset> { { "pushed", new Offset() } };
            public HashSet<string> ScrollKeys = [];
            
            public bool Visible = true;
            
            public CursorType Cursor = CursorType.Arrow;
            
            public float zIndex = 1f;
            public SerializableDictionary<string, float> zIndexOffsets = new SerializableDictionary<string, float>();
            
            public float Rotation = 0;
            public RotationStyle RotationStyle = RotationStyle.Fixed;
            
            public bool FlipHorizontal = false;
            public bool FlipVertical = false;
            
            public float Scale = 1f;
            public Vector2 ScaleVector = new Vector2(1, 1);
            
            public int DrawTimes = 1;
            
            public bool PosNearestPixel = true;
            
            public Color RenderColor = Color.Transparent;
            
            public float Alpha = 1f;
            public Dictionary<string, float> AlphaStack =  new Dictionary<string, float>();
            public Dictionary<string, float> Flags = new Dictionary<string, float> { { "hash", 0 }, { "active", 0 }, { "BackupAlpha", 0 } };
            public long HashCounter = 0;
            
            public BlendState BlendState = BlendState.AlphaBlend;

            // this is for compound elements if they want to inherit alpha
            public bool DoNotInheritAlpha = false;

            // for compound elements where resize breaks because of text height stuff
            public bool DontResize = false;

            // for boxes so they dont remake the texture
            public bool ResizeWithMask = false;

            // for text
            public Font Font;
            public string String = "";
            public static RenderTarget2D TextCanvas;

            public List<Animation> Animations = new List<Animation>();
            public List<Animation> PreparedAnimations = new List<Animation>();

            // buttons and draggong
            public bool Pressed;
            
            // public bool Interactive = true;
            public bool Describable = false;
            public bool MouseOverCheck;
            public bool Clickable = false;
            public bool Draggable = false;
            // for screen rendering and animating
            public bool Paused = false;

            // for describing
            public Object Target;
            public string ToolTip = "";

            // for compound elements
            public Element Parent;
            public bool IgnoreDuringSizing = false;
            // for some text components in paragraphs
            public bool IgnoreVerticalSizing = false;

            // for things that are drawn to a renderTarget
            public RenderTarget2D CanvasA;
            // you can't draw a render target to itself, store this here
            public RenderTarget2D CanvasB;

            protected List<EffectAgent> EffectAgents = new List<EffectAgent>();
            
            public abstract void Resize();
            public abstract void Unload();

            // the action to perform when we click the button
            public Action<bool, Element> MouseDownHandler;
            // mouse downed and moused up
            public Action<bool, Element> ClickHandler;
            // when you dragging on this element
            public Action<bool, Element> DragHandler;
            // when you finish dragging this element
            public Action<bool, Element> DragReleaseHandler;
            // when you mouse over the thing
            public Action<Element> MouseOverHandler;
            // when you leave the thing
            public Action<Element> MouseLeaveHandler;
            
            public Sound DragSound = null;
            public Sound ClickSound = null;
            public Sound MouseOverSound = null;
            public Sound MouseDownSound = null;
            public Sound MouseLeaveSound = null;
            public Sound DragReleaseSound = null;

            public void OnClick(bool left)
            {
                // play its sound effect
                if (ClickSound != null)
                    ClickSound.Play();

                if (ClickHandler != null)
                    LOG(Key + ".OnClick(): " + ClickHandler.Method.Name);

                ClickHandler?.Invoke(left, this);
            }

            public void OnDrag(bool left)
            {
                if (DragHandler != null)
                    LOG(Key + ".OnDrag(): " + DragHandler.Method.Name);

                // play its sound effect
                if (DragSound != null)
                    DragSound.Play();

                DragHandler?.Invoke(left, this);
            }

            public void OnDragRelease(bool left)
            {
                if (DragReleaseHandler != null)
                    LOG(Key + ".OnDragRelease(): " + DragReleaseHandler.Method.Name);

                // play its sound effect
                if (DragReleaseSound != null)
                    DragReleaseSound.Play();

                DragReleaseHandler?.Invoke(left, this);
            }

            public virtual void OnMouseDown(bool left)
            {
                if (MouseDownHandler != null)
                    LOG(Key + ".OnMouseDown(): " + MouseDownHandler.Method.Name);

                Pressed = true;

                // play its sound effect
                if (MouseDownSound != null)
                    MouseDownSound.Play();

                MouseDownHandler?.Invoke(left, this);
            }

            public virtual void OnMouseUp(bool left)
            {
                if (Pressed && Clickable)
                    OnClick(left);
            }

            public virtual void OnMouseOver()
            {
                // play its sound effect
                if (MouseOverSound != null)
                    MouseOverSound.Play();
                    
                MouseOverHandler?.Invoke(this);                
            }

            public void OnMouseLeave()
            {
                // play its sound effect
                if (MouseLeaveSound != null)
                    MouseLeaveSound.Play();
                    
                MouseLeaveHandler?.Invoke(this);    
            }
            
            public Screen GetScreen()
            {
                Element localElement = this;
                while (localElement != null)
                {
                    if (localElement.Parent is Screen)
                        return (Screen)localElement.Parent;
                    localElement = localElement.Parent;
                }

                return null;
            }

            public virtual List<Element> GetAllInteractables()
            {
                return [];
            }

            public virtual List<Animation> GetPreppedAnimations()
            {
                return this.PreparedAnimations;
            }
            
            public virtual Animation SetTimeout(Action action, int millis, string keyBase = "")
            {
                throw new NotImplementedException();
            }

            public virtual List<Element> GetElements()
            {
                throw new NotImplementedException();
            }

            public virtual Element GetChild(string key)
            {
                throw new NotImplementedException();
            }

            public virtual List<Element> GetChildren(string key)
            {
                throw new NotImplementedException();
            }
            
            public float GetAlpha()
            {
                float alpha = Alpha;
                
                foreach (float alph in AlphaStack.Values)
                    alpha *= alph;
                
                if (Parent != null)
                    alpha *= Parent.GetAlpha();

                return alpha;
            }

            public virtual Texture2D GetBaseTexture()
            {
                return Texture;
            }

            public virtual Texture2D GetTexture()
            {
                if (EffectAgents.Count > 0)
                {
                    if (EffectAgents.Count % 2 == 1)
                        return CanvasB;
                    return CanvasA;
                }

                return this.GetBaseTexture();
            }

            public virtual void Draw(bool cursor = false)
            {
                if (DraggingElement == this && !cursor)
                    return;
                
                if (!IsVisible())
                    return;

                Vector2 position = ScreenPos();
                Vector2 sanitized = position;
                if (SnapToPixel)
                    sanitized = new Vector2((float)Math.Round(position.X), (float)Math.Round(position.Y));
                
                if (RotationStyle == RotationStyle.Fixed)
                    sanitized += Origin;
                else if(RotationStyle == RotationStyle.InPlace)
                    sanitized += Origin * Scale;   
                
                if (cursor)
                {
                    sanitized = new Vector2(CurrentMouseState.X, CurrentMouseState.Y) + Origin + this.CursorOffset;
                }

                spriteBatch.Begin(SpriteSortMode.Immediate, BlendState);

                Vector2 scale = new Vector2(Scale, Scale);
                if (ScaleVector.X != 1 || ScaleVector.Y != 1)
                    scale = ScaleVector;

                // only used in drawing
                sanitized += TextOffset;
                
                SpriteEffects flipX = FlipHorizontal ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
                SpriteEffects flipY = FlipVertical ? SpriteEffects.FlipVertically : SpriteEffects.None;
                
                for (int i = 0; i < DrawTimes; i++)
                    spriteBatch.Draw(GetTexture(), sanitized, null, Color.White * GetAlpha(), Rotation, Origin, scale, flipX | flipY, 1f);

                spriteBatch.End();
            }

            public virtual bool IsStale()
            {
                return false;
            }

            public virtual bool AreEffectsStale()
            {
                foreach (EffectAgent agent in EffectAgents)
                {
                    if (agent.IsStale())
                        return true;
                }

                return false;
            }
            
            public virtual void TakeRenderSnapshot()
            {

            }
            
            public virtual void Render(bool direct)
            {
                if (!direct)
                {
                    if (!IsVisible())
                        return;

                    if (!AreEffectsStale() && !IsStale())
                        return;
                }

                if (this is Text text && text.IsTextStale())
                    text.RenderText();
                if (this is Box box && box.IsBoxStale())
                    box.RenderBox();

                TakeRenderSnapshot();

                if (EffectAgents.Count > 10)
                    Oops();

                foreach (EffectAgent agent in EffectAgents)
                    agent.Render(direct);

                int RenderWidth = this.GetBaseTexture().Width;
                int RenderHeight = this.GetBaseTexture().Height;

                if (EffectAgents.Count > 0)
                {
                    if (CanvasA == null || CanvasA.Width != RenderWidth || CanvasA.Height != RenderHeight)
                    {
                        if (CanvasA != null)
                        {
                            CanvasA.Dispose();
                            CanvasA = null;
                        }

                        CanvasA = new RenderTarget2D(graphics, RenderWidth, RenderHeight);
                    }

                    if (CanvasB == null || CanvasB.Width != RenderWidth || CanvasB.Height != RenderHeight)
                    {
                        if (CanvasB != null)
                        {
                            CanvasB.Dispose();
                            CanvasB = null;
                        }

                        CanvasB = new RenderTarget2D(graphics, RenderWidth, RenderHeight);
                    }
                }

                if (EffectAgents.Count > 0)
                {
                    // lower priority goes first
                    EffectAgents.Sort(delegate (EffectAgent a, EffectAgent b)
                    {
                        return a.Priority.CompareTo(b.Priority);
                    });

                    // draw the texture out
                    graphics.SetRenderTarget(CanvasA);
                    graphics.Clear(RenderColor);

                    spriteBatch.Begin(SpriteSortMode.Immediate, BlendState);
                    spriteBatch.Draw(this.GetBaseTexture(), Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 1f);

                    // draw it per each effect
                    for (int i = 0; i < EffectAgents.Count; i++)
                    {
                        if (i % 2 == 1)
                        {
                            graphics.SetRenderTarget(CanvasA);
                            graphics.Clear(RenderColor);

                            EffectAgent effect = EffectAgents[i];

                            effect.Apply(this);

                            spriteBatch.Draw(CanvasB, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 1f);
                        }
                        else
                        {
                            graphics.SetRenderTarget(CanvasB);
                            graphics.Clear(RenderColor);

                            EffectAgent effect = EffectAgents[i];

                            effect.Apply(this);

                            spriteBatch.Draw(CanvasA, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 1f);
                        }
                    }

                    spriteBatch.End();

                    // set our screen back to normal
                    graphics.SetRenderTarget(null);
                }
            }

            public virtual void Fit(int dimensions, bool expand = true)
            {
                if (this.Texture == null)
                    this.Render(true);

                if (this.Texture == null)
                    return;

                float hscale = dimensions / (float)Texture.Height;
                float wscale = dimensions / (float)Texture.Width;
                float min = hscale < wscale ? hscale : wscale;
                Scale = min;
                
                if (!expand)
                {
                    Scale = Math.Min(1, min);
                }

                Resize();
            }
            
            public void FitV(int dimensions, bool increase = true)
            {
                float hscale = dimensions / (float)Texture.Height;
                float wscale = dimensions / (float)Texture.Width;
                float min = hscale < wscale ? hscale : wscale;
                Scale = hscale;

                Resize();
            }

            public virtual bool IsVisible()
            {
                if (Height <= 0 || Width <= 0)
                    return false;

                if (this.GetAlpha() == 0)
                    return false;
                
                if (Visible && Parent != null)
                    return Parent.IsVisible();

                return Visible;
            }

            public virtual void SetMouseOverCheck(bool value)
            {
                MouseOverCheck = value;
            }

            public float GetzIndex()
            {
                float result = zIndex;

                foreach (float offset in zIndexOffsets.Values)
                    result += offset;

                return result;
            }

            public Vector2 AnimationOffset()
            {
                Vector2 result = Vector2.Zero;
                foreach(Animation anim in Animations)
                {
                    Vector2 offset = new Vector2(anim.Offset.X, anim.Offset.Y);

                    //offset.X = ((int)Math.Round((offset.X)));
                    //offset.Y = ((int)Math.Round((offset.Y)));

                    result += offset;
                }

                return result;
            }

            public virtual void Pause()
            {
                foreach(Animation anim in Animations)
                    anim.Pause();
                foreach (EffectAgent effect in EffectAgents)
                    effect.Paused = true;
            }

            public virtual void Unpause()
            {
                foreach(Animation anim in Animations)
                    anim.Unpause();
                foreach (EffectAgent effect in EffectAgents)
                    effect.Paused = false;
            }

            public Vector2 Offset()
            {
                Vector2 result = Vector2.Zero;
                foreach (Offset offset in Offsets.Values)
                {
                    result += new Vector2(offset.X, offset.Y);
                }
                return result;
            }
        }
    }
}