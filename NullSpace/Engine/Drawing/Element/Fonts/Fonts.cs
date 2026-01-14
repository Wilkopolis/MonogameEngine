using System.IO;
using System.Reflection;
using BracketHouse.FontExtension;
using Microsoft.Xna.Framework.Graphics;

namespace NullSpace
{
    public partial class NullSpace
    {
        public class Font
        {
            public string Name = "";
            // spritefont
            public SpriteFont SpriteFont;
            // sdf
            public int FontSize = 12;
            public FieldFont FieldFont;
            public TextRenderer TextRenderer;

            public virtual Font Clone()
            {
                return null;
            }

            public virtual int GetHeight()
            {
                return 0;
            }

            public virtual int GetSpaceWidth()
            {
                return 0;
            }
        }

        public class SDFFont : Font
        {
            public SDFFont(string name, FieldFont fieldFont, TextRenderer textRenderer)
            {
                Name = name;
                FieldFont = fieldFont;
                TextRenderer = textRenderer;
            }

            public override Font Clone()
            {
                return new SDFFont(Name, FieldFont, TextRenderer);
            }

            public override int GetHeight()
            {
                return FontSize;
            }

            public override int GetSpaceWidth()
            {
                return (int)(FieldFont.MeasureString(" ", false) * FontSize).X;
            }
        }

        public class DTSpriteFont : Font
        {
            int MeasuredX;
            int MeasuredY;

            public DTSpriteFont(string name, SpriteFont spritefont)
            {
                Name = name;
                SpriteFont = spritefont;
            }

            public override Font Clone()
            {
                return new DTSpriteFont(Name, SpriteFont);
            }

            public override int GetHeight()
            {
                if (MeasuredY == 0)
                    MeasuredY = (int)SpriteFont.MeasureString(" ").Y;

                return MeasuredY;
            }

            public override int GetSpaceWidth()
            {
                if (MeasuredX == 0)
                    MeasuredX = (int)SpriteFont.MeasureString(" ").X;

                return MeasuredX;
            }
        }

        static void LoadFonts()
        {
            // .==========.
            // | SDFFonts |
            // '=========='

            LoadSDFFonts();

            // .=============.
            // | SpriteFonts |
            // '============='

            LoadSpritefonts();
        }

        static void LoadSDFFonts()
        {
            string path = Directory.GetCurrentDirectory();
            string sdfFolder = Path.GetFullPath(Path.Combine(path, @"Content\fonts\sdf"));

            List<DirectoryInfo> directories = new List<DirectoryInfo>();
            List<FileInfo> sdfFonts = new List<FileInfo>();

            Stack<DirectoryInfo> tempFolders = new Stack<DirectoryInfo>();
            tempFolders.Push(new DirectoryInfo(sdfFolder));

            DirectoryInfo currentFolder = tempFolders.Pop();

            // grab all assets
            while (true)
            {
                // add to the fileSet
                foreach (FileInfo fileInfo in currentFolder.GetFiles())
                {
                    int lastDot = fileInfo.Name.LastIndexOf('.');
                    string fileExtension = fileInfo.Extension;
                    if (fileExtension == ".png")
                        sdfFonts.Add(fileInfo);
                }

                // add to the folderSet
                foreach (DirectoryInfo d in currentFolder.GetDirectories())
                    tempFolders.Push(d);

                if (tempFolders.Count == 0)
                    break;

                currentFolder = tempFolders.Pop();
            }

            foreach (FileInfo fileInfo in sdfFonts)
            {
                string fontName = fileInfo.Name.Substring(0, fileInfo.Name.IndexOf("-atlas.png"));

                string jsonPath = fileInfo.Directory.FullName + "\\" + fontName + "-layout.json";
                string atlasPath = fileInfo.Directory.FullName + "\\" + fontName + "-atlas.png";

                byte[] bitmap = File.ReadAllBytes(atlasPath);
                FieldFont fieldFont = FieldFont.FromJsonAndBitmapBytes(jsonPath, bitmap);

                string parsedName = fontName.Replace("-", "").Replace(" ", "");
                SDFFont font = new SDFFont(parsedName, fieldFont, new TextRenderer(fieldFont, graphics, Effects["FieldFontEffect"]));
                foreach (FieldInfo fieldInfo in typeof(SDFFonts).GetFields())
                {
                    if (fieldInfo.Name == parsedName)
                    {
                        fieldInfo.SetValue(fieldInfo, font);
                    }
                }
            }
        }

        static void LoadSpritefonts()
        {
            string path = Directory.GetCurrentDirectory();
            string sdfFolder = Path.GetFullPath(Path.Combine(path, @"Content\fonts\spritefont"));

            List<DirectoryInfo> directories = new List<DirectoryInfo>();
            List<FileInfo> spriteFonts = new List<FileInfo>();

            Stack<DirectoryInfo> tempFolders = new Stack<DirectoryInfo>();
            tempFolders.Push(new DirectoryInfo(sdfFolder));

            DirectoryInfo currentFolder = tempFolders.Pop();

            // grab all assets
            while (true)
            {
                // add to the fileSet
                foreach (FileInfo fileInfo in currentFolder.GetFiles())
                {
                    int lastDot = fileInfo.Name.LastIndexOf('.');
                    string fileExtension = fileInfo.Extension;
                    if (fileExtension == ".xnb")
                        spriteFonts.Add(fileInfo);
                }

                // add to the folderSet
                foreach (DirectoryInfo d in currentFolder.GetDirectories())
                    tempFolders.Push(d);

                if (tempFolders.Count == 0)
                    break;

                currentFolder = tempFolders.Pop();
            }

            foreach (FileInfo fileInfo in spriteFonts)
            {
                string fontName = Path.GetFileNameWithoutExtension(fileInfo.Name);

                string fontPath = "Content/fonts/spritefont/" + fontName;
                SpriteFont spriteFont = _content.Load<SpriteFont>(fontPath);

                string parsedName = fontName.Replace("-", "").Replace(" ", "");
                DTSpriteFont dtSpriteFont = new DTSpriteFont(parsedName, spriteFont);
                foreach (FieldInfo fieldInfo in typeof(Spritefonts).GetFields())
                {
                    if (fieldInfo.Name == parsedName)
                    {
                        fieldInfo.SetValue(fieldInfo, dtSpriteFont);
                    }
                }
            }
        }
    }
}
