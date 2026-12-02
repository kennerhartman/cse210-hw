#nullable enable

class Level
{
    private string _name;
    private bool _solved = false;
    private string? _previousLevel = null;
    private List<Module.Type> _moduleTypes;
    private int _numberOfModules;
    private int _maxStrikes;
    private int _minutes;
    private int _seconds;

    public Level(
        string name, 
        bool solved,
        string? previousLevel,
        int numberOfModules, 
        List<Module.Type> moduleTypes,
        int maxStrikes, 
        int minutes, 
        int seconds
    )
    {
        this._name = name;
        this._solved = solved;
        this._previousLevel = previousLevel;
        this._numberOfModules = numberOfModules;
        this._moduleTypes = moduleTypes;
        this._maxStrikes = maxStrikes;
        this._minutes = minutes;
        this._seconds = seconds;
    }

    public string GetName()
    {
        return this._name;
    }

    public int GetNumber()
    {
        string stringNumber = this.GetName().Split('-', ' ', '_', '.')[0];

        if (int.TryParse(stringNumber, out int number))
        {
            return number;
        }

        return -1;
    }

    public bool IsSolved()
    {
        return this._solved;
    }

    public string GetFileName()
    {
        this._name = this._name.Replace(".", "_");

        return $"level_{this._name}.json";
    }

    public Level? GetPreviousLevel()
    {
        return LevelLoader.GetLevels().FirstOrDefault((level) =>
        {
            if (this._previousLevel != null)
            {
                return this._previousLevel == level._name;
            }

            return false;
        });
    }

    public int GetNumberOfModules()
    {
        return this._numberOfModules;
    }

    public List<Module.Type> GetModuleTypes()
    {
        return this._moduleTypes;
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