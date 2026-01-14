public enum ContentType
{
    Texture,
    Wav,
    FX,
    MP3,
    MP4,
    Spritefont
}

public class ContentEntry
{
    public string RelativePath = "";
    public ContentType ContentType = ContentType.Texture;

    public string GetContentMarkup()
    {
        string result = "";

        switch (ContentType)
        {
            // #begin sprites/ui/tutorial/screen_wipe.png
            // /importer:TextureImporter
            // /processor:TextureProcessor
            // /processorParam:ColorKeyColor=255,0,255,255
            // /processorParam:ColorKeyEnabled=True
            // /processorParam:GenerateMipmaps=False
            // /processorParam:PremultiplyAlpha=True
            // /processorParam:ResizeToPowerOfTwo=False
            // /processorParam:MakeSquare=False
            // /processorParam:TextureFormat=Color
            // /build:sprites/ui/tutorial/screen_wipe.png
            case ContentType.Texture:
                result += "#begin " + RelativePath.Replace("\\", "/") + "\r\n";
                result += "/importer:TextureImporter\r\n";
                result += "/processor:TextureProcessor\r\n";
                result += "/processorParam:ColorKeyColor=255,0,255,255\r\n";
                result += "/processorParam:ColorKeyEnabled=True\r\n";
                result += "/processorParam:GenerateMipmaps=False\r\n";
                result += "/processorParam:PremultiplyAlpha=True\r\n";
                result += "/processorParam:ResizeToPowerOfTwo=False\r\n";
                result += "/processorParam:MakeSquare=False\r\n";
                result += "/processorParam:TextureFormat=Color\r\n";
                result += "/build:" + RelativePath.Replace("\\", "/") + "\r\n";
                break;
            // #begin sounds/music/break_room/breakroom.wav
            // /importer:WavImporter
            // /processor:SoundEffectProcessor
            // /processorParam:Quality=Best
            // /build:sounds/music/break_room/breakroom.wav
            case ContentType.Wav:
                result += "#begin " + RelativePath.Replace("\\", "/") + "\r\n";
                result += "/importer:WavImporter\r\n";
                result += "/processor:SoundEffectProcessor\r\n";
                result += "/processorParam:Quality=Best\r\n";
                result += "/build:" + RelativePath.Replace("\\", "/") + "\r\n";
                break;
            // #begin sounds/music/tutorial/puzzle_track.mp3
            // /importer:Mp3Importer
            // /processor:SoundEffectProcessor
            // /processorParam:Quality=Best
            // /build:sounds/music/tutorial/puzzle_track.mp3
            case ContentType.MP3:
                result += "#begin " + RelativePath.Replace("\\", "/") + "\r\n";
                result += "/importer:Mp3Importer\r\n";
                result += "/processor:SoundEffectProcessor\r\n";
                result += "/processorParam:Quality=Best\r\n";
                result += "/build:" + RelativePath.Replace("\\", "/") + "\r\n";
                break;
            // #begin vids/device_help.mp4
            // /copy:vids/device_help.mp4
            case ContentType.MP4:
                result += "#begin " + RelativePath.Replace("\\", "/") + "\r\n";
                result += "/copy:" + RelativePath.Replace("\\", "/") + "\r\n";
                break;
            // #begin shaders/beam.fx
            // /importer:EffectImporter
            // /processor:EffectProcessor
            // /processorParam:DebugMode=Auto
            // /build:shaders/beam.fx
            case ContentType.FX:
                result += "#begin " + RelativePath.Replace("\\", "/") + "\r\n";
                result += "/importer:EffectImporter\r\n";
                result += "/processor:EffectProcessor\r\n";
                result += "/processorParam:DebugMode=Auto\r\n";
                result += "/build:" + RelativePath.Replace("\\", "/") + "\r\n";
                break;
            // #begin fonts/VCR70.spritefont
            // /importer:FontDescriptionImporter
            // /processor:FontDescriptionProcessor
            // /processorParam:PremultiplyAlpha=True
            // /processorParam:TextureFormat=Compressed
            // /build:fonts/VCR70.spritefont
            case ContentType.Spritefont:
                result += "#begin " + RelativePath.Replace("\\", "/") + "\r\n";
                result += "/importer:FontDescriptionImporter\r\n";
                result += "/processor:FontDescriptionProcessor\r\n";
                result += "/processorParam:PremultiplyAlpha=True\r\n";
                result += "/processorParam:TextureFormat=Compressed\r\n";
                result += "/build:" + RelativePath.Replace("\\", "/") + "\r\n";
                break;
        }

        return result;
    }
}