class BombState
{
    private int _strikes = 0;
    private int _maxStrikes = 3;

    private DateTime _endTime;

    private List<Module> _modules = new List<Module>();

    public BombState()
    {
        this._endTime = DateTime.Now.AddMinutes(3);

        // TODO: CHANGE TO RANDOMLY POPULATE MODULES

        this._modules.Add(
            new AsciiRuneModule()
        );

        this._modules.Add(
            new GridModule()
        );

        this._modules.Add(
            new FuseBoxModule(this)
        );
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
    }

    public int GetMaxStrikes()
    {
        return this._maxStrikes;
    }

    public bool AreAllModulesSolved()
    {
        foreach (Module module in this._modules)
        {
            if (module.IsSolved())
            {
                continue;
            }
            else
            {
                return false;
            }
        }

        return true;
    }

    private bool IsTimeExceeded()
    {
        return this._endTime - DateTime.Now <= TimeSpan.Zero;
    }

    public bool HasExploded()
    {
        return this.IsTimeExceeded() || this._strikes == this._maxStrikes;
    }
}