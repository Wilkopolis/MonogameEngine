using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Xna.Framework.Graphics;

namespace NullSpace
{
    public partial class NullSpace
    {
        public class VideoPlayer : Element
        {
            private Texture2D videoFrameTexture;
            private Process ffmpegProcess;
            private Stream ffmpegOutputStream;
            private int frameSize;

            private byte[][] frameBuffers;
            private Color[] colorData;
            private int currentBufferIndex;
            private int readBufferIndex;

            private Task readFrameTask;
            private bool frameReady;

            // my additions
            private string VideoPath = "";
            public bool Loop = false;

            public void Initialize(GraphicsDevice gd, string videoPath)
            {
                VideoPath = videoPath;

                GetVideoDimensions(VideoPath);
                StartFFMPEGProcess(VideoPath);

                frameSize = Width * Height * 3;
                videoFrameTexture = new Texture2D(gd, Width, Height, false, SurfaceFormat.Color);

                frameBuffers = new byte[2][];
                frameBuffers[0] = new byte[frameSize];
                frameBuffers[1] = new byte[frameSize];
                colorData = new Color[Width * Height];

                currentBufferIndex = 0;
                readBufferIndex = 1;

                // Start reading the first frame
                readFrameTask = ReadNextFrameAsync();
            }

            public void Reinitialize()
            {
                GetVideoDimensions(VideoPath);
                StartFFMPEGProcess(VideoPath);

                currentBufferIndex = 0;
                readBufferIndex = 1;

                // Start reading the first frame
                readFrameTask = ReadNextFrameAsync();
            }

            private void StartFFMPEGProcess(string videoPath)
            {
                ffmpegProcess = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "ffmpeg",
                        Arguments = $"-i \"{videoPath}\" -f rawvideo -pix_fmt rgb24 -vf fps=60 -",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        CreateNoWindow = true
                    }
                };
                _ = ffmpegProcess.Start();
                ffmpegOutputStream = ffmpegProcess.StandardOutput.BaseStream;
            }

            private async Task ReadNextFrameAsync()
            {
                if (ffmpegProcess == null)
                {
                    frameReady = false;
                    return;
                }

                int bytesRead = 0;
                while (bytesRead < frameSize)
                {
                    int read = await ffmpegOutputStream.ReadAsync(frameBuffers[readBufferIndex], bytesRead, frameSize - bytesRead);
                    if (read == 0)
                    {
                        ffmpegProcess.Kill();
                        ffmpegProcess?.Dispose();
                        frameReady = false;

                        if (Loop)
                            Reinitialize();

                        return;
                    }
                    bytesRead += read;
                }
                frameReady = true;
            }

            public async Task<bool> UpdateFrame()
            {
                if (readFrameTask != null)
                {
                    await readFrameTask;
                    readFrameTask = null;
                }

                if (frameReady)
                {
                    // Swap buffers
                    (readBufferIndex, currentBufferIndex) = (currentBufferIndex, readBufferIndex);

                    // Start reading the next frame
                    readFrameTask = ReadNextFrameAsync();

                    // Convert and set texture data
                    ConvertRGB24ToColor(frameBuffers[currentBufferIndex], colorData);
                    videoFrameTexture.SetData(colorData);

                    return true;
                }

                return false;
            }

            private static void ConvertRGB24ToColor(ReadOnlySpan<byte> rgbData, Span<Color> colorData)
            {
                for (int i = 0; i < colorData.Length; i++)
                {
                    colorData[i] = new Color(rgbData[i * 3], rgbData[i * 3 + 1], rgbData[i * 3 + 2]);
                }
            }

            private void GetVideoDimensions(string videoPath)
            {
                using Process process = new()
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = "ffmpeg",
                        Arguments = $"-i \"{videoPath}\"",
                        RedirectStandardError = true,
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    }
                };
                _ = process.Start();

                var output = new List<string>();

                while (process.StandardOutput.Peek() > -1)
                {
                    output.Add(process.StandardOutput.ReadLine());
                }

                while (process.StandardError.Peek() > -1)
                {
                    output.Add(process.StandardError.ReadLine());
                }

                process.WaitForExit();

                try
                {
                    string info = output[18];
                    string[] split = info.Split(' ');
                    string dimensions = split[13];
                    dimensions = dimensions.Replace(",", "");
                    string[] dims = dimensions.Split('x');

                    Width = int.Parse(dims[0]);
                    Height = int.Parse(dims[1]);
                }
                catch
                {
                    Oops();
                }
                finally
                {
                    process.Kill();
                    process?.Dispose();
                }
            }

            public override void Render(bool cursor = false)
            {
                UpdateFrame();
                Texture = videoFrameTexture;

                if ((this == DraggingElement && !cursor) || EffectAgents.Count < 1)
                    return;

                if (EffectAgents.Count > 10)
                    Oops();

                if (Width == 0 || Height == 0)
                    return;

                if (Texture == null)
                    return;

                int adjW = Texture.Width;
                int adjH = Texture.Height;
                if (CanvasA == null || CanvasA.Width != adjW || CanvasA.Height != adjH)
                {
                    if (CanvasA != null)
                    {
                        CanvasA.Dispose();
                        CanvasA = null;
                    }

                    CanvasA = new RenderTarget2D(graphics, adjW, adjH);
                }

                // draw the texture out
                graphics.SetRenderTarget(CanvasA);

                graphics.Clear(RenderColor);

                spriteBatch.Begin(SpriteSortMode.Immediate, BlendState);

                spriteBatch.Draw(Texture, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 1f);

                if (EffectAgents.Count > 0)
                {
                    // make a second render target
                    if (CanvasB == null || CanvasB.Width != adjW || CanvasB.Height != adjH)
                    {
                        if (CanvasB != null)
                        {
                            CanvasB.Dispose();
                            CanvasB = null;
                        }

                        CanvasB = new RenderTarget2D(graphics, adjW, adjH);
                    }

                    EffectAgents.Sort(delegate (EffectAgent a, EffectAgent b)
                    {
                        return a.Priority.CompareTo(b.Priority);
                    });

                    // draw it per each effect
                    for (int i = 0; i < EffectAgents.Count; i++)
                    {
                        if (i % 2 == 1)
                        {
                            graphics.SetRenderTarget(CanvasA);
                            graphics.Clear(RenderColor);

                            EffectAgent effect = EffectAgents[i];

                            effect.Apply(this);

                            spriteBatch.Draw(CanvasB, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 1f);
                        }
                        else
                        {
                            graphics.SetRenderTarget(CanvasB);
                            graphics.Clear(RenderColor);

                            EffectAgent effect = EffectAgents[i];

                            effect.Apply(this);

                            spriteBatch.Draw(CanvasA, Vector2.Zero, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None, 1f);
                        }
                    }
                }

                spriteBatch.End();

                // set our screen back to normal
                graphics.SetRenderTarget(null);
            }

            public override void Resize()
            {
            }

            public override Texture2D GetTexture()
            {
                if (EffectAgents.Count > 0)
                {
                    if (EffectAgents.Count % 2 == 1)
                        return CanvasB;
                    return CanvasA;
                }

                return Texture;
            }


            public override void Unload()
            {
                try
                {
                    videoFrameTexture?.Dispose();
                    ffmpegProcess?.Kill();
                    ffmpegProcess?.Dispose();
                }
                catch
                {

                }
                finally
                {
                    if (Texture != null)
                        Texture.Dispose();

                    Texture = null;

                    if (CanvasA != null)
                        CanvasA.Dispose();
                    if (CanvasB != null)
                        CanvasB.Dispose();

                    CanvasA = null;
                    CanvasB = null;

                    foreach (EffectAgent agent in EffectAgents)
                        agent.Unload();

                    videoFrameTexture = null;
                    ffmpegProcess = null;
                }
            }
        }
    }
}