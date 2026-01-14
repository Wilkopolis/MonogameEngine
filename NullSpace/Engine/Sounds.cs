using Microsoft.Xna.Framework.Audio;
using System.IO;

namespace NullSpace
{
    public partial class NullSpace
    {
        // tracks our library of sounds
        public static Dictionary<string, SoundEntry> SoundEntries = new Dictionary<string, SoundEntry>();
        // tracks current running sounds
        public static Dictionary<string, Sound> Sounds = new Dictionary<string, Sound>();

        void LoadSounds()
        {
            string path = Directory.GetCurrentDirectory();
            string newPath = Path.GetFullPath(Path.Combine(path, @"Content\sounds\"));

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
                int keyIndx = f.FullName.IndexOf("Content") + 15;
                int lastDot = f.Name.LastIndexOf('.');
                int fileExtension = f.Name.Substring(lastDot + 1, f.Name.Length - lastDot - 1).Length + 1;
                string localPath = f.FullName.Substring(indx, f.FullName.Length - indx - fileExtension);
                string key = f.FullName.Substring(keyIndx, f.FullName.Length - keyIndx - fileExtension);
                key = key.Replace(@"\", "/");
                SoundEntries[key] = new SoundEntry(localPath);
            }

            // for now we're loading them all
            foreach (SoundEntry sound in SoundEntries.Values)
                sound.Load();
        }

        public class SoundEntry
        {
            public string Path = "";
            public SoundEffect SoundEffect;
            public bool Loaded = false;
            public bool Disposable = false;
            public bool Missing = false;

            public SoundEntry(string path, bool disposable = false)
            {
                this.Path = path;
                this.Disposable = disposable;
            }

            public void Load()
            {
                if (!this.Loaded)
                {
                    try
                    {
                        this.SoundEffect = content.Load<SoundEffect>(this.Path);
                    }
                    catch (Exception e)
                    {
                        LOG("Missing: " + this.Path);
                        this.Missing = true;
                    }
                }

                this.Loaded = true;
            }

            public void Unload()
            {
                this.SoundEffect.Dispose();

                this.Loaded = false;
            }
        }

        public class Sound
        {
            public List<SoundEffect> Effects = new List<SoundEffect>();
            public bool Song = false;
            public SoundEffectInstance Instance;
            public bool Loops = false;
            public float Volume;
            public float BaseVolume;
            public float Pitch = 0;
            public float PitchRange = 0;
            public Sound Next = null;

            // for tracking
            public Animation Fade = null;

            public Sound(SoundEffect effect, float volume)
            {
                this.Effects.Add(effect);
                this.BaseVolume = volume;
            }

            public Sound(List<SoundEffect> effects, float volume)
            {
                this.Effects = effects;
                this.BaseVolume = volume;
            }

            public Sound Clone()
            {
                Sound result = null;

                result = new Sound(this.Effects, this.Volume);
                result.Loops = this.Loops;
                result.Song = this.Song;
                result.Pitch = this.Pitch;
                result.PitchRange = this.PitchRange;

                return result;
            }

            public void Play(float volumeRatio = 1f, float pitchShift = 0f)
            {
                try
                {
                    // clean up any running versions of this already
                    if (this.Loops)
                        this.Stop();

                    if (this.Song)
                        this.Volume = this.BaseVolume * Setting.MUSICVOLUME * volumeRatio;
                    else
                        this.Volume = this.BaseVolume * Setting.SFXVOLUME * volumeRatio;

                    SoundEffect chosen = this.Effects[Random.Next(this.Effects.Count)];
                    this.Instance = chosen.CreateInstance();

                    float pitch = this.Pitch + pitchShift;
                    if (pitch != 0)
                        this.Instance.Pitch = this.Pitch;
                    if (this.PitchRange != 0)
                        this.Instance.Pitch += (float)Random.NextDouble() * this.PitchRange - this.PitchRange / 2f;

                    this.Instance.Volume = this.Volume;
                    this.Instance.IsLooped = this.Loops;

                    if (!isActive && Setting.MUTEGAMEINBACKGROUND)
                        this.Instance.Volume = 0;

                    this.Instance.Play();
                }
                catch
                {

                }
            }

            public void Stop()
            {
                // stop the instance
                if (this.Instance != null)
                {
                    this.Instance.Stop(true);
                    this.Instance.Dispose();
                    this.Instance = null;
                }
            }
        }

        public class VolumeFade : Animation
        {
            float Duration;
            float TargetVolume;
            float StartingVolume;
            Sound Sound;

            public VolumeFade(Sound sound, int duration, float targetVolume, Action callback = null)
            {
                this.Sound = sound;
                this.Duration = duration;
                this.TargetVolume = targetVolume;
                if (sound.Song)
                    this.TargetVolume *= Setting.MUSICVOLUME;
                else
                    this.TargetVolume *= Setting.SFXVOLUME;

                this.Callback = callback;

                this.StartingVolume = this.Sound.Volume;
                this.Sound.Fade = this;
            }

            public override void Begin(Screen screen)
            {
                this.StartingVolume = this.Sound.Volume;
                this.Sound.Fade = this;

                base.Begin(screen);
            }

            public override void Tick(float timeStep)
            {
                this.Elapsed += timeStep;

                float percentComplete = (float)this.Elapsed / this.Duration;

                if (percentComplete >= 1)
                {
                    this.Complete();
                    return;
                }

                if (!isActive && Setting.MUTEGAMEINBACKGROUND)
                {
                    if (this.Sound.Instance != null)
                        this.Sound.Instance.Volume = 0;
                }
                else
                {
                    this.Sound.Volume = percentComplete * (this.TargetVolume - this.StartingVolume) + this.StartingVolume;
                    if (this.Sound.Instance != null)
                        this.Sound.Instance.Volume = this.Sound.Volume;
                }
            }

            public override void Complete()
            {
                this.Sound.Volume = this.TargetVolume;
                if (this.Sound.Instance != null)
                    this.Sound.Instance.Volume = this.Sound.Volume;

                this.Sound.Fade = null;

                this.Over = true;
                this.Running = false;
            }
        }
    }
}
