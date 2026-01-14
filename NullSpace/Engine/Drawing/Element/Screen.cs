using Microsoft.Xna.Framework.Graphics;

namespace NullSpace;

public partial class NullSpace
{
        public class Screen : Element
        {
            // for drawing, mouse interaction, describing, everything
            public ElementDictionary<string, Element> Elements;
            // animations - work to split this out. just hope there arent any key collisions
            public Dictionary<string, Animation> Animations = new Dictionary<string, Animation>();

            protected bool MouseInteractive = true;
            protected bool KeyboardInteractive;
            public bool Leaving = false;

            public Action<float> UpdateHandler = null;
            // animation speed
            public float Speed = 1.0f;
            public long MSElapsed = 0;

            public Screen(int width, int height)
            {
                this.Width = width;
                this.Height = height;

                this.Elements = new ElementDictionary<string, Element>(this);

                this.Resize();
            }

            public override string ToString()
            {
                return "Screen " + Key;
            }

            public virtual void Setup()
            {
                
            }
            
            public virtual void Add(string key, Element element)
            {
                if (Elements.ContainsKey(key))
                    Remove(key);

                element.Parent = this;
                element.Key = key;
                Elements[element.Key] = element;
            }
            
            public override bool IsVisible()
            {
                if (Elements.Count(ele => ele.Value.Visible) == 0)
                    return false;
                
                if (Visible && Parent != null)
                    return Parent.IsVisible();
                return Visible;
            }

            public void Disable()
            {
                Visible = false;
                Paused = true;
                MouseInteractive = false;
                KeyboardInteractive = false;
            }

            public void Enable()
            {
                Alpha = 1;
                Visible = true;
                Paused = false;
                Leaving = false;
                MouseInteractive = true;
                KeyboardInteractive = true;
                
                if (this.GetScreen() != null)
                    this.GetScreen().Enable();
            }

            public void SetMouseInteractive(bool mouseInteractive)
            {
                MouseInteractive = mouseInteractive;
                
                if (mouseInteractive && this.GetScreen() != null)
                    this.GetScreen().SetMouseInteractive(mouseInteractive);
            }

            public void SetKeyboardInteractive(bool keyboardInteractive)
            {
                KeyboardInteractive = keyboardInteractive;
                
                if (keyboardInteractive && this.GetScreen() != null)
                    this.GetScreen().SetKeyboardInteractive(keyboardInteractive);
            }

            public override List<Element> GetAllInteractables()
            {
                if (!MouseInteractive)
                    return [];
                
                List<Element> results = [];
                foreach (Element element in Elements.Values)
                {
                    if (!element.IsVisible() || !element.IsOnScreen())
                        continue;

                    if (element.MouseOverCheck || element.Clickable || element.Draggable || element.Describable || element.ToolTip != "")
                        results.Add(element);

                    if (element is Screen || element is CompoundElement)
                        results.AddRange(element.GetAllInteractables());
                }

                return results;
            }

            public override List<Animation> GetPreppedAnimations()
            {
                List<Animation> results = this.PreparedAnimations;
                foreach (Element element in Elements.Values)
                    results.AddRange(element.GetPreppedAnimations());

                return results;
            }
            
            public void SetInteractiveByPattern(string pattern, bool click, bool describe, bool drag)
            {
                var keys = new List<string>(Elements.Keys);
                foreach (string key in keys)
                {
                    if (key.IndexOf(pattern) >= 0)
                    {
                        Elements[key].Clickable = click;
                        Elements[key].Describable = describe;
                        Elements[key].Draggable = drag;
                    }
                }
            }

            public override void Draw(bool p1)
            {
                if (!IsVisible())
                    return;

                spriteBatch.Begin(SpriteSortMode.Immediate, BlendState);
                spriteBatch.Draw(GetTexture(), this.ScreenPos(), null, Color.White * GetAlpha(), 0f, Vector2.Zero, 1f, SpriteEffects.None, 1f);
                spriteBatch.End();
            }

            public override void Resize()
            {
                if (Texture != null)
                    Texture.Dispose();

                Texture = new RenderTarget2D(graphics, Width, Height, false, SurfaceFormat.Color, DepthFormat.None, 0, RenderTargetUsage.PreserveContents);
                TextureDisposable = true;
            }

            public override void Pause()
            {
                this.Paused = true;
                
                base.Pause();
            }

            public override void Unpause()
            {
                this.Paused = false;
                
                base.Unpause();
            }

            public override void Unload()
            {
                foreach (Element element in Elements.Values)
                    Remove(element);

                foreach (EffectAgent agent in EffectAgents)
                    agent.Unload();

                Dispose();
            }

            public void Dispose()
            {
                if (CanvasA != null)
                    CanvasA.Dispose();
                if (CanvasB != null)
                    CanvasB.Dispose();
                if (Texture != null)
                    Texture.Dispose();

                CanvasA = null;
                CanvasB = null;
                Texture = null;
            }

            public override Animation SetTimeout(Action action, int millis, string keyBase = "")
            {
                string key = keyBase;
                if (keyBase == "")
                    key = "timeout" + Flags["hash"]++;

                Animation timeout = new TimeBuffer(millis, action);
                timeout.Key = key;
                timeout.Id = Hash++;
                Animations[timeout.Key] = timeout;
                return timeout;
            }
            
            public virtual void Keyboard_HandleInputPress(InputEvent inputEvent)
            {
                if (inputEvent.Consumed)
                    return;
                
                if (!this.KeyboardInteractive)
                    return;

                List<Element> elements = [..this.Elements.Values];
                foreach (Element element in elements)
                {
                    if (element is Screen screen)
                        screen.Keyboard_HandleInputPress(inputEvent);
                }
            }
        
            public virtual void Keyboard_HandleInputHold(InputEvent inputEvent)
            {
                if (!this.KeyboardInteractive)
                    return;

                List<Element> elements = [.. this.Elements.Values];
                foreach (Element element in elements)
                {
                    if (element is Screen screen)
                        screen.Keyboard_HandleInputHold(inputEvent);
                }
            }
        
            public virtual void Keyboard_HandleInputRelease(InputEvent inputEvent)
            {
                if (inputEvent.Consumed)
                    return;
                
                if (!this.KeyboardInteractive)
                    return;

                if (inputEvent.InputType == InputType.Quit)
                    Program.Game.Exit();

                //if (inputEvent.InputType == InputType.Debug1)
                //{
                //    inputEvent.Consumed = true;

                //    PumpPathFinding();
                //    DrawIceSlidingPuzzle();
                //}

                //if (inputEvent.InputType == InputType.Debug2)
                //{
                //    inputEvent.Consumed = true;
                    
                //    TestIceSlidingPuzzle();
                //}

                //if (inputEvent.InputType == InputType.Debug3)
                //{
                //    inputEvent.Consumed = true;

                //    //Random = new DTRandom("{\"_impl\":{\"_s0\":18084082532149315039,\"_s1\":10310138762496838964,\"_s2\":6333464410937805685,\"_s3\":14268737383344721530}}");
                //    //Random = new DTRandom("{\"_impl\":{\"_s0\":8005582792652861447,\"_s1\":17505606376805094606,\"_s2\":12170273526728909959,\"_s3\":12120809223096663187}}");

                //    TestIceSlidingPuzzle();

                //    int minMoveRequirement = 9;
                //    do
                //    {
                //        while (!PumpPathFinding());

                //    } while (IceSlideSolver.puzzle.ShortestPath.Count < minMoveRequirement);

                //    DrawIceSlidingPuzzle();
                //}

                List<Element> elements = [.. this.Elements.Values];
                foreach (Element element in elements)
                {
                    if (element is Screen screen)
                        screen.Keyboard_HandleInputRelease(inputEvent);
                }
            }

            public virtual void OnScrollUp(Vector2 MousePos)
            {
                if (!this.MouseInteractive)
                    return;

                List<Element> elements = [.. this.Elements.Values];
                foreach (Element element in elements)
                {
                    if (element is Screen screen && screen.IsMouseOver(MousePos))
                        screen.OnScrollUp(MousePos);
                }
            }

            public virtual void OnScrollDown(Vector2 MousePos)
            {
                if (!MouseInteractive)
                    return;

                List<Element> elements = [.. this.Elements.Values];
                foreach (Element element in elements)
                {
                    if (element is Screen screen && screen.IsMouseOver(MousePos))
                        screen.OnScrollDown(MousePos);
                }
            }
            
            public virtual void Update(float dt)
            {
                if (Paused)
                    return;
                
                float deltaTime = dt * Speed;
                this.MSElapsed += (long)deltaTime;

                // do any animations
                List<KeyValuePair<string, Animation>> SortedAnim = Animations.OrderBy(kvp => kvp.Value.Id).ToList();

                // do any animations
                for (int i = 0; i < SortedAnim.Count; i++)
                {
                    var entry = SortedAnim.ElementAt(i);
                    Animation animation = entry.Value;
                    
                    if (!animation.Began)
                        animation.Begin(this);

                    // make some software animations lower framerate
                    if (this.MSElapsed - animation.LastFrame >= animation.FrameLength)
                    {
                        if (animation.Running)
                            animation.Tick(deltaTime);

                        animation.LastFrame = this.MSElapsed;

                        if (animation.Over)
                        {
                            Animations.Remove(entry.Key);
                            animation.Callback?.Invoke();
                        }
                    }
                }

                // update all our children
                // DO IT THIS WAY in case we modify elements (we do in event screens)
                List<Element> children = [.. Elements.Values];
                foreach (Element element in children)
                {
                    if (element is Screen screen)
                        screen.Update(deltaTime);
                }

                UpdateHandler?.Invoke(deltaTime);
            }

            public override bool IsStale()
            {
                // if any element is stale

                // if any element position changed

                // or any new 

                // for now we are going to avoid checking the above
                // it seems a bit calculation intensive, and it will likely result in true

                return true;
            }

            public override void Render(bool direct = false)
            {
                var start = DateTime.Now;
                if (!direct)
                {
                    if (Paused)
                        return;

                    if (!IsVisible())
                        return;

                    if (!AreEffectsStale() && !IsStale())
                        return;
                }

                // render out all our elements
                foreach (Element element in Elements.Values)
                    element.Render(direct);

                // draw everything to the render target
                graphics.SetRenderTarget((RenderTarget2D)Texture);
                graphics.Clear(RenderColor);

                // sort all the elements by zIndex
                List<Element> toDraw = new List<Element>(Elements.Values);
                toDraw = toDraw.OrderBy(o => o.GetzIndex()).ToList();

                // draw elements accoring to z-index
                foreach (Element element in toDraw)
                    element.Draw();

                graphics.SetRenderTarget(null);
                
                if (EffectAgents.Count > 10)
                    Oops();

                if (EffectAgents.Count > 0)
                {
                    if (CanvasA == null || CanvasA.Width != Width || CanvasA.Height != Height)
                    {
                        if (CanvasA != null)
                        {
                            CanvasA.Dispose();
                            CanvasA = null;
                        }

                        CanvasA = new RenderTarget2D(graphics, Width, Height);
                    }
                    if (CanvasB == null || CanvasB.Width != Width || CanvasB.Height != Height)
                    {
                        if (CanvasB != null)
                        {
                            CanvasB.Dispose();
                            CanvasB = null;
                        }

                        CanvasB = new RenderTarget2D(graphics, Width, Height);
                    }
                }

                if (EffectAgents.Count > 0)
                {
                    EffectAgents.Sort(delegate (EffectAgent a, EffectAgent b)
                    {
                        return a.Priority.CompareTo(b.Priority);
                    });

                    // draw the texture out
                    graphics.SetRenderTarget(CanvasA);
                    graphics.Clear(RenderColor);

                    spriteBatch.Begin(SpriteSortMode.Immediate, BlendState);
                    spriteBatch.Draw(Texture, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 1f);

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
                
                var end = DateTime.Now;
                var duration = end - start;
                if (duration.TotalMilliseconds > 50)
                {
                     LOG(this.ToString() + " rendered in " + (duration));
                }
            }

            public void Remove(Element element, bool unload = true)
            {
                if (element == null)
                    return;

                if (element is CompoundElement compound)
                {
                    foreach (Element child in compound.GetElements())
                        Remove(child, unload);
                }

                if (unload)
                    element.Unload();

                if (Elements.ContainsValue(element))
                    Elements.Remove(element.Key);

                element = null;
            }

            public virtual void Remove(String key)
            {
                if (key == null)
                    return;

                Element element = null;

                if (Elements.ContainsKey(key))
                    element = Elements[key];

                if (element == null)
                    return;

                element.Unload();

                if (Elements.ContainsKey(key))
                    Elements.Remove(key);
                if (Animations.ContainsKey(key))
                    Animations.Remove(key);

                element = null;
            }

            public void RemoveByPattern(string pattern)
            {
                if (pattern == null)
                    return;

                var keys = new List<string>(Elements.Keys);
                foreach (string key in keys)
                {
                    if (key.IndexOf(pattern) >= 0 && Elements.ContainsKey(key))
                    {
                        Remove(Elements[key]);
                    }
                }

                var keys5 = new List<string>(Animations.Keys);
                foreach (string key in keys5)
                {
                    if (key.IndexOf(pattern) >= 0)
                    {
                        Animations.Remove(key);
                    }
                }
            }
            
            public void RemoveByPattern(List<string> patterns)
            {
                if (patterns == null || patterns.Count == 0)
                    return;

                var keys = new List<string>(Elements.Keys);
                foreach (string key in keys)
                {
                    if (patterns.Any(pat => key.IndexOf(pat) >= 0) && Elements.ContainsKey(key))
                    {
                        Remove(Elements[key]);
                    }
                }

                var keys5 = new List<string>(Animations.Keys);
                foreach (string key in keys5)
                {
                    if (patterns.Any(pat => key.IndexOf(pat) >= 0))
                    {
                        Animations.Remove(key);
                    }
                }
            }

            public void HideByPattern(string pattern)
            {
                var keys = new List<string>(Elements.Keys);
                foreach (string key in keys)
                {
                    if (key.IndexOf(pattern) >= 0)
                    {
                        Elements[key].Visible = false;
                    }
                }
            }

            public void ShowByPattern(string pattern)
            {
                var keys = new List<string>(Elements.Keys);
                foreach (string key in keys)
                {
                    if (key.IndexOf(pattern) >= 0)
                    {
                        Elements[key].Visible = true;
                    }
                }
            }

            public List<Element> GetElementsByPattern(string pattern)
            {
                List<Element> result = [];

                var keys = new List<string>(Elements.Keys);
                foreach (string key in keys)
                {
                    if (key.IndexOf(pattern) >= 0)
                    {
                        result.Add(Elements[key]);
                    }
                }

                return result;
            }

            public void RemoveAllElements()
            {
                foreach (Element element in Elements.Values)
                    Remove(element);
                
                Elements.Clear();
                Animations.Clear();
            }
        }
}