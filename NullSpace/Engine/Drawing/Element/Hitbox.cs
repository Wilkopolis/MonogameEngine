namespace NullSpace
{
    public partial class NullSpace
    {
        public enum HitBoxType
        {
            Texture, Rect, Circle, Polygon, Compound
        }

        public abstract partial class Element
        {
            // for mouse over
            public HitBoxType HitBoxType = HitBoxType.Texture;

            // for circle hit boxes
            public float Radius = 0;
            // for irregular polygons
            public List<Vector2> Polygon = new List<Vector2>();

            public virtual bool IsMouseOver(Vector2 point)
            {
                // if this is turned off, do not check this
                if (this is not Screen && !MouseOverCheck)
                    return false;

                // if our screen is uninteractive, then do not check
                if (!IsVisible())
                    return false;

                // check if we are within the screen
                // if (this is not Screen && !this.GetScreen().IsMouseOver(point))
                //     return false;

                return MouseOverHitboxCheck(point);
            }

            public bool MouseOverHitboxCheck(Vector2 point)
            {
                switch (HitBoxType)
                {
                    case HitBoxType.Texture:

                        Vector2 pos = GlobalPos();

                        Vector2 p = new Vector2(pos.X, pos.Y);

                        Vector2 p1 = p;
                        Vector2 p2 = p + new Vector2(Width, 0);
                        Vector2 p3 = p + new Vector2(Width, Height);
                        Vector2 p4 = p + new Vector2(0, Height);

                        if (Rotation != 0)
                        {
                            if (RotationStyle == RotationStyle.Remote)
                            {
                                p1 = p;
                                p2 = Rotate(p, p + new Vector2(Width, 0), Rotation);
                                p3 = Rotate(p, p + new Vector2(Width, Height), Rotation);
                                p4 = Rotate(p, p + new Vector2(0, Height), Rotation);
                            }
                            else if (RotationStyle == RotationStyle.Fixed)
                            {
                                p1 = Rotate(p + Origin, p, Rotation);
                                p2 = Rotate(p + Origin, p + new Vector2(Width, 0), Rotation);
                                p3 = Rotate(p + Origin, p + new Vector2(Width, Height), Rotation);
                                p4 = Rotate(p + Origin, p + new Vector2(0, Height), Rotation);
                            }
                            else if (RotationStyle == RotationStyle.InPlace)
                            {
                                p1 = Rotate(p + Origin * Scale, p, Rotation);
                                p2 = Rotate(p + Origin * Scale, p + new Vector2(Width, 0), Rotation);
                                p3 = Rotate(p + Origin * Scale, p + new Vector2(Width, Height), Rotation);
                                p4 = Rotate(p + Origin * Scale, p + new Vector2(0, Height), Rotation);
                            }
                        }

                        double x1 = p1.X;
                        double x2 = p2.X;
                        double x3 = p3.X;
                        double x4 = p4.X;

                        double y1 = p1.Y;
                        double y2 = p2.Y;
                        double y3 = p3.Y;
                        double y4 = p4.Y;

                        double a1 = Math.Sqrt((x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2));
                        double a2 = Math.Sqrt((x2 - x3) * (x2 - x3) + (y2 - y3) * (y2 - y3));
                        double a3 = Math.Sqrt((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4));
                        double a4 = Math.Sqrt((x4 - x1) * (x4 - x1) + (y4 - y1) * (y4 - y1));

                        double b1 = Math.Sqrt((x1 - point.X) * (x1 - point.X) + (y1 - point.Y) * (y1 - point.Y));
                        double b2 = Math.Sqrt((x2 - point.X) * (x2 - point.X) + (y2 - point.Y) * (y2 - point.Y));
                        double b3 = Math.Sqrt((x3 - point.X) * (x3 - point.X) + (y3 - point.Y) * (y3 - point.Y));
                        double b4 = Math.Sqrt((x4 - point.X) * (x4 - point.X) + (y4 - point.Y) * (y4 - point.Y));

                        double u1 = (a1 + b1 + b2) / 2;
                        double u2 = (a2 + b2 + b3) / 2;
                        double u3 = (a3 + b3 + b4) / 2;
                        double u4 = (a4 + b4 + b1) / 2;

                        double A1 = Math.Sqrt(u1 * (u1 - a1) * (u1 - b1) * (u1 - b2));
                        double A2 = Math.Sqrt(u2 * (u2 - a2) * (u2 - b2) * (u2 - b3));
                        double A3 = Math.Sqrt(u3 * (u3 - a3) * (u3 - b3) * (u3 - b4));
                        double A4 = Math.Sqrt(u4 * (u4 - a4) * (u4 - b4) * (u4 - b1));

                        double difference = A1 + A2 + A3 + A4 - a1 * a2;
                        return difference < 1;

                    case HitBoxType.Circle:
                        
                        Vector2 center = GetCenter();
                        Vector2 dist = center - point;

                        return dist.Length() < Radius;

                    case HitBoxType.Polygon:

                        bool result = false;

                        List<Vector2> Poly = [.. Polygon];
                        for (int i = 0; i < Poly.Count; i++)
                            Poly[i] += this.GlobalPos();

                        int j = Poly.Count - 1;
                        for (int i = 0; i < Poly.Count; i++)
                        {
                            if (Poly[i].Y < point.Y && Poly[j].Y >= point.Y ||
                                Poly[j].Y < point.Y && Poly[i].Y >= point.Y)
                            {
                                if (Poly[i].X + (point.Y - Poly[i].Y) /
                                    (Poly[j].Y - Poly[i].Y) *
                                    (Poly[j].X - Poly[i].X) < point.X)
                                {
                                    result = !result;
                                }
                            }
                            j = i;
                        }

                        return result;

                    case HitBoxType.Compound:

                        if (this is CompoundElement combo)
                        {
                            foreach (Element child in combo.GetElements())
                            {
                                if (child.IsMouseOver(point))
                                    return true;
                            }
                        }

                        return false;
                }

                return false;
            }

            public bool HitBoxCheck(Vector2 point)
            {
                switch (HitBoxType)
                {
                    case HitBoxType.Texture:

                        Vector2 pos = GlobalPos();

                        Vector2 p = new Vector2(pos.X, pos.Y);

                        Vector2 p1 = p;
                        Vector2 p2 = p + new Vector2(Width, 0);
                        Vector2 p3 = p + new Vector2(Width, Height);
                        Vector2 p4 = p + new Vector2(0, Height);

                        if (Rotation != 0)
                        {
                            if (RotationStyle == RotationStyle.Remote)
                            {
                                p1 = p;
                                p2 = Rotate(p, p + new Vector2(Width, 0), Rotation);
                                p3 = Rotate(p, p + new Vector2(Width, Height), Rotation);
                                p4 = Rotate(p, p + new Vector2(0, Height), Rotation);
                            }
                            else if (RotationStyle == RotationStyle.Fixed)
                            {
                                p1 = Rotate(p + Origin, p, Rotation);
                                p2 = Rotate(p + Origin, p + new Vector2(Width, 0), Rotation);
                                p3 = Rotate(p + Origin, p + new Vector2(Width, Height), Rotation);
                                p4 = Rotate(p + Origin, p + new Vector2(0, Height), Rotation);
                            }
                            else if (RotationStyle == RotationStyle.InPlace)
                            {
                                p1 = Rotate(p + Origin * Scale, p, Rotation);
                                p2 = Rotate(p + Origin * Scale, p + new Vector2(Width, 0), Rotation);
                                p3 = Rotate(p + Origin * Scale, p + new Vector2(Width, Height), Rotation);
                                p4 = Rotate(p + Origin * Scale, p + new Vector2(0, Height), Rotation);
                            }
                        }

                        double x1 = p1.X;
                        double x2 = p2.X;
                        double x3 = p3.X;
                        double x4 = p4.X;

                        double y1 = p1.Y;
                        double y2 = p2.Y;
                        double y3 = p3.Y;
                        double y4 = p4.Y;

                        double a1 = Math.Sqrt((x1 - x2) * (x1 - x2) + (y1 - y2) * (y1 - y2));
                        double a2 = Math.Sqrt((x2 - x3) * (x2 - x3) + (y2 - y3) * (y2 - y3));
                        double a3 = Math.Sqrt((x3 - x4) * (x3 - x4) + (y3 - y4) * (y3 - y4));
                        double a4 = Math.Sqrt((x4 - x1) * (x4 - x1) + (y4 - y1) * (y4 - y1));

                        double b1 = Math.Sqrt((x1 - point.X) * (x1 - point.X) + (y1 - point.Y) * (y1 - point.Y));
                        double b2 = Math.Sqrt((x2 - point.X) * (x2 - point.X) + (y2 - point.Y) * (y2 - point.Y));
                        double b3 = Math.Sqrt((x3 - point.X) * (x3 - point.X) + (y3 - point.Y) * (y3 - point.Y));
                        double b4 = Math.Sqrt((x4 - point.X) * (x4 - point.X) + (y4 - point.Y) * (y4 - point.Y));

                        double u1 = (a1 + b1 + b2) / 2;
                        double u2 = (a2 + b2 + b3) / 2;
                        double u3 = (a3 + b3 + b4) / 2;
                        double u4 = (a4 + b4 + b1) / 2;

                        double A1 = Math.Sqrt(u1 * (u1 - a1) * (u1 - b1) * (u1 - b2));
                        double A2 = Math.Sqrt(u2 * (u2 - a2) * (u2 - b2) * (u2 - b3));
                        double A3 = Math.Sqrt(u3 * (u3 - a3) * (u3 - b3) * (u3 - b4));
                        double A4 = Math.Sqrt(u4 * (u4 - a4) * (u4 - b4) * (u4 - b1));

                        double difference = A1 + A2 + A3 + A4 - a1 * a2;
                        return difference < 1;

                    case HitBoxType.Circle:

                        Vector2 center = GetCenter();
                        Vector2 dist = center - point;

                        return dist.Length() < Radius;

                    case HitBoxType.Polygon:

                        bool result = false;
                        int j = Polygon.Count - 1;
                        for (int i = 0; i < Polygon.Count; i++)
                        {
                            if (Polygon[i].Y < point.Y && Polygon[j].Y >= point.Y ||
                                Polygon[j].Y < point.Y && Polygon[i].Y >= point.Y)
                            {
                                if (Polygon[i].X + (point.Y - Polygon[i].Y) /
                                    (Polygon[j].Y - Polygon[i].Y) *
                                    (Polygon[j].X - Polygon[i].X) < point.X)
                                {
                                    result = !result;
                                }
                            }
                            j = i;
                        }

                        return result;

                    case HitBoxType.Compound:

                        if (this is CompoundElement combo)
                        {
                            foreach (Element child in combo.GetElements())
                            {
                                if (child.HitBoxCheck(point))
                                    return true;
                            }
                        }

                        return false;
                }

                return false;
            }
        }
        
        public class HitBox : Element
        {
            public HitBox(int w, int h, float x, float y)
            {
                Width = w;
                Height = h;
                Position = new Vector2(x, y);
                HitBoxType = HitBoxType.Texture;
            }

            public HitBox(Vector2 p1, Vector2 p2, Vector2 p3, Vector2 p4)
            {
                Polygon = new List<Vector2> { p1, p2, p3, p4 };
                HitBoxType = HitBoxType.Polygon;
            }

            public override void Unload()
            {

            }

            public override void Resize()
            {

            }

            public override void Draw(bool whatever)
            {

            }

            public override bool IsMouseOver(Vector2 point)
            {
                // if this is turned off, do not check this
                if (!MouseOverCheck)
                    return false;

                return MouseOverHitboxCheck(point);
            }
        }
    }
}
