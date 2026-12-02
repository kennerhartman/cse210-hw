using System.Text.Json;
using System.Text.Json.Nodes;

class LevelLoader
{
    private static readonly string _directoryPath = "data/levels";

    private static List<Level> _levels = new List<Level>();

    public static void Load()
    {
        _levels.Clear();
        
        DirectoryInfo directory = new DirectoryInfo(_directoryPath);

        foreach (FileInfo file in directory.EnumerateFiles())
        {
            string json = File.ReadAllText(file.FullName);
            JsonDocument document = JsonDocument.Parse(json);
            JsonElement root = document.RootElement;

            string name = root.GetProperty("name").GetString();
            bool solved = root.GetProperty("solved").GetBoolean();
            string previousLevel = root.GetProperty("previous_level").GetString();
            int maxStrikes = root.GetProperty("max_strikes").GetInt32();
            
            JsonElement modulesRoot = root.GetProperty("modules");
            int amountOfModules = modulesRoot.GetProperty("amount").GetInt32();

            List<Module.Type> moduleTypes = new List<Module.Type>();
            
            foreach (JsonElement e in modulesRoot.GetProperty("types").EnumerateArray())
            {
                Module.Type moduleType = Enum.Parse<Module.Type>(e.GetString().ToUpper());

                moduleTypes.Add(moduleType);
            }
            
            JsonElement time = root.GetProperty("time");
            int minutes = time.GetProperty("minutes").GetInt32();
            int seconds = 0;
            
            if (time.TryGetProperty("seconds", out JsonElement element))
            {
                seconds = element.GetInt32();
            }

            _levels.Add(
                new Level(
                    name, 
                    solved,
                    previousLevel,
                    amountOfModules, 
                    moduleTypes,
                    maxStrikes, 
                    minutes, 
                    seconds
                )
            );
        }

        _levels.Sort((a, b) => string.Compare(a.GetName(), b.GetName(), StringComparison.Ordinal));
    }

    public static List<Level> GetLevels()
    {
        return _levels;
    }

    public static void MarkLevelSolved(Level level)
    {
        DirectoryInfo directory = new DirectoryInfo(_directoryPath);

        FileInfo file = directory.EnumerateFiles().FirstOrDefault((file) =>
        {
            return file.Name == level.GetFileName();
        });

        if (file != null)
        {
            string filePath = file.FullName;

            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                JsonNode root = JsonNode.Parse(json);

                if (root != null)
                {
                    root["solved"] = true;

                    var options = new JsonSerializerOptions { WriteIndented = true, IndentSize = 4 };
                    File.WriteAllText(filePath, root.ToJsonString(options));
                }
            }
        }

        Load();
    }
}