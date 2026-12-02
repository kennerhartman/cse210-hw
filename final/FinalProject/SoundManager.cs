using SoundFlow.Abstracts.Devices;
using SoundFlow.Backends.MiniAudio;
using SoundFlow.Components;
using SoundFlow.Providers;
using SoundFlow.Structs;

class SoundManager
{
    private static readonly DirectoryInfo _sounds = FindSoundsDirectory();
    private static readonly MiniAudioEngine _engine = new MiniAudioEngine();
    private static readonly AudioPlaybackDevice _outputDevice = InitPlaybackDevice();

    private static readonly Dictionary<string, byte[]> _soundCache = new Dictionary<string, byte[]>()
    {
        RegisterSound("move.wav"),
        RegisterSound("hurt.wav"),
        RegisterSound("explosion.mp3"),
        RegisterSound("game_win.mp3"),
        RegisterSound("game_over.mp3")
    };

    private static AudioPlaybackDevice InitPlaybackDevice()
    {
        DeviceInfo defaultDevice = _engine.PlaybackDevices.FirstOrDefault(x => x.IsDefault);
        AudioPlaybackDevice playbackDevice = _engine.InitializePlaybackDevice(defaultDevice, AudioFormat.Dvd);
        
        playbackDevice.Start();

        AppDomain.CurrentDomain.ProcessExit += (_, _) =>
        {
            playbackDevice.Stop();
            playbackDevice.Dispose();
            _engine.Dispose();
        };

        return playbackDevice;
    }

    private static KeyValuePair<string, byte[]> RegisterSound(string fileName)
    {
        return new KeyValuePair<string, byte[]>(fileName, File.ReadAllBytes(GetFile(fileName)));
    }

    public static void PlayMoveSound() {
        PlaySound("move.wav");
    }

    public static void PlayHurtSound() {
        PlaySound("hurt.wav");
    }

    public static void PlayExplosionSound() {
        PlaySound("explosion.mp3");
    }

    public static void PlayGameWinSound() {
        PlaySound("game_win.mp3");
    }

    public static void PlayGameOverSound() {
        PlaySound("game_over.mp3");
    }

    private static void PlaySound(string fileName)
    {
        MemoryStream stream = new MemoryStream(_soundCache[fileName], writable: false);
        StreamDataProvider provider = new StreamDataProvider(_engine, stream);
        SoundPlayer player = new SoundPlayer(_engine, _outputDevice.Format, provider);

        player.PlaybackEnded += (_, _) =>
        {
            _outputDevice.MasterMixer.RemoveComponent(player);
            player.Dispose();
            provider.Dispose();
            stream.Dispose();
        };

        _outputDevice.MasterMixer.AddComponent(player);

        player.Play();
    }

    private static DirectoryInfo FindSoundsDirectory()
    {
        DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null)
        {
            string candidate = Path.Combine(directory.FullName, "data", "sounds");

            if (Directory.Exists(candidate))
            {
                return new DirectoryInfo(candidate);
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not find the 'sounds' folder in any parent directory.");
    }

    private static string GetFile(string fileName)
    {
        return Path.Combine(_sounds.FullName, fileName);
    }
}

// extension to help adding a key-value pair straight into the args of a Dictionary
public static class DictionaryExtensions
{
    public static void Add<TKey, TValue>(this Dictionary<TKey, TValue> dictionary, KeyValuePair<TKey, TValue> pair) where TKey : notnull
    {
        dictionary.Add(pair.Key, pair.Value);
    }
}