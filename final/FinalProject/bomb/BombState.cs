class BombState
{
    private readonly Level _level;
    
    private int _strikes = 0;
    private int _maxStrikes = 3;
    private Reason _gameOverReason = Reason.NONE;

    private DateTime _endTime;

    private List<Module> _modules = new List<Module>();

    public BombState(Level level)
    {
        this._level = level;

        this._endTime = DateTime.Now.AddSeconds(level.GetTimeInSeconds());
        this._maxStrikes = level.GetMaxStrikes();

        this._modules = this.GenerateModules(level);
    }

    private List<Module> GenerateModules(Level level)
    {
        List<Module> modules = new List<Module>();
        
        foreach (Module.Type type in level.GetModuleTypes())
        {
            Module module = type switch
            {
                Module.Type.GRID => new GridModule(),
                Module.Type.ASCII_RUNE => new AsciiRuneModule(),
                Module.Type.FUSE_BOX => new FuseBoxModule(this),
                Module.Type.POWER => new PowerModule(),
                _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Unknown module type")
            };

            modules.Add(module);
        }
        
        int remainingModules = level.GetNumberOfModules() - level.GetModuleTypes().Count;

        for (int i = 0; i < remainingModules; ++i)
        {
            int moduleType = Random.Shared.Next(3);
            
            int j = 0;
            while (j < 10)
            {
                moduleType = Random.Shared.Next(3);
                
                ++j;
            }

            Module module = moduleType switch
            {
                0 => new AsciiRuneModule(),
                1 => new GridModule(),
                _ => new FuseBoxModule(this)
            };

            modules.Add(module);
        }

        return modules;
    }

    public List<Module> GetModules()
    {
        return this._modules;
    }

    public string DisplayTime()
    {
        TimeSpan time = this._endTime - DateTime.Now;

        if (time < TimeSpan.Zero)
        {
            time = TimeSpan.Zero;
        }

        int totalMinutes = (int) time.TotalMinutes;

        return $"{totalMinutes:D2}:{time.Seconds:D2}";
    }

    public int GetStrikes()
    {
        return this._strikes;
    }

    public void IncrementStrike()
    {
        ++this._strikes;

        this.RefreshGameOverReason();
    }

    public int GetMaxStrikes()
    {
        return this._maxStrikes;
    }

    public Reason GetGameOverReason()
    {
        this.RefreshGameOverReason();

        return this._gameOverReason;
    }

    public bool AreAllModulesSolved()
    {
        foreach (Module module in this._modules)
        {
            if (module is TickingModule)
            {
                continue;
            }
            
            if (!module.IsSolved())
            {
                return false;
            }
        }

        return true;
    }

    public bool IsTimeExceeded()
    {
        return this._endTime - DateTime.Now <= TimeSpan.Zero;
    }

    public bool HasExploded()
    {
        return this.IsTimeExceeded() || this._strikes >= this._maxStrikes;
    }

    public bool IsGameOver()
    {
        return this.GetGameOverReason() != Reason.NONE;
    }

    public void ForceGameOver(BombState.Reason reason)
    {
        this._gameOverReason = reason;
    }

    private void RefreshGameOverReason()
    {
        if (this.AreAllModulesSolved())
        {
            this._gameOverReason = Reason.SOLVED;
        }
        else if (this.IsTimeExceeded())
        {
            this._gameOverReason = Reason.TIME;
        }
        else if (this._strikes >= this._maxStrikes)
        {
            this._gameOverReason = Reason.STRIKES;
        }
        else
        {
            if (!Program.DEBUG)
            {
                this._gameOverReason = Reason.NONE;
            }            
        }
    }

    public enum Reason
    {
        NONE,
        TICKING_MODULE_EXPLODED,
        SOLVED,
        TIME,
        STRIKES
    }
}