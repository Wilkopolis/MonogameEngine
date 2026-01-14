namespace NullSpace;

public partial class NullSpace
{
    // !!
    //      Need offsets because Vector2.X += 2 will NOT work with Vector2 because it is a struct
    // !!
    
    public static Dictionary<string, Offset> ScrollOffsets = new Dictionary<string, Offset>
    {
        { "zone_shake", Offset.Zero }
    };
    public class Offset
    {
        public float X;
        public float Y;
        
        public static Offset Zero => new Offset { X = 0, Y = 0 };

        public Offset()
        {

        }

        public Offset(float x, float y)
        {
            X = x;
            Y = y;
        }
        public Offset(Vector2 vector)
        {
            X = vector.X;
            Y = vector.Y;
        }

        public static Offset operator +(Offset a, Offset b) => new Offset(a.X + b.X, a.Y + b.Y);
        public static Offset operator -(Offset a, Offset b) => new Offset(a.X - b.X, a.Y - b.Y);
        public static Vector2 operator +(Offset a, Vector2 b) => new Vector2(a.X + b.X, a.Y + b.Y);
        public static Vector2 operator -(Offset a, Vector2 b) => new Vector2(a.X - b.X, a.Y - b.Y);
        public static Vector2 operator +(Vector2 a, Offset b) => new Vector2(a.X + b.X, a.Y + b.Y);
        public static Vector2 operator -(Vector2 a, Offset b) => new Vector2(a.X - b.X, a.Y - b.Y);
    }
}