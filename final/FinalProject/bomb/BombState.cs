class BombState
{
    private int _strikes = 0;
    private int _maxStrikes = 3;
    private Reason _gameOverReason = Reason.NONE;

    private DateTime _endTime;

    private List<Module> _modules = new List<Module>();

    public BombState()
    {
        this._endTime = DateTime.Now.AddMinutes(3);

        Random random = new Random();

        int amountOfModules = random.Next(3, 6);

        for (int i = 0; i < amountOfModules; ++i)
        {
            int moduleType = random.Next(3);

            Module module = moduleType switch
            {
                0 => new AsciiRuneModule(),
                1 => new GridModule(),
                _ => new FuseBoxModule(this)
            };

            this._modules.Add(module);
        }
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
            this._gameOverReason = Reason.NONE;
        }
    }

    public enum Reason
    {
        NONE,
        EXIT,
        SOLVED,
        TIME,
        STRIKES
    }
}