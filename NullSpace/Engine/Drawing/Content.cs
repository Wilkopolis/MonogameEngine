using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System.IO;

namespace NullSpace
{
    partial class NullSpace
    {
        public class TextureEntry
        {
            public string Path = "";
            public Texture2D Texture;
            public bool Loaded;
            public bool Disposable;
            public bool Missing;
            public bool Used = false;

            public TextureEntry(string path, bool disposable = false)
            {
                Path = path;
                Disposable = disposable;
            }

            public void Load()
            {
                if (content == null)
                {
                    content = new ContentManager(_content.ServiceProvider);
                }

                if (!Loaded)
                {
                    try
                    {
                        Texture = content.Load<Texture2D>(Path);
                    }
                    catch (Exception)
                    {
                        LOG("Missing: " + Path);
                        Texture = Textures["missing"].Texture;
                        Missing = true;
                    }                        
                }
                    
                Loaded = true;
            }

            public void Unload()
            {
                Texture.Dispose();

                Loaded = false;
            }
        }

        public static Dictionary<string, TextureEntry> Textures = new Dictionary<string, TextureEntry>();
        void LoadTextures()
        {
            string path = Directory.GetCurrentDirectory();
            string newPath = Path.GetFullPath(Path.Combine(path, @"Content\sprites\"));

            List<DirectoryInfo> directories = new List<DirectoryInfo>();
            List<FileInfo> files = new List<FileInfo>();

            Stack<DirectoryInfo> tempFolders = new Stack<DirectoryInfo>();
            tempFolders.Push(new DirectoryInfo(newPath));

            DirectoryInfo currentFolder = tempFolders.Pop();

            // populate MediaFileInfo with all files we find in the video directory
            while (true)
            {
                // add to the fileSet
                foreach (FileInfo f in currentFolder.GetFiles())
                {
                    int lastDot = f.Name.LastIndexOf('.');
                    string fileExtension = f.Name.Substring(lastDot + 1, f.Name.Length - lastDot - 1).ToLower();
                    if (fileExtension == "xnb")
                        files.Add(f);
                }

                // add to the folderSet
                foreach (DirectoryInfo d in currentFolder.GetDirectories())
                    tempFolders.Push(d);

                if (tempFolders.Count == 0)
                    break;

                currentFolder = tempFolders.Pop();
            }

            foreach (FileInfo f in files)
            {
                int indx = f.FullName.IndexOf("Content") + 8;
                int keyIndx = f.FullName.IndexOf("Content") + 16;
                int lastDot = f.Name.LastIndexOf('.');
                int fileExtension = f.Name.Substring(lastDot + 1, f.Name.Length - lastDot - 1).Length + 1;
                string localPath = f.FullName.Substring(indx, f.FullName.Length - indx - fileExtension);
                string key = f.FullName.Substring(keyIndx, f.FullName.Length - keyIndx - fileExtension);
                key = key.Replace(@"\", "/");
                Textures[key] = new TextureEntry(localPath);
                Textures[key].Load();
            }
        }

        static bool BAKED;
        static void PreBakeBoxes()
        {
            if (BAKED)
                return;

            Textures["fullscreen_black"] = new TextureEntry("hack") { Loaded = true };
            Textures["fullscreen_black"].Texture = new Box(Setting.MAXWIDTH, Setting.MAXHEIGHT, Color.Black, 1f).GetTexture();


            Textures["laser_segment"] = new TextureEntry("hack") { Loaded = true };
            Textures["laser_segment"].Texture = new Box(Setting.MAXWIDTH, 8, Color.Purple, 1f).GetTexture();

            Textures["stamina_bar"] = new TextureEntry("hack") { Loaded = true };
            Textures["stamina_bar"].Texture = new Box(64 - 8, 6, Color.Red, 1f).GetTexture();

            BAKED = true;
        }

        // shaders
        static Dictionary<string, Effect> Effects = new Dictionary<string, Effect>();
        void LoadEffects()
        {
            string path = Directory.GetCurrentDirectory();
            string newPath = Path.GetFullPath(Path.Combine(path, @"Content\shaders\"));

            List<DirectoryInfo> directories = new List<DirectoryInfo>();
            List<FileInfo> files = new List<FileInfo>();

            Stack<DirectoryInfo> tempFolders = new Stack<DirectoryInfo>();
            tempFolders.Push(new DirectoryInfo(newPath));

            DirectoryInfo currentFolder = tempFolders.Pop();

            // populate MediaFileInfo with all files we find in the video directory
            while (true)
            {
                // add to the fileSet
                foreach (FileInfo f in currentFolder.GetFiles())
                {
                    int lastDot = f.Name.LastIndexOf('.');
                    string fileExtension = f.Name.Substring(lastDot + 1, f.Name.Length - lastDot - 1).ToLower();
                    if (fileExtension == "xnb")
                        files.Add(f);
                }

                // add to the folderSet
                foreach (DirectoryInfo d in currentFolder.GetDirectories())
                    tempFolders.Push(d);

                if (tempFolders.Count == 0)
                    break;

                currentFolder = tempFolders.Pop();
            }

            foreach (FileInfo f in files)
            {
                int indx = f.FullName.IndexOf("Content") + 8;
                int keyIndx = f.FullName.IndexOf("Content") + 16;
                int lastDot = f.Name.LastIndexOf('.');
                int fileExtension = f.Name.Substring(lastDot + 1, f.Name.Length - lastDot - 1).Length + 1;
                string localPath = f.FullName.Substring(indx, f.FullName.Length - indx - fileExtension);
                string key = f.FullName.Substring(keyIndx, f.FullName.Length - keyIndx - fileExtension);
                key = key.Replace(@"\", "/");
                Effects[key] = content.Load<Effect>(localPath);
            }
        }
    }
}
