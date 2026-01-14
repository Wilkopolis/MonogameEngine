using static NullSpace.NullSpace;

namespace NullSpace;

public partial class NullSpace
{
    public abstract partial class Element
    {
        public virtual bool IsOnScreen()
        {
            Screen screen = this.GetScreen();
            if (screen == null)
                return false;

            // if offscreen, just say no
            float posx = GlobalPos().X;
            float posy = GlobalPos().Y;
            float right = Right();
            float bot = Bot();

            bool check1 = GlobalPos().X >= 0 && GlobalPos().X <= screen.Width;
            bool check2 = Right() >= 0 && Right() <= screen.Width;
            bool check3 = GlobalPos().Y >= 0 && GlobalPos().Y <= screen.Height;
            bool check4 = Bot() >= 0 && Bot() <= screen.Height;
            bool result = (check1 || check2) && (check3 || check4);
            if (!result)
                return result;

            // check for any masks
            foreach (EffectAgent ea in EffectAgents)
            {
                if (ea.EffectType == EffectType.IncludeMask && !ea.Relative)
                {
                    float x = ea.Parameters["X"];
                    float y = ea.Parameters["Y"];

                    if (ea.ScrollKey != "")
                    {
                        x += ScrollOffsets[ea.ScrollKey].X;
                        y += ScrollOffsets[ea.ScrollKey].Y;
                    }

                    result = ((GlobalPos().X > x  && GlobalPos().X < x + ea.Parameters["W"]) || (Right() > x  && Right() < x + ea.Parameters["W"])) && ((GlobalPos().Y > y  && GlobalPos().Y < y + ea.Parameters["H"]) || (Bot() > y  && Bot() < y + ea.Parameters["H"]));
                    if (!result)
                        return result;
                }
            }
            return result;
        }
        
        public virtual bool AnyPointOffScreen()
        {
            Screen screen = this.GetScreen();
            if (screen == null)
                return true;

            Vector2 pos = GlobalPos();

            return pos.X < 0 || pos.Y < 0 || pos.X + Width > WIDTH || pos.Y + Height > HEIGHT;
        }

        public virtual Vector2 GetLocalCenter()
        {
            return new Vector2(Width / 2f, Height / 2f);
        }

        public virtual Vector2 GetCenter()
        {
            return this.GlobalPos() + this.GetLocalCenter();
        }

        public virtual float GetCenterX()
        {
            return GlobalPos().X + Width / 2f;
        }

        public virtual float GetCenterY()
        {
            return GlobalPos().Y + Height / 2f;
        }

        public virtual float Bot()
        {
            return GlobalPos().Y + Height;
        }

        public virtual float Right()
        {
            return GlobalPos().X + Width;
        }

        public virtual void Center(Vector2 center)
        {
            CenterX(center.X);
            CenterY(center.Y);
        }

        public virtual void CenterX(float xPos)
        {
            float newX = xPos - Width / 2.0f;
            Position = new Vector2(newX, Position.Y);
        }

        public virtual void CenterY(float yPos)
        {
            float newY = yPos - Height / 2.0f;
            Position = new Vector2(Position.X, newY);
        }

        public Vector2 ScreenPos()
        {
            Vector2 pos = Position + AnimationOffset() + Offset();

            foreach (string ScrollKey in this.ScrollKeys)
            {
                if (ScrollOffsets.ContainsKey(ScrollKey))
                {
                    Vector2 offset = new Vector2(ScrollOffsets[ScrollKey].X, ScrollOffsets[ScrollKey].Y);
                    pos += offset;
                }
            }

            if (Parent != null && Parent is not Screen)
                pos += Parent.ScreenPos();

            if (PosNearestPixel)
            {
                pos.X = (int)Math.Round(pos.X);
                pos.Y = (int)Math.Round(pos.Y);
            }

            return pos;
        }

        public Vector2 GlobalPos()
        {
            Vector2 pos = Position + AnimationOffset() + Offset();

            foreach (string ScrollKey in this.ScrollKeys)
            {
                if (ScrollOffsets.ContainsKey(ScrollKey))
                {
                    Vector2 offset = new Vector2(ScrollOffsets[ScrollKey].X, ScrollOffsets[ScrollKey].Y);

                    offset.X = (int)Math.Round(offset.X);
                    offset.Y = (int)Math.Round(offset.Y);

                    pos += offset;
                }
            }

            if (Parent != null)
                pos += Parent.GlobalPos();

            if (PosNearestPixel)
            {
                pos.X = (int)Math.Round(pos.X);
                pos.Y = (int)Math.Round(pos.Y);
            }

            return pos;
        }

        public Vector2 PosNoPixelOffset()
        {
            Vector2 pos = Position + AnimationOffset() + Offset();

            foreach (string ScrollKey in this.ScrollKeys)
            {
                if (ScrollOffsets.ContainsKey(ScrollKey))
                {
                    Vector2 offset = new Vector2(ScrollOffsets[ScrollKey].X, ScrollOffsets[ScrollKey].Y);

                    offset.X = (int)Math.Round(offset.X);
                    offset.Y = (int)Math.Round(offset.Y);

                    pos += offset;
                }
            }

            if (Parent != null)
                pos += Parent.GlobalPos();

            // very sus about the consequences of this
            pos.X = (int)Math.Round(pos.X);
            pos.Y = (int)Math.Round(pos.Y);

            return pos;
        }

        public Vector2 PosNoScroll()
        {
            Vector2 pos = Position + AnimationOffset() + Offset();

            if (Parent != null)
                pos += Parent.PosNoScroll();

            // very sus about the consequences of this
            pos.X = (int)Math.Round(pos.X);
            pos.Y = (int)Math.Round(pos.Y);

            return pos;
        }
    }
}