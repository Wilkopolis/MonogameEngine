namespace NullSpace
{
    public partial class NullSpace
    {
        public static Color Hex(string hexCode)
        {
            if (hexCode.Contains("#"))
                hexCode = hexCode.Replace("#", "");

            int RGBint = Convert.ToInt32(hexCode, 16);
            byte Red = (byte)((RGBint >> 16) & 255);
            byte Green = (byte)((RGBint >> 8) & 255);
            byte Blue = (byte)(RGBint & 255);

            return new Color(Red, Green, Blue);
        }
        
        public static Color Col(int r, int g, int b)
        {
            return new Color(r / 255f, g / 255f, b / 255f);
        }
        
        public static class COLORS
        {
            public static Color blank = new Color(0,0,0,0);
            // ui
            public static Color text_bright_1 = new Color(244 / 255f, 244 / 255f, 244 / 255f);
            public static Color text_bright_2 = new Color(.7f, .7f, .7f);
            public static Color text_bright_3 = new Color(171 / 255f, 171 / 255f, 171 / 255f);
            public static Color text_bright_4 = new Color(.8f, .8f, .8f);
            public static Color text_med_1 = new Color(150 / 255f, 150 / 255f, 150 / 255f);
            public static Color text_med_2 = new Color(100 / 255f, 100 / 255f, 100 / 255f);
            public static Color text_dark_ui_1 = new Color(.2f, .2f, .2f);
            public static Color text_strength = new Color(214 / 255f, 64 / 255f, 44 / 255f);
            public static Color text_int = new Color(.5f, .5f, .8f);
            public static Color text_combo = new Color(.7f, .4f, .7f);
            public static Color text_reap = new Color(200 / 255f, 112 / 255f, 44 / 255f);
            public static Color text_hp = new Color(161 / 255f, 154 / 255f, 41 / 255f);
            public static Color text_spd = new Color(86 / 255f, 177 / 255f, 58 / 255f);
            public static Color text_def = new Color(.5f, .5f, .5f);
            public static Color ui_faded_purple = new Color(59 / 255f, 54 / 255f, 68 / 255f);
            public static Color text_green = new Color(54 / 255f, 200 / 255f, 60 / 255f);
            public static Color text_orange = new Color(247 / 255f, 76 / 255f, 39 / 255f);
            public static Color text_dark_orange = new Color(74 / 255f, 28 / 255f, 8 / 255f);
            // rarity
            // mods
            public static Color Device = new Color(235 / 255f, 134 / 255f, 32 / 255f);
            public static Color Lunar = new Color(255 / 255f, 251 / 255f, 238 / 255f);
            public static Color Terra = new Color(28 / 255f, 147 / 255f, 39 / 255f);
            public static Color Flesh = new Color(219 / 255f, 65 / 255f, 45 / 255f);
            public static Color Illusion = new Color(147 / 255f, 28 / 255f, 146 / 255f);
            public static Color Ritual = new Color(247 / 255f, 180 / 255f, 56 / 255f);
            // heros
            public static Color Hero1 = new Color(170 / 255f, 70 / 255f, 164 / 255f);
            public static Color Hero2 = new Color(75 / 255f, 72 / 255f, 210 / 255f);
            public static Color Hero3 = new Color(69 / 255f, 182 / 255f, 73 / 255f);
            public static Color Hero4 = new Color(186 / 255f, 181 / 255f, 50 / 255f);
            // zap colors
            public static Color Zap = new Color(.85f, .84f, .4f, 1f); 
            public static Color ChainZap = new Color(.85f, .84f, .9f, 1f);
            public static Color Void = new Color(180 / 255f, 60 / 255f, 210 / 255f, 1f);
            public static Color Light = new Color(255 / 255f, 251 / 255f, 238 / 255f);
            public static Color Lazer = new Color(.9f, .2f, .1f);

            public static Color GetColor(string name)
            {
                Type type = typeof(COLORS); // MyClass is static class with static properties
                foreach (var p in type.GetFields())
                {
                    if (p.Name == name)
                        return (Color)p.GetValue(null);
                }

                return text_bright_1;
            }
        }
    }
}
