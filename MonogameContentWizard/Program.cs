/*
 *  This program exists because I couldn't get the SDF font code to build as a monogame content pipeline extension in 3.8.4
 *  This program also includes some steps to reduce the labor required to add assets to a monogame project (FOR HOW I USE IT)
 *  This program looks in the content directory, then does the build workaround steps for the SDF fonts
 *  This program also spits out a Content.mgcb for all the other files that build normally
 *  This program runs before the normal monogame content build event
 */

using BracketHouse.FontExtension;

// find all .ttf files in our content directory
List<FileInfo> ContentFiles = [];

List<DirectoryInfo> directories = new List<DirectoryInfo>();
List<FileInfo> files = new List<FileInfo>();

List<DirectoryInfo> tempFolders = new List<DirectoryInfo>
{ 
    new DirectoryInfo("C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content\\fonts"),
    new DirectoryInfo("C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content\\shaders"),
    new DirectoryInfo("C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content\\sounds"),
    new DirectoryInfo("C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content\\sprites"),
    new DirectoryInfo("C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content\\vids")
};

List<DirectoryInfo> blackList = new List<DirectoryInfo>
{
    new DirectoryInfo("C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content\\fonts\\spritefont"),
    new DirectoryInfo("C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content\\fonts\\sdf"),
};

DirectoryInfo currentFolder = tempFolders[0];
tempFolders.RemoveAt(0);

// get all files in those folders
while (true)
{
    // add to the fileSet
    foreach (FileInfo f in currentFolder.GetFiles())
    {
        int lastDot = f.Name.LastIndexOf('.');
        string fileExtension = f.Name.Substring(lastDot + 1, f.Name.Length - lastDot - 1).ToLower();
        files.Add(f);
    }

    // add to the folderSet
    foreach (DirectoryInfo d in currentFolder.GetDirectories())
    {
        if (!blackList.Any(di => di.FullName == d.FullName))
            tempFolders.Add(d);
    }

    if (tempFolders.Count == 0)
        break;

    currentFolder = tempFolders[0];
    tempFolders.RemoveAt(0);
}

List<string> SDFFonts = new List<string>();
List<string> SpriteFonts = new List<string>();
List<ContentEntry> contentEntries = new List<ContentEntry>();
List<int> fontSizes = [4,6,8,10,12,14,16,18,20,22,24,25,26,28,30,32,34,36,38,40,42,48,49,54,60,66,72,80,100,120];

foreach (FileInfo fileInfo in files)
{
    string fileExtension = fileInfo.Extension;
    string fullName = fileInfo.FullName;
    string fileName = Path.GetFileNameWithoutExtension(fileInfo.Name);

    /* ======================
     *  1. Build SDF Fonts
     *  ===================
     */

    // make the .bhfont
    if (fileExtension == ".ttf" || fileExtension == ".otf")
    {
        DirectoryInfo directoryInfo = fileInfo.Directory;
        string bhfontPath = directoryInfo.FullName + "\\sdf\\" + fileName + ".bhfont";

        SDFFonts.Add(fileName);

        FileInfo bhfont = new FileInfo(bhfontPath);
        if (bhfont.Exists)
        {

        }
        else
        {
            // create it
            string fileContent = "";
            fileContent += "{" + "\r\n";
            fileContent += "\t\"path\":\"" + fullName.Replace("\\", "\\\\") + "\"," + "\r\n";
            fileContent += "\t\"ranges\":[" + "\r\n";
            fileContent += "\t\t{" + "\r\n";
            fileContent += "\t\t\t\"start\":\" \"," + "\r\n";
            fileContent += "\t\t\t\"end\":\"0xFF\"" + "\r\n";
            fileContent += "\t\t}," + "\r\n";
            fileContent += "\t\t{" + "\r\n";
            fileContent += "\t\t\t\"start\":\"←\"," + "\r\n";
            fileContent += "\t\t\t\"end\":\"↙\"" + "\r\n";
            fileContent += "\t\t}," + "\r\n";
            fileContent += "\t\t{" + "\r\n";
            fileContent += "\t\t\t\"start\":\"0x2000\"," + "\r\n";
            fileContent += "\t\t\t\"end\":\"0x200f\"" + "\r\n";
            fileContent += "\t\t}" + "\r\n";
            fileContent += "\t]" + "\r\n";
            fileContent += "}";

            File.WriteAllText(bhfontPath, fileContent);
        }

        string sourceAtlas = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\MonogameContentWizard\\bin\\Debug\\net8.0\\obj\\" + fileName + "-atlas.png";
        string destinationAtlas = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\bin\\Debug\\net8.0\\Content\\fonts\\sdf\\" + fileName + "-atlas.png";
        string sourceCharSet = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\MonogameContentWizard\\bin\\Debug\\net8.0\\obj\\" + fileName + "-charset.txt";
        string destinationCharSet = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\bin\\Debug\\net8.0\\Content\\fonts\\sdf\\" + fileName + "-charset.txt";
        string sourcelayout = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\MonogameContentWizard\\bin\\Debug\\net8.0\\obj\\" + fileName + "-layout.json";
        string destinationlayout = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\bin\\Debug\\net8.0\\Content\\fonts\\sdf\\" + fileName + "-layout.json";

        if (!Directory.Exists("C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\bin\\Debug\\net8.0\\Content\\fonts\\sdf\\"))
            Directory.CreateDirectory("C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\bin\\Debug\\net8.0\\Content\\fonts\\sdf\\");

        if (!File.Exists(destinationAtlas))
        {
            // build them
            FieldFontImporter fieldFontImporter = new FieldFontImporter();
            FontDescription description = fieldFontImporter.Import(bhfontPath);
            FieldFontProcessor FontProcessor = new FieldFontProcessor();
            FontProcessor.Process(description);

            // move the results to the build directory
            File.Copy(sourceAtlas, destinationAtlas);
            File.Copy(sourceCharSet, destinationCharSet);
            File.Copy(sourcelayout, destinationlayout);
        }
    }

    /* =============================
     *  2. Create the SpriteFonts
     *  ==========================
     */

    if (fileExtension == ".ttf" || fileExtension == ".otf")
    {
        DirectoryInfo directoryInfo = fileInfo.Directory;
        for (int i = 0; i < fontSizes.Count; i++)
        {
            int fontSize = fontSizes[i];
            string spriteFontPath = directoryInfo.FullName + "\\spritefont\\" + fileName + fontSize + ".spritefont";

            SpriteFonts.Add(fileName + fontSize);

            FileInfo spriteFont = new FileInfo(spriteFontPath);
            if (spriteFont.Exists)
            {

            }
            else
            {
                // create it
                string fileContent = "";
                fileContent += "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + "\r\n";
                fileContent += "<XnaContent xmlns:Graphics=\"Microsoft.Xna.Framework.Content.Pipeline.Graphics\">" + "\r\n";
                fileContent += "\t<Asset Type=\"Graphics:FontDescription\">" + "\r\n";
                fileContent += "\t\t<FontName>" + fileName  + "</FontName>"+ "\r\n";
                fileContent += "\t\t<Size>" + fontSize + "</Size>"+ "\r\n";
                fileContent += "\t\t<Spacing>0</Spacing>"+ "\r\n";
                fileContent += "\t\t<UseKerning>true</UseKerning>"+ "\r\n";
                fileContent += "\t\t<Style>Regular</Style>"+ "\r\n";
                fileContent += "\t\t<CharacterRegions>"+ "\r\n";
                fileContent += "\t\t<CharacterRegion>"+ "\r\n";
                fileContent += "\t\t<Start>&#32;</Start>"+ "\r\n";
                fileContent += "\t\t<End>&#126;</End>"+ "\r\n";
                fileContent += "\t\t</CharacterRegion>"+ "\r\n";
                fileContent += "\t\t</CharacterRegions>"+ "\r\n";
                fileContent += "\t</Asset>"+ "\r\n";
                fileContent += "</XnaContent>"+ "\r\n";

                File.WriteAllText(spriteFontPath, fileContent);
            }

            ContentEntry entry = new ContentEntry();
            int contentStart = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content".Length + 1;
            entry.RelativePath = spriteFontPath.Substring(contentStart, spriteFontPath.Length - contentStart);
            entry.ContentType = ContentType.Spritefont;
            contentEntries.Add(entry);
        }

        // copy the font file to the same folder as the spritefont
        // have to do this to 
        string fontPath = directoryInfo.FullName + "\\spritefont\\" + fileInfo.Name;
        if (!File.Exists(fontPath))
            File.Copy(fileInfo.FullName, fontPath);
    }

    /* ==================================
     *  3. Collect all buildable assets
     *  ================================
     */

    // detect all pngs/mp3s/wav files

    if (fileExtension == ".png")
    {
        string texturePath = fileInfo.FullName;
        ContentEntry entry = new ContentEntry();
        int contentStart = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content".Length + 1;
        entry.RelativePath = texturePath.Substring(contentStart, texturePath.Length - contentStart);
        entry.ContentType = ContentType.Texture;
        contentEntries.Add(entry);
    }

    if (fileExtension == ".wav")
    {
        string wavePath = fileInfo.FullName;
        ContentEntry entry = new ContentEntry();
        int contentStart = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content".Length + 1;
        entry.RelativePath = wavePath.Substring(contentStart, wavePath.Length - contentStart);
        entry.ContentType = ContentType.Wav;
        contentEntries.Add(entry);
    }

    if (fileExtension == ".fx")
    {
        string fxPath = fileInfo.FullName;
        ContentEntry entry = new ContentEntry();
        int contentStart = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content".Length + 1;
        entry.RelativePath = fxPath.Substring(contentStart, fxPath.Length - contentStart);
        entry.ContentType = ContentType.FX;
        contentEntries.Add(entry);
    }

    if (fileExtension == ".mp3")
    {
        string mp3Path = fileInfo.FullName;
        ContentEntry entry = new ContentEntry();
        int contentStart = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content".Length + 1;
        entry.RelativePath = mp3Path.Substring(contentStart, mp3Path.Length - contentStart);
        entry.ContentType = ContentType.MP3;
        contentEntries.Add(entry);
    }

    if (fileExtension == ".mp4")
    {
        string mp4Path = fileInfo.FullName;
        ContentEntry entry = new ContentEntry();
        int contentStart = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content".Length + 1;
        entry.RelativePath = mp4Path.Substring(contentStart, mp4Path.Length - contentStart);
        entry.ContentType = ContentType.MP4;
        contentEntries.Add(entry);
    }
}

List<string> systemFont = ["Segoe UI", "Lucida Console"];
foreach (string font in systemFont)
{
    for (int i = 0; i < fontSizes.Count; i++)
    {
        int fontSize = fontSizes[i];
        string spriteFontPath = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content\\fonts\\spritefont\\" + font + fontSize + ".spritefont";

        SpriteFonts.Add(font + fontSize);

        FileInfo spriteFont = new FileInfo(spriteFontPath);
        if (spriteFont.Exists)
        {

        }
        else
        {
            // create it
            string fileContent = "";
            fileContent += "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + "\r\n";
            fileContent += "<XnaContent xmlns:Graphics=\"Microsoft.Xna.Framework.Content.Pipeline.Graphics\">" + "\r\n";
            fileContent += "\t<Asset Type=\"Graphics:FontDescription\">" + "\r\n";
            fileContent += "\t\t<FontName>" + font + "</FontName>" + "\r\n";
            fileContent += "\t\t<Size>" + fontSize + "</Size>" + "\r\n";
            fileContent += "\t\t<Spacing>0</Spacing>" + "\r\n";
            fileContent += "\t\t<UseKerning>true</UseKerning>" + "\r\n";
            fileContent += "\t\t<Style>Regular</Style>" + "\r\n";
            fileContent += "\t\t<CharacterRegions>" + "\r\n";
            fileContent += "\t\t<CharacterRegion>" + "\r\n";
            fileContent += "\t\t<Start>&#32;</Start>" + "\r\n";
            fileContent += "\t\t<End>&#126;</End>" + "\r\n";
            fileContent += "\t\t</CharacterRegion>" + "\r\n";
            fileContent += "\t\t</CharacterRegions>" + "\r\n";
            fileContent += "\t</Asset>" + "\r\n";
            fileContent += "</XnaContent>" + "\r\n";

            File.WriteAllText(spriteFontPath, fileContent);
        }

        ContentEntry entry = new ContentEntry();
        int contentStart = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content".Length + 1;
        entry.RelativePath = spriteFontPath.Substring(contentStart, spriteFontPath.Length - contentStart);
        entry.ContentType = ContentType.Spritefont;
        contentEntries.Add(entry);
    }
}

/* ===================================
 *  4. Create the Content.mgcb file
 *  ================================
 */

// write out the new Content.mgcb file
string ContentPath = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Content\\Content.mgcb";
string Content = "";

// add the content headers
Content += "\r\n#----------------------------- Global Properties ----------------------------#\r\n\r\n/outputDir:bin/$(Platform)\r\n/intermediateDir:obj/$(Platform)\r\n/platform:DesktopGL\r\n/config:\r\n/profile:Reach\r\n/compress:False";
Content += "\r\n";

// add the references

Content += "\r\n#-------------------------------- References --------------------------------#";
Content += "\r\n";

// add the content

Content += "\r\n#---------------------------------- Content ---------------------------------#";
Content += "\r\n";
Content += "\r\n";

foreach (ContentEntry entry in contentEntries)
{
    Content += entry.GetContentMarkup();
    Content += "\r\n";
}

File.WriteAllText(ContentPath, Content);

/* ====================================
 *  5. Create the FontDefinitions.cs
 *  =================================
 */

string fontDefintionsPath = "C:\\Users\\ken\\OneDrive\\Desktop\\New Folder\\New folder\\NullSpace\\Game Files\\NullSpace\\NullSpace\\Engine\\Drawing\\Element\\Fonts\\FontDefintions.cs";

string fontDefintions = "";
fontDefintions += "namespace NullSpace" + "\r\n";
fontDefintions += "{" + "\r\n";
fontDefintions += "\tpublic partial class NullSpace" + "\r\n";
fontDefintions += "\t{" + "\r\n";
fontDefintions += "\t\tpublic struct SDFFonts" + "\r\n";
fontDefintions += "\t\t{" + "\r\n";

foreach (string SDFFont in SDFFonts)
{
    string parsedFontName = SDFFont.Replace("-", "").Replace(" ", "");
    fontDefintions += "\t\t\tpublic static SDFFont " + parsedFontName + ";\r\n";
}

fontDefintions += "\t\t}" + "\r\n";
fontDefintions += "\r\n";
fontDefintions += "\t\tpublic struct Spritefonts" + "\r\n";
fontDefintions += "\t\t{" + "\r\n";

foreach (string Spritefont in SpriteFonts)
{
    string parsedFontName = Spritefont.Replace("-", "").Replace(" ", "");
    fontDefintions += "\t\t\tpublic static DTSpriteFont " + parsedFontName + ";\r\n";
}

fontDefintions += "\t\t}" + "\r\n";
fontDefintions += "\t}" + "\r\n";
fontDefintions += "}" + "\r\n";

File.WriteAllText(fontDefintionsPath, fontDefintions);


