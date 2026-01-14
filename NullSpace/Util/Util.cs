using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.Serialization;

namespace NullSpace
{
    public static class Extensions
    {
        public static T Next<T>(this T src) where T : struct
        {
            if (!typeof(T).IsEnum) throw new ArgumentException(String.Format("Argument {0} is not an Enum", typeof(T).FullName));

            T[] Arr = (T[])Enum.GetValues(src.GetType());
            int j = Array.IndexOf(Arr, src) + 1;
            return Arr.Length == j ? Arr[0] : Arr[j];
        }

        public static T Prev<T>(this T src) where T : struct
        {
            if (!typeof(T).IsEnum) throw new ArgumentException(String.Format("Argument {0} is not an Enum", typeof(T).FullName));

            T[] Arr = (T[])Enum.GetValues(src.GetType());
            int j = Array.IndexOf(Arr, src) - 1;
            return j == -1 ? Arr[Arr.Length - 1] : Arr[j];
        }
    }

    public static class Util
    {
        public static string ToXML<T>(this T obj)
        {
            // Remove Declaration  
            var settings = new XmlWriterSettings
            {
                Indent = true,
                OmitXmlDeclaration = true
            };

            // Remove Namespace  
            var ns = new XmlSerializerNamespaces(new[] { XmlQualifiedName.Empty });

            using (var stream = new StringWriter())
            using (var writer = XmlWriter.Create(stream, settings))
            {
                var serializer = new XmlSerializer(typeof(T));
                serializer.Serialize(writer, obj, ns);
                return stream.ToString();
            }
        }
    }

    public partial class NullSpace
    {
        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        static extern bool EnumDisplaySettings(string deviceName, int modeNum, ref DEVMODE devMode);

        [DllImport("user32.dll")]
        static extern bool EnumDisplayDevices(string lpDevice, uint iDevNum, ref DISPLAY_DEVICE lpDisplayDevice, uint dwFlags);
        [Flags()]
        public enum DisplayDeviceStateFlags : int
        {
            /// <summary>The device is part of the desktop.</summary>
            AttachedToDesktop = 0x1,
            MultiDriver = 0x2,
            /// <summary>The device is part of the desktop.</summary>
            PrimaryDevice = 0x4,
            /// <summary>Represents a pseudo device used to mirror application drawing for remoting or other purposes.</summary>
            MirroringDriver = 0x8,
            /// <summary>The device is VGA compatible.</summary>
            VGACompatible = 0x10,
            /// <summary>The device is removable; it cannot be the primary display.</summary>
            Removable = 0x20,
            /// <summary>The device has more display modes than its output devices support.</summary>
            ModesPruned = 0x8000000,
            Remote = 0x4000000,
            Disconnect = 0x2000000
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
        public struct DISPLAY_DEVICE
        {
            [MarshalAs(UnmanagedType.U4)]
            public int cb;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string DeviceName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceString;
            [MarshalAs(UnmanagedType.U4)]
            public DisplayDeviceStateFlags StateFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceID;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string DeviceKey;
        }

        [StructLayout(LayoutKind.Sequential)]
        struct DEVMODE
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 0x20)]
            public string dmDeviceName;
            public short dmSpecVersion;
            public short dmDriverVersion;
            public short dmSize;
            public short dmDriverExtra;
            public int dmFields;
            public int dmPositionX;
            public int dmPositionY;
            public int dmDisplayOrientation;
            public int dmDisplayFixedOutput;
            public short dmColor;
            public short dmDuplex;
            public short dmYResolution;
            public short dmTTOption;
            public short dmCollate;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 0x20)]
            public string dmFormName;
            public short dmLogPixels;
            public int dmBitsPerPel;
            public int dmPelsWidth;
            public int dmPelsHeight;
            public int dmDisplayFlags;
            public int dmDisplayFrequency;
            public int dmICMMethod;
            public int dmICMIntent;
            public int dmMediaType;
            public int dmDitherType;
            public int dmReserved1;
            public int dmReserved2;
            public int dmPanningWidth;
            public int dmPanningHeight;
        }


        public static void Oops()
        {
            LOG("oops");
        }

        [TypeConverter(typeof(Vector2ITypeConverter))]
        public class Vector2I
        {
            public int X;
            public int Y;

            public Vector2I(int x, int y)
            {
                this.X = x; this.Y = y;
            }

            public override string ToString()
            {
                return "(" + this.X + "," + this.Y + ")";
            }

            public override int GetHashCode()
            {
                return (X, Y).GetHashCode();
            }

            public static float Distance(Vector2I a, Vector2I b)
            {
                return (float)Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
            }

            public static Vector2I operator +(Vector2I a, Vector2I b) => new Vector2I(a.X + b.X, a.Y + b.Y);
            public static Vector2I operator -(Vector2I a, Vector2I b) => new Vector2I(a.X - b.X, a.Y - b.Y);
            public static bool operator ==(Vector2I a, Vector2I b) 
            {
                if (a is null && b is null) return true;
                else if (a is null || b is null) return false;
                else return a.X == b.X && a.Y == b.Y;
            }

            public static bool operator !=(Vector2I a, Vector2I b)
            {
                return !(a == b);
            }

            public override bool Equals(object obj)
            {
                if (obj is Vector2I other)
                {
                    return this == other;
                }
                return false;
            }
        }

        public class Vector2ITypeConverter : TypeConverter
        {
            public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
            {
                return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
            }

            public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
            {
                if (value is string s)
                {
                    s = s.Trim(' ', '(', ')');
                    var parts = s.Split(',');
                    if (parts.Length != 2)
                        throw new ArgumentException($"Invalid Vector2I string: {s}");
                    int x = int.Parse(parts[0]);
                    int y = int.Parse(parts[1]);
                    return new Vector2I(x, y);
                }

                return base.ConvertFrom(context, culture, value);
            }

            public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
            {
                return destinationType == typeof(string) || base.CanConvertTo(context, destinationType);
            }

            public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
            {
                if (destinationType == typeof(string) && value is Vector2I v)
                {
                    return $"({v.X},{v.Y})";
                }
                return base.ConvertTo(context, culture, value, destinationType);
            }
        }

        public class ElementDictionary<TKey, TValue> : IDictionary<TKey, TValue>
        {
            public Screen ParentScreen;
            protected IDictionary<TKey, TValue> wrappedDictionary;

            public ElementDictionary(Screen parent)
            {
                this.ParentScreen = parent;
                wrappedDictionary = new Dictionary<TKey, TValue>();
            }

            public ElementDictionary(int capacity)
            {
                wrappedDictionary = new Dictionary<TKey, TValue>(capacity);
            }

            public ElementDictionary(IEqualityComparer<TKey> comparer)
            {
                wrappedDictionary = new Dictionary<TKey, TValue>(comparer);
            }

            public ElementDictionary(int capacity, IEqualityComparer<TKey> comparer)
            {
                wrappedDictionary = new Dictionary<TKey, TValue>(capacity, comparer);
            }

            public ElementDictionary(IDictionary<TKey, TValue> dictionary)
            {
                wrappedDictionary = new Dictionary<TKey, TValue>(dictionary);
            }

            public ElementDictionary(IDictionary<TKey, TValue> dictionary, IEqualityComparer<TKey> comparer)
            {
                wrappedDictionary = new Dictionary<TKey, TValue>(dictionary, comparer);
            }

            public virtual void Add(TKey key, TValue value)
            {
                if (this.ContainsKey(key) && key is string stringKey)
                    this.ParentScreen.Remove(stringKey);

                if (value is Element element)
                    element.Parent = this.ParentScreen;
                
                wrappedDictionary.Add(key, value);
                    
                this.OnAdd(value);
            }

            public virtual bool ContainsKey(TKey key)
            {
                return wrappedDictionary.ContainsKey(key);
            }

            public virtual bool ContainsValue(TValue value)
            {
                return wrappedDictionary.Values.Contains(value);
            }

            public virtual ICollection<TKey> Keys
            {
                get
                {
                    return wrappedDictionary.Keys;
                }
            }

            public virtual bool Remove(TKey key)
            {
                if (key == null)
                    return false;

                return wrappedDictionary.Remove(key);
            }

            public virtual bool TryGetValue(TKey key, out TValue value)
            {
                return wrappedDictionary.TryGetValue(key, out value);
            }

            public virtual ICollection<TValue> Values
            {
                get
                {
                    return wrappedDictionary.Values;
                }
            }

            public virtual TValue this[TKey key]
            {
                get
                {
                    return wrappedDictionary[key];
                }
                set
                {
                    if (this.ContainsKey(key) && key is string stringKey)
                        this.ParentScreen.Remove(stringKey);

                    if (value is Element element)
                        element.Parent = this.ParentScreen;
                    
                    wrappedDictionary[key] = value;
                    
                    this.OnAdd(value);
                }
            }

            public virtual void Add(KeyValuePair<TKey, TValue> item)
            {
                wrappedDictionary.Add(item);
            }

            public virtual void OnAdd(TValue value)
            {
                if (value is Element element)
                {
                    List<Animation> prepdAnimations = element.GetPreppedAnimations();
                    foreach (Animation animation in prepdAnimations)
                    {
                        string key = animation.Key;
                        if (key == null || key == "")
                            key = "PrepedAnim" + Hash++;

                        ParentScreen.Animations[key] = animation;
                    }
                }
            }

            public virtual void Clear()
            {
                wrappedDictionary.Clear();
            }

            public virtual bool Contains(KeyValuePair<TKey, TValue> item)
            {
                return wrappedDictionary.Contains(item);
            }

            public virtual void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
            {
                wrappedDictionary.CopyTo(array, arrayIndex);
            }

            public virtual int Count
            {
                get
                {
                    return wrappedDictionary.Count;
                }
            }

            public virtual bool IsReadOnly
            {
                get { return wrappedDictionary.IsReadOnly; }
            }

            public virtual bool Remove(KeyValuePair<TKey, TValue> item)
            {
                return wrappedDictionary.Remove(item);
            }

            public virtual IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
            {
                return wrappedDictionary.GetEnumerator();
            }

            IEnumerator IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }
        }
        public static void LOG(string message)
        {
            Debug.WriteLine(DateTime.Now.ToString("MM/dd/yyyy HH:mm:ss:fff") + ": " + message);
        }

        // public static Animation SetTimeout(Action a, int millis, string keyBase = "")
        // {
        //     string key = keyBase;
        //     if (keyBase == "")
        //         key = "t" + Hash++;
        //
        //     Animation timeBuffer = new TimeBuffer(millis, a);
        //     timeBuffer.Id = AnimationId++;
        //     timeBuffer.CombatUpdate = true;
        //     timeBuffer.Key = key;
        //     Animations[timeBuffer.Key] = timeBuffer;
        //     return timeBuffer;
        // }

        public static string GetNumeralFromInt(int number)
        {
            string result = "";
            List<int> num = new List<int> { 1, 4, 5, 9, 10, 40, 50, 90, 100, 400, 500, 900, 1000 };
            List<string> sym = new List<string> { "I", "IV", "V", "IX", "X", "XL", "L", "XC", "C", "CD", "D", "CM", "M" };
            int i = 12;
            while (number > 0)
            {
                int div = number / num[i];
                number = number % num[i];
                while (div-- > 0)
                {
                    result += sym[i];
                }
                i--;
            }
            return result;
        }

        public static string IntToWord(int number)
        {
            if (number == 0)
                return "zero";

            if (number < 0)
                return "minus " + IntToWord(Math.Abs(number));

            string words = "";

            if (number / 1000000 > 0)
            {
                words += IntToWord(number / 1000000) + " million ";
                number %= 1000000;
            }

            if (number / 1000 > 0)
            {
                words += IntToWord(number / 1000) + " thousand ";
                number %= 1000;
            }

            if (number / 100 > 0)
            {
                words += IntToWord(number / 100) + " hundred ";
                number %= 100;
            }

            if (number > 0)
            {
                if (words != "")
                    words += "and ";

                var unitsMap = new[] { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
                var tensMap = new[] { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

                if (number < 20)
                    words += unitsMap[number];
                else
                {
                    words += tensMap[number / 10];
                    if (number % 10 > 0)
                        words += "-" + unitsMap[number % 10];
                }
            }

            return words;
        }

        public static Object PickWeighted(List<Option> options, DTRandom random)
        {
            double sum = 0;
            for (int i = options.Count - 1; i >= 0; i--)
            {
                sum += options[i].Weight;
            }

            double seed = random.NextDouble() * sum;

            double step = 0;
            for (int i = options.Count - 1; i >= 0; i--)
            {
                step += options[i].Weight;
                if (seed < step)
                    return options[i].Choice;
            }
            return null;
        }

        public static Object PopWeighted(List<Option> options, DTRandom random)
        {
            double sum = 0;
            for (int i = options.Count - 1; i >= 0; i--)
            {
                sum += options[i].Weight;
            }

            double seed = random.NextDouble() * sum;

            double step = 0;
            Option result = null;
            for (int i = options.Count - 1; i >= 0; i--)
            {
                step += options[i].Weight;
                if (seed < step)
                {
                    result = options[i];
                    break;
                }
            }

            if (result != null)
            {
                options.Remove(result);
                return result.Choice;
            }

            return null;
        }

        public static List<Object> PickWeightedAmount(List<Option> options, int amount, DTRandom random)
        {
            List<Object> results = new List<Object>();

            for (int j = 0; j < amount; j++)
            {
                double sum = 0;
                for (int i = options.Count - 1; i >= 0; i--)
                    sum += options[i].Weight;

                double seed = random.NextDouble() * sum;

                double step = 0;
                for (int i = options.Count - 1; i >= 0; i--)
                {
                    step += options[i].Weight;
                    if (seed < step)
                    {
                        results.Add(options[i].Choice);
                        options.RemoveAt(i);
                        break;
                    }
                }
            }

            return results;
        }

        public static Vector2 Rotate(Vector2 origin, Vector2 input, double radians)
        {
            Vector2 point = input - origin;
            double dx = point.X * Math.Cos(radians) - point.Y * Math.Sin(radians);
            double dy = point.X * Math.Sin(radians) + point.Y * Math.Cos(radians);
            return new Vector2(origin.X + (float)dx, origin.Y + (float)dy);
        }

        public static IList<T> Shuffle<T>(IList<T> list, DTRandom random)
        {
            int n = list.Count;
            while (n >= 1)
            {
                n--;
                int k = random.Next(n + 1);
                T value = list[k];
                list[k] = list[n];
                list[n] = value;
            }

            return list;
        }

        public static T PeekRandom<T>(IList<T> list, DTRandom random)
        {
            if (list.Count == 0)
                return default(T);

            int index = random.Next(list.Count);

            T result = list[index];

            return result;
        }

        public static T PopRandom<T>(IList<T> list, DTRandom random)
        {
            if (list.Count == 0)
                return default(T);

            int index = random.Next(list.Count);

            T result = list[index];
            list.RemoveAt(index);

            return result;
        }

        public static int GetCost(float input)
        {
            float amount = input;

            return (int)Math.Max(1, Math.Round(amount));
        }

        public static float pDistance(Vector2 lineStart, Vector2 lineEnd, Vector2 point) 
        {
            float A = point.X - lineStart.X;
            float B = point.Y - lineStart.Y;
            float C = lineEnd.X - lineStart.X;
            float D = lineEnd.Y - lineStart.Y;

            float dot = A * C + B * D;
            float len_sq = C * C + D * D;
            float param = -1;

            if (len_sq != 0) //in case of 0 length line
                param = dot / len_sq;

            float xx, yy;

            if (param < 0) 
            {
                xx = lineStart.X;
                yy = lineStart.Y;
            } 
            else if (param > 1) 
            {
                xx = lineEnd.X;
                yy = lineEnd.Y;
            }
            else 
            {
                xx = lineStart.X + param * C;
                yy = lineStart.Y + param * D;
            }

            var dx = point.X - xx;
            var dy = point.Y - yy;
            
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
        
        float sign(Vector2 p1, Vector2 p2, Vector2 p3)
        {
            return (p1.X - p3.X) * (p2.Y - p3.Y) - (p2.X - p3.X) * (p1.Y - p3.Y);
        }

        bool PointInTriangle(Vector2 pt, Vector2 v1, Vector2 v2, Vector2 v3)
        {
            float d1, d2, d3;
            bool has_neg, has_pos;

            d1 = sign(pt, v1, v2);
            d2 = sign(pt, v2, v3);
            d3 = sign(pt, v3, v1);

            has_neg = d1 < 0 || d2 < 0 || d3 < 0;
            has_pos = d1 > 0 || d2 > 0 || d3 > 0;

            return !(has_neg && has_pos);
        }
    }

    public class Option
    {
        public double Weight;
        public Object Choice;
    }
}
