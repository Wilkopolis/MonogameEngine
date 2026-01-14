namespace BracketHouse.FontExtension
{
    internal class FontDescription
    {
        internal FontDescription(string path, params char[] characters)
        {
            Path = path;            
            Characters = characters;
        }

        internal string Path { get; }
        internal char[] Characters { get; }
    }
}
