using System.Reflection;
using Microsoft.Xna.Framework.Graphics;

namespace NullSpace
{
    public partial class NullSpace
    {
        public class ParagraphParams
        {
            // maximum with before we make a new line
            public float MaxWidth = 99f;
            // how much we want to indent the first line
            public float InitialIndent = 0;
            // whether we want to render out the paragraph into a flat texture
            public bool Flatten = false;
            // to center each line of text
            public bool CenterJustified = false;
            // texture blendstate for the flat texture, Alphablend is bolder, NonPremux is thinner
            public BlendState TextureBlendState = BlendState.AlphaBlend;
            // texture blendstate for the words in the flat texture, Alphablend is bolder, NonPremux is thinner
            public BlendState WordBlendState = BlendState.AlphaBlend;
            // if the text should have a drop shadow
            public bool Shadow = false;
            public float ShadowBlur = 3.0f;
            public float ShadowAlpha = 1.0f;
            public float ShadowRadius = 1.0f;
            public Color ShadowColor = Color.Black;
            public Vector2 ShadowOffset = Vector2.Zero;
            public BlendState ShadowBlendState = BlendState.AlphaBlend;
            // porting over feature used in action descriptions
            public bool Lighten = false;
            // how spaced apart the lines should be
            public int LineHeight = 0;
            // how spaces apart the words should be
            public int SpaceWidth = 0;
            // default text rendering method (spritefont or sdffont)
            public Font DefaultFont;
            public Color DefaultColor = COLORS.text_bright_1;
        }

        public class Word
        {
            public string Text;
            // parsed markup data
            public Font Font;
            public int FontSize;
            public Color TextColor = COLORS.text_bright_1;
            public Vector2 Offset = Vector2.Zero;
            public int StrokeSize;
            public Color StrokeColor;
            public bool AuricEffect;
            public Color AuricColor;
            // for a drop shadow behind the text
            public bool BackSplash;
            public float BackSplashAlpha = 1.0f;
            public Color BackSplashColor = Color.Black;
            public int BackSplashRadius;
            // if the text should have a drop shadow
            public bool Shadow;
            public float ShadowBlur = 3.0f;
            public float ShadowAlpha = 1.0f;
            public float ShadowRadius = 1.0f;
            public Color ShadowColor = Color.Black;
            public Vector2 ShadowOffset = Vector2.Zero;
            public BlendState ShadowBlendState = BlendState.AlphaBlend;
            // should this be a linebreak instead
            public bool LineBreak;
        }

        public static CompoundElement CreateParagraph(string text, ParagraphParams parameters)
        {
            CompoundElement paragraph = new CompoundElement();

            //  .=============================.
            //  | Breakdown text into "words" |
            //  `============================='

            // remove leading/trailing whitesprite
            text = text.Trim();

            if (text.Length == 0)
                return paragraph;

            // "This is an example[x=1 y=2 Font=Arial,16 color=127r80g80b] of a string with markup"

            // break the above string into words, text + markup sections
            List<string> textEntries = new List<string>();
            int indx = 0;
            bool inMarkup = false;
            string currentEntry = "";
            while (indx < text.Length)
            {
                char currentChar = text[indx++];
                if ((inMarkup || currentChar != ' ') && currentChar != '¶')
                    currentEntry += currentChar;

                if (currentChar == '[')
                    inMarkup = true;
                else if (currentChar == ']')
                {
                    inMarkup = false;
                    textEntries.Add(currentEntry);
                    currentEntry = "";
                }
                else if (currentChar == '¶')
                {
                    if (currentEntry != "")
                        textEntries.Add(currentEntry);
                    textEntries.Add("¶");
                    currentEntry = "";
                }
                else if ((currentChar == ' ' && !inMarkup))
                {
                    if (currentEntry != "")
                        textEntries.Add(currentEntry);
                    // add a space entry
                    textEntries.Add(" ");
                    currentEntry = "";
                }
                // end of string
                else if (indx >= text.Length)
                {
                    textEntries.Add(currentEntry);
                }
            }

            // parse the text entry markup so we know how to draw it
            List<Word> words = new List<Word>();
            foreach (string entry in textEntries)
            {
                Word wordEntry = new Word();

                wordEntry.Font = parameters.DefaultFont.Clone();
                wordEntry.TextColor = parameters.DefaultColor;
                wordEntry.FontSize = parameters.DefaultFont.FontSize;

                if (entry == "")
                {
                    Oops();
                    continue;
                }

                if (entry == "¶")
                {
                    wordEntry.LineBreak = true;
                    words.Add(wordEntry);
                    continue;
                }

                if (!entry.Contains('['))
                {
                    wordEntry.Text = entry;
                    words.Add(wordEntry);
                    continue;
                }

                // parse the raw text entries into words with parsed mark up
                string rawText = entry.Substring(0, entry.IndexOf('['));
                string markupText = entry.Substring(entry.IndexOf('['));
                markupText = markupText.Replace("[", "");
                markupText = markupText.Replace("]", "");

                // in case I want to use brackets
                rawText = rawText.Replace("<", "[");
                rawText = rawText.Replace(">", "]");

                wordEntry.Text = rawText;

                // if there is any markup, parse the attributes
                string[] marks = markupText.Split(' ');
                foreach (string mark in marks)
                {
                    string[] attribute = mark.Split('=');
                    string command = attribute[0];
                    string commandParams = attribute[1];

                    //  .=========.
                    //  | Mark Up |
                    //  `========='

                    switch (command)
                    {
                        case "font":
                            // font=Arial,16
                            //    p1 - SDFFont name
                            //    p2 - font size
                            if (commandParams.Contains(','))
                            {
                                string[] parsed = commandParams.Split(",");
                                wordEntry.Font.SpriteFont = null;
                                Type fontType = typeof(SDFFonts);
                                FieldInfo fieldInfo = fontType.GetField(parsed[0]);
                                if (fieldInfo != null)
                                    wordEntry.Font = (SDFFont)fieldInfo.GetValue(null);
                                wordEntry.FontSize = Convert.ToInt32(parsed[1]);
                            }
                            // font=Arial16
                            //    p1 - spritefont name
                            else
                            {
                                wordEntry.Font = null;
                                Type fontType = typeof(Spritefonts);
                                FieldInfo fieldInfo = fontType.GetField(commandParams);
                                if (fieldInfo != null)
                                    wordEntry.Font = (DTSpriteFont)fieldInfo.GetValue(null);
                            }
                            break;

                        // x=2, y=1.6
                        //    p1 - pixel offset
                        case "x":
                            wordEntry.Offset.X = (float)Convert.ToDouble(commandParams);
                            break;

                        // x=2, y=1.6
                        //    p1 - pixel offset
                        case "y":
                            wordEntry.Offset.Y = (float)Convert.ToDouble(commandParams);
                            break;

                        case "color":
                            // color=Colors.text_med2
                            //    p1 - color
                            if (commandParams.StartsWith("Colors"))
                            {
                                string[] parsed = commandParams.Split(".");
                                Type fontType = typeof(COLORS);
                                FieldInfo fieldInfo = fontType.GetField(parsed[1]);
                                if (fieldInfo != null)
                                    wordEntry.TextColor = (Color)fieldInfo.GetValue(null);
                            }
                            // color=Color.Red
                            //    p1 - color
                            else if (commandParams.StartsWith("Color"))
                            {
                                string[] parsed = commandParams.Split(".");
                                Type fontType = typeof(Color);
                                PropertyInfo property = fontType.GetProperty(parsed[1]);
                                if (property != null)
                                    wordEntry.TextColor = (Color)property.GetValue(null);
                            }
                            // color=r123g80b0
                            //    p1 - color
                            else if (commandParams.StartsWith("r"))
                            {
                                int r = 0; int g = 0; int b = 0;
                                string[] parsed = commandParams.Split('g');
                                string[] parsed2 = parsed[1].Split('b');
                                r = Convert.ToInt32(parsed[0].Substring(1));
                                g = Convert.ToInt32(parsed2[0]);
                                b = Convert.ToInt32(parsed2[1]);
                                wordEntry.TextColor = new Color(r / 255f, g / 255f, b / 255f);
                            }
                            break;

                        // stroke=2,r123g80b0
                        //    p1 - stroke size
                        //    p2 - color
                        case "stroke":
                            if (commandParams.Contains(','))
                            {
                                string[] parsed = commandParams.Split(",");
                                wordEntry.StrokeSize = Convert.ToInt32(parsed[0]);

                                string colorCode = parsed[1];
                                int r = 0; int g = 0; int b = 0;
                                string[] parsed2 = colorCode.Split('g');
                                string[] parsed3 = parsed2[1].Split('b');
                                r = Convert.ToInt32(parsed2[0].Substring(1));
                                g = Convert.ToInt32(parsed3[0]);
                                b = Convert.ToInt32(parsed3[1]);
                                wordEntry.StrokeColor = new Color(r / 255f, g / 255f, b / 255f);
                            }
                            break;

                        // backsplash=r123g80b0,255,0
                        //    p1 - color
                        //    p2 - alpha / 255
                        //    p3 - additional radius
                        case "backsplash":
                            if (commandParams.Contains(','))
                            {
                                string[] parsed = commandParams.Split(",");

                                wordEntry.BackSplash = true;
                                wordEntry.BackSplashAlpha = Convert.ToInt32(parsed[1]) / 255f;
                                wordEntry.BackSplashRadius = Convert.ToInt32(parsed[2]);

                                string colorCode = parsed[0];
                                int r = 0; int g = 0; int b = 0;
                                string[] parsed2 = colorCode.Split('g');
                                string[] parsed3 = parsed2[1].Split('b');
                                r = Convert.ToInt32(parsed2[0].Substring(1));
                                g = Convert.ToInt32(parsed3[0]);
                                b = Convert.ToInt32(parsed3[1]);
                                wordEntry.StrokeColor = new Color(r / 255f, g / 255f, b / 255f);
                            }
                            break;

                        // shadow=r123g80b0,255,3,1,0,0
                        //    p1 - color
                        //    p2 - alpha / 255
                        //    p3 - blur
                        //    p4 - radius
                        //    p5 - x offset
                        //    p6 - y offset
                        case "shadow":
                            if (commandParams.Contains(','))
                            {
                                string[] parsed = commandParams.Split(",");

                                wordEntry.Shadow = true;

                                string colorCode = parsed[0];
                                int r = 0; int g = 0; int b = 0;
                                string[] parsed2 = colorCode.Split('g');
                                string[] parsed3 = parsed2[1].Split('b');
                                r = Convert.ToInt32(parsed2[0].Substring(1));
                                g = Convert.ToInt32(parsed3[0]);
                                b = Convert.ToInt32(parsed3[1]);
                                wordEntry.ShadowColor = new Color(r / 255f, g / 255f, b / 255f);

                                wordEntry.ShadowAlpha = Convert.ToInt32(parsed[1]) / 255f;
                                wordEntry.ShadowBlur = Convert.ToInt32(parsed[2]);
                                wordEntry.ShadowRadius = Convert.ToInt32(parsed[3]);
                                wordEntry.ShadowOffset = new Vector2(Convert.ToInt32(parsed[4]), Convert.ToInt32(parsed[5]));
                            }
                            break;

                        // auric=1
                        //    animated text effect
                        case "auric":
                            wordEntry.AuricEffect = true;
                            wordEntry.AuricColor = Color.White;
                            if (commandParams.Contains(','))
                            {
                                string[] parsed = commandParams.Split(",");
                                
                                // this is busted we know that for a fact
                                wordEntry.Shadow = true;

                                string colorCode = parsed[1];
                                int r = 0; int g = 0; int b = 0;
                                string[] parsed2 = colorCode.Split('g');
                                string[] parsed3 = parsed2[1].Split('b');
                                r = Convert.ToInt32(parsed2[0].Substring(1));
                                g = Convert.ToInt32(parsed3[0]);
                                b = Convert.ToInt32(parsed3[1]);
                                wordEntry.AuricColor = new Color(r / 255f, g / 255f, b / 255f);
                            }
                            break;
                    }
                }

                // always use white to render auric effect
                if (wordEntry.AuricEffect)
                    wordEntry.TextColor = wordEntry.AuricColor;

                words.Add(wordEntry);
            }

            // text cursor
            Vector2 cursor = Vector2.Zero;

            // initial indent
            cursor.X += parameters.InitialIndent;

            // for height calcs later if all text
            int lineCount = 1;
            // for centering
            List<List<Element>> lines = [[]];

            // figure lineheight
            int lineHeight = parameters.LineHeight;
            if (lineHeight == 0)
                lineHeight = parameters.DefaultFont.GetHeight();

            // figure spacewidth
            float spaceWidth = parameters.SpaceWidth;
            if (spaceWidth == 0)
                spaceWidth = parameters.DefaultFont.GetSpaceWidth();

            foreach (Word word in words)
            {
                if (word.LineBreak)
                {
                    cursor.Y += lineHeight;
                    cursor.X = 0;

                    lineCount++;
                    lines.Add([]);
                    continue;
                }

                // special space logic
                if (word.Text == " ")
                {
                    if (cursor.X + spaceWidth > parameters.MaxWidth)
                    {
                        cursor.Y += lineHeight;
                        cursor.X = 0;

                        lineCount++;
                        lines.Add([]);
                    }
                    else
                    {
                        cursor.X += spaceWidth;
                    }
                    continue;
                }

                // make text based on attributes
                Element element;
                if (word.Font is DTSpriteFont)
                    element = new Text(word.Text, (DTSpriteFont)word.Font, word.TextColor);
                else
                    element = new Text(word.Text, (SDFFont)word.Font, word.FontSize, word.TextColor);

                if (word.Font != parameters.DefaultFont)
                    element.IgnoreVerticalSizing = true;

                if (element is Text)
                    element.Height = lineHeight;
                
                element.Color = word.TextColor;

                // use this instead of post effect text dimensions
                Vector2 textDimensions = new Vector2(element.Width, element.Height);

                // add any offset for that word
                element.Position = cursor + word.Offset;

                // move cursor
                if (element.Right() > parameters.MaxWidth)
                {
                    cursor.Y += lineHeight;
                    cursor.X = 0;

                    // move this word to the next line
                    element.Position = cursor + word.Offset;

                    cursor.X = element.Right();

                    lineCount++;
                    lines.Add([]);
                }
                else
                {
                    cursor.X += textDimensions.X;
                }

                if (word.BackSplash)
                {
                    Element backSplash = MakeShadowBox(element.Width + 10, element.Height + 6, word.BackSplashColor.R / 255f, word.BackSplashColor.G / 255f, word.BackSplashColor.B / 255f);
                    backSplash.Alpha = word.BackSplashAlpha;
                    backSplash.IgnoreDuringSizing = true;
                    backSplash.Center(element.GetCenter());
                    paragraph.Add(backSplash);
                }

                if (word.Shadow)
                {
                    Element individualShadow = MakeDropShadow(element, word.ShadowRadius, word.ShadowBlur, word.ShadowColor);
                    individualShadow.Alpha = word.ShadowAlpha;
                    individualShadow.BlendState = word.ShadowBlendState;
                    individualShadow.Position += word.ShadowOffset;
                    paragraph.Add(individualShadow);
                }

                if (word.AuricEffect)
                {
                    // do this for shadows
                    element.Visible = false;
                    paragraph.Add(element);
                    // make the fancy text
                    element = MakeAuricText((Text)element);

                    if (word.StrokeSize > 0)
                    {
                        EffectAgent stroke = element.AddStroke(EffectType.Stroke, word.StrokeSize, word.StrokeColor);
                        stroke.Priority = 40;
                    }
                }
                else
                {
                    if (word.StrokeSize > 0)
                        element.AddStroke(EffectType.Stroke, word.StrokeSize, word.StrokeColor);

                    if (parameters.Lighten)
                        element.AddEffect(EffectType.Lighten1);
                }

                lines[lines.Count - 1].Add(element);
                paragraph.Add(element);
            }

            // make the final dimensions
            paragraph.Resize();
            paragraph.Height = lineHeight * lineCount;
            paragraph.LineCount = lineCount;

            if (parameters.CenterJustified && lines.Count > 1)
            {
                float centerX = paragraph.Width / 2f;
                foreach (List<Element> line in lines)
                {
                    if (line.Count == 0)
                        continue;

                    Element firstElement = line[0];
                    Element lastElement = line[line.Count - 1];

                    float x = firstElement.Position.X;
                    float w = lastElement.Position.X + lastElement.Width;

                    float localCenter = (w - x) / 2f + x;
                    float dx = centerX - localCenter;
                    foreach (Element element in line)
                        element.Position.X += dx;

                    paragraph.Resize();
                }
            }

            // make the final dimensions
            paragraph.PositiveJustify = true;
            paragraph.Resize();
            paragraph.DontResize = true;
            paragraph.Height = lineHeight * lineCount;
            paragraph.LineCount = lineCount;

            // render the results to a flat texture
            if (parameters.Flatten)
            {
                int buffer = 20;
                // due to initial indent, account for width
                float texWidth = paragraph.Width + buffer;

                if (parameters.Flatten && lineCount == 1)
                    texWidth += parameters.InitialIndent;

                RenderTarget2D newTex = new RenderTarget2D(graphics, (int)texWidth, paragraph.Height + buffer);

                // render out the text
                foreach (Element child in paragraph.GetElements())
                {
                    // skip auric text
                    if (child.HasEffect(EffectType.FBM1))
                        continue;

                    child.Render(true);
                }

                Sprite texture = Sprite.FromTexture(newTex);
                texture.TextureDisposable = true;
                texture.BlendState = parameters.TextureBlendState;

                // draw the texture out
                graphics.SetRenderTarget(newTex);
                graphics.Clear(Color.Transparent);

                spriteBatch.Begin(SpriteSortMode.Immediate, parameters.WordBlendState);
                foreach (Element child in paragraph.GetElements())
                {
                    // skip auric text
                    if (child.HasEffect(EffectType.FBM1) || !child.Visible)
                        continue;

                    Vector2 localPosition = child.Position + child.TextOffset;
                    localPosition.X = (int)Math.Round(localPosition.X);
                    localPosition.Y = (int)Math.Round(localPosition.Y);

                    spriteBatch.Draw(child.GetTexture(), localPosition, null, Color.White * child.GetAlpha(), child.Rotation, child.Origin, 1f, SpriteEffects.None, 1f);
                }
                spriteBatch.End();

                // set our screen back to normal
                graphics.SetRenderTarget(null);

                // remove all auric words
                List<Element> refugees = [];
                List<Element> children = new List<Element>(paragraph.GetElements());
                foreach (Element child in children)
                {
                    if (child.HasEffect(EffectType.FBM1) || !child.Visible)
                    {
                        paragraph.Remove(child, false);
                        refugees.Add(child);
                    }
                }

                // remove all our words
                paragraph.Unload();
                // just add the flat text instead
                paragraph.Add(texture);

                foreach (Element refugee in refugees)
                    paragraph.Add(refugee);

                // make a drop shadow for the above texture
                if (parameters.Shadow)
                {
                    Element bigShadow = MakeDropShadow(texture, parameters.ShadowRadius, parameters.ShadowBlur, parameters.ShadowColor);
                    bigShadow.Alpha = parameters.ShadowAlpha;
                    bigShadow.BlendState = parameters.ShadowBlendState;
                    bigShadow.Position += parameters.ShadowOffset;
                    paragraph.Add(bigShadow);

                    // make individual drop shadows for auric boys
                    List<Element> shadows = [];
                    foreach (Element child in paragraph.GetElements())
                    {
                        if (child is Box)
                        {
                            Element shadow = MakeDropShadow(child, parameters.ShadowRadius, parameters.ShadowBlur, parameters.ShadowColor);
                            shadow.Alpha = parameters.ShadowAlpha;
                            shadow.BlendState = parameters.ShadowBlendState;
                            shadow.Position += parameters.ShadowOffset;
                            shadows.Add(shadow);
                        }
                    }

                    foreach (Element shadow in shadows)
                        paragraph.Add(shadow);
                }
            }
            else if (parameters.Shadow)
            {
                List<Element> shadows = [];
                foreach (Element child in paragraph.GetElements())
                {
                    // skip auric text
                    if (child.HasEffect(EffectType.FBM1))
                        continue;

                    // make individual drop shadows
                    Element shadow = MakeDropShadow(child, parameters.ShadowRadius, parameters.ShadowBlur, parameters.ShadowColor);
                    shadow.Alpha = parameters.ShadowAlpha;
                    shadow.BlendState = parameters.ShadowBlendState;
                    shadow.Position += parameters.ShadowOffset;
                    shadows.Add(shadow);
                }

                foreach (Element shadow in shadows)
                    paragraph.Add(shadow);
            }

            return paragraph;
        }
        
        public static string RemoveMarkup(string input)
        {
            string output = "";

            bool add = true;
            foreach (char character in input)
            {
                if (character == '[')
                    add = false;
                if (character == ']')
                    add = true;
                else if (add)
                    output += character;
            }

            return output;
        }
        
        // public static CompoundElement MakeSDFDescription(string line, SDFFont givenFont, int fontSize, Color color1, SDFFont givenBoldFont, int boldFontSize, float MAX_WIDTH, float yOffset = 0, float lineHeight = 0, bool brighten = false)
        // {
        //     CompoundElement result = new CompoundElement();
        //
        //     float x = 0;
        //     float y = 0;
        //
        //     float height = 0;
        //     int localSize = fontSize;
        //
        //     Text lastWord = null;
        //
        //     // parse each word, color and parse any ratios
        //     string[] words = line.Split(' ');
        //     // if there are any |INT0|% trailing characters, make them their own words
        //     List<string> tempWords = new List<string>();
        //     for (int i = 0; i < words.Length; i++)
        //     {
        //         string word = words[i];
        //
        //         SDFFont localFont = givenFont;
        //         Color localColor = color1;
        //         localSize = fontSize;
        //
        //         int barCount = word.Count(c => c == '|');
        //         int starCount = word.Count(c => c == '*');
        //
        //         if (word.Contains("|") || word.Contains("*"))
        //         {
        //             localFont = givenBoldFont;
        //             localSize = boldFontSize;
        //
        //             // |INT|
        //             // ||STR||
        //             // |||STR + INT|||
        //             // ||||HP||||
        //             // |||||DEF|||||
        //             // ||||||REAP||||||
        //             // |||||||SPD|||||||
        //
        //             // *SUMMONS:*
        //             // **DarkOrange**
        //             // ***ROUNDS***
        //
        //             if (barCount == 2)
        //                 localColor = COLORS.text_int;
        //             else if (barCount == 4)
        //                 localColor = COLORS.text_strength;
        //             else if (barCount == 6)
        //                 localColor = COLORS.text_combo;
        //             else if (barCount == 8)
        //                 localColor = COLORS.text_hp;
        //             else if (barCount == 10)
        //                 localColor = COLORS.text_def;
        //             else if (barCount == 12)
        //                 localColor = COLORS.text_reap;
        //             else if (barCount == 14)
        //                 localColor = COLORS.text_spd;
        //
        //             if (starCount == 2)
        //                 localColor = COLORS.text_med_2;
        //             if (starCount == 4)
        //                 localColor = COLORS.text_dark_orange;
        //             if (starCount == 6)
        //                 localColor = Color.Red;
        //
        //             if (brighten)
        //             {
        //                 localColor.R = (byte)(localColor.R + 40);
        //                 localColor.G = (byte)(localColor.G + 30);
        //                 localColor.B = (byte)(localColor.B + 30);
        //             }
        //         }
        //
        //         string w = word.Replace("|", "");
        //         w = w.Replace("*", "");
        //
        //         // add space if we arent the last word
        //         if (i != words.Length - 1)
        //             w += ' ';
        //
        //         Text text = new Text(w, localFont, localSize, localColor, x, y);
        //         x += text.Width;
        //
        //         // lil hack because we are using different fonts
        //         if (localFont == givenBoldFont)
        //             text.Position.Y += yOffset;
        //
        //         height = y + localSize;
        //
        //         if (x > MAX_WIDTH)
        //         {
        //             // trim the space off the previous word
        //             if (lastWord != null)
        //                 lastWord.String = lastWord.String.Trim();
        //
        //             y += localSize + lineHeight;
        //             height = y + localSize;
        //             text.Position.X = 0;
        //             text.Position.Y = y;
        //
        //             x = text.Width;
        //         }
        //
        //         lastWord = text;
        //
        //         // make the glow effect
        //         if (starCount == 6)
        //         {
        //             Element glow = MakeAuricText(text);
        //             glow.Position.X += 2;
        //             result.Add(glow);
        //             text.Visible = false;
        //             result.Add(text);
        //         }
        //         else
        //         {
        //             result.Add(text);
        //         }
        //     }
        //
        //     result.Resize();
        //
        //     return result;
        // }
    }
}
