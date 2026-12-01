using NetCoreAudio;

class SoundManager
{
    private static readonly DirectoryInfo sounds = FindSoundsDirectory();

    private static readonly Player player = new Player();

    private static DirectoryInfo FindSoundsDirectory()
    {
        DirectoryInfo directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null)
        {
            string candidate = Path.Combine(directory.FullName, "data/sounds");
            
            if (Directory.Exists(candidate))
            {
                return new DirectoryInfo(candidate);
            }

            directory = directory.Parent;
        }

        throw new DirectoryNotFoundException("Could not find the 'sounds' folder in any parent directory.");
    }

    public static void PlayHurtSound()
    {
        _ = PlaySound("hurt.wav");
    }
    
    public static void PlayExplosionSound()
    {
        _ = PlaySound("explosion.mp3");
    }

    public static void PlayGameWinSound()
    {
        _ = PlaySound("game_win.mp3");
    }

    public static void PlayGameOverSound()
    {
        _ = PlaySound("game_over.mp3");
    }

    private static async Task PlaySound(string fileName)
    {
        await player.Play(GetFile(fileName));
    }

    private static string GetFile(string fileName)
    {
        return Path.Combine(sounds.FullName, fileName);
    }
}