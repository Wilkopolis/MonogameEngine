using Microsoft.Xna.Framework.Graphics;
using SharpDX;

namespace NullSpace
{
    public partial class NullSpace
    {
        public class CompoundElement : Element
        {
            protected List<Element> Children = [];
            // if true, all our children will not have negative positions
            public bool PositiveJustify = false;
            // for paragraphs
            public int LineCount = 0;

            public override string ToString()
            {
                return "Combo " + Key;
            }

            public CompoundElement()
            {
                HitBoxType = HitBoxType.Compound;
            }

            public new void Fit(int dimensions, bool increase = true)
            {
                float hscale = dimensions / (float)Height;
                float wscale = dimensions / (float)Width;
                float min = hscale < wscale ? hscale : wscale;

                foreach (Element element in Children)
                    element.Scale *= min;

                Resize();
            }

            public override void Pause()
            {
                foreach (Element element in Children)
                    element.Pause();

                base.Pause();
            }

            public override void Unpause()
            {
                foreach (Element element in Children)
                    element.Unpause();

                base.Unpause();
            }

            public override List<Element> GetElements()
            {
                return Children;
            }

            public override List<Element> GetAllInteractables()
            {
                List<Element> results = [];

                if (this.MouseOverCheck || this.Clickable || this.Draggable || this.Describable || this.ToolTip != "")
                    results.Add(this);

                foreach (Element element in Children)
                {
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
                foreach (Element element in Children)
                    results.AddRange(element.GetPreppedAnimations());

                return results;
            }

            public override Element GetChild(string key)
            {
                foreach (Element child in Children)
                {
                    if (child.Key == key) return child;
                }

                return null;
            }

            public override List<Element> GetChildren(string key)
            {
                List<Element> results = [];
                foreach (Element child in Children)
                {
                    if (child.Key != null && child.Key.Contains(key)) 
                        results.Add(child);
                }

                return results;
            }
            
            public override void SetMouseOverCheck(bool value)
            {
                MouseOverCheck = value;
                foreach (Element child in Children)
                    child.SetMouseOverCheck(value);
            }

            public void RemoveChildren(string key)
            {
                int index = 0;
                while (index < Children.Count)
                {
                    Element child = Children[index];
                    if (child.Key != null && child.Key.Contains(key))
                    {
                        Remove(index);
                    }
                    else
                    {
                        index++;
                    }
                }
            }

            public void Remove(int index)
            {
                Remove(Children[index]);
            }

            public void Remove(Element element, bool unload = true)
            {
                if (unload)
                {
                    Screen ourScreen = this.GetScreen();
                    if (ourScreen != null)
                        ourScreen.Remove(element);
                }

                Children.Remove(element);
            }

            public void Clear()
            {
                // don't unload
                Children.Clear();
            }

            public override void Unload()
            {
                while (Children.Count > 0) 
                {
                    Element element = Children[0];
                    element.Unload();

                    Remove(0);
                }
            }

            public virtual void Add(Element element)
            {
                Children.Add(element);
                element.Parent = this;
            }

            public Texture2D Flatten()
            {
                // if we are empty, make dimensions 0 x 0
                if (Children.Count == 0)
                    return null;

                // render all children
                Render(true);

                // get bounds
                Resize();

                // find out calculated width and height
                float w1 = int.MaxValue;
                float w2 = int.MinValue;
                float h1 = int.MaxValue;
                float h2 = int.MinValue;
                foreach (Element element in Children)
                {
                    // find the left most element
                    float leftSide = element.Position.X + element.Offset().X;
                    if (leftSide < w1)
                        w1 = leftSide;

                    // find the right most pixel of our elements
                    float rightSide = leftSide + element.Width;
                    if (rightSide > w2)
                        w2 = rightSide;

                    // find the top most element
                    float topSide = element.Position.Y + element.Offset().Y;
                    if (topSide < h1)
                        h1 = topSide;

                    // find the bottom most pixel of our elements
                    float bottomSide = topSide + Height;
                    if (bottomSide > h2)
                        h2 = bottomSide;
                }

                float targetWidth = w2 - w1;
                float targetHeight = h2 - h1;

                Vector2 topLeft = new Vector2(w1, h1);

                Children = Children.OrderBy(e => e.zIndex).ToList();

                RenderTarget2D newTex = new RenderTarget2D(graphics, (int)targetWidth, (int)targetHeight);
                graphics.SetRenderTarget(newTex);
                graphics.Clear(Color.Transparent);

                foreach (Element element in Children)
                {
                    Vector2 localPos = element.Position + element.Offset() + element.TextOffset;

                    spriteBatch.Begin(SpriteSortMode.Immediate, element.BlendState);
                    spriteBatch.Draw(element.GetTexture(), localPos - topLeft, null, Color.White, 0f, Vector2.Zero, element.Scale, SpriteEffects.None, 1f);
                    spriteBatch.End();
                }

                // set our screen back to normal
                graphics.SetRenderTarget(null);

                return newTex;
            }

            public override void Render(bool direct)
            {
                foreach (Element child in Children)
                    child.Render(direct);
            }

            public override void Draw(bool cursor = false)
            {
                if (!Visible)
                    return;

                Vector2 backupPosition = Position;
                if (cursor)
                {
                    Position = new Vector2(CurrentMouseState.X, CurrentMouseState.Y);
                }

                Position += TextOffset;
                
                Children = Children.OrderBy(e => e.zIndex).ToList();

                foreach (Element element in Children)
                    element.Draw();
                
                // so dragging doesn't mess up our position when we release
                Position = backupPosition;
            }

            public override bool IsVisible()
            {
                if (Visible && Parent != null)
                    return Parent.IsVisible();
                return Visible;
            }

            public override bool IsOnScreen()
            {
                foreach (Element e in Children)
                {
                    if (e.IsOnScreen())
                        return true;
                }

                return false;
            }
            
            public override void Resize()
            {
                // we've calculated the width and height perfectly and this 
                // will mess it up otherwise
                if (DontResize)
                    return;

                foreach (Element element in Children)
                    element.Resize();

                // if we are empty, make dimensions 0 x 0
                if (Children.Count == 0)
                {
                    Width = 0;
                    Height = 0;
                    return;
                }

                // find out calculated width and height
                float w1 = int.MaxValue;
                float w2 = int.MinValue;
                float h1 = int.MaxValue;
                float h2 = int.MinValue;
                foreach (Element element in Children)
                {
                    if (element.IgnoreDuringSizing)
                        continue;

                    // find the left most element
                    float leftSide = element.Position.X + element.Offset().X;
                    if (leftSide < w1)
                        w1 = leftSide;

                    // find the right most pixel of our elements
                    float rightSide = leftSide + element.Width;
                    if (rightSide > w2)
                        w2 = rightSide;

                    if (element.IgnoreVerticalSizing)
                        continue;

                    // find the top most element
                    float topSide = element.Position.Y + element.Offset().Y;
                    if (topSide < h1)
                        h1 = topSide;

                    // find the bottom most pixel of our elements
                    float bottomSide = topSide + element.Height;
                    if (bottomSide > h2)
                        h2 = bottomSide;
                }

                Width = (int)(w2 - w1);
                Height = (int)(h2 - h1);

                if (PositiveJustify)
                {
                    if (w1 < 0)
                    {
                        // add -w1 to all elements
                        foreach (Element element in Children)
                            element.Position.X -= w1;
                    }
                    if (h1 < 0)
                    {
                        // add -h1 to all elements
                        foreach (Element element in Children)
                            element.Position.Y -= h1;
                    }
                }
            }
        }
    }
}
