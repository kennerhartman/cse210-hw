class Level
{
    private string _name;
    private int _modules;
    private int _maxStrikes;
    private int _minutes;
    private int _seconds;

    public Level(string name, int modules, int maxStrikes, int minutes, int seconds)
    {
        this._name = name;
        this._modules = modules;
        this._maxStrikes = maxStrikes;
        this._minutes = minutes;
        this._seconds = seconds;
    }

    public string GetName()
    {
        return this._name;
    }

    public int GetNumberOfModules()
    {
        return this._modules;
    }

    public int GetMaxStrikes()
    {
        return this._maxStrikes;
    }

    public int GetTimeInSeconds()
    {
        return (this._minutes * 60) + this._seconds;
    }
}