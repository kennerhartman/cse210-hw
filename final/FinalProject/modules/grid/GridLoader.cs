using System.Text.Json;

class GridLoader
{
    private static List<Grid> _grids = new List<Grid>();
    private static string _filePath = "data/grids.json";

    private static void Load()
    {
        if (!File.Exists(_filePath))
        {
            throw new FileNotFoundException($"Grid JSON file not found at: {_filePath}");
        }

        string json = File.ReadAllText(_filePath);
        JsonDocument document = JsonDocument.Parse(json);

        _grids.Clear();

        int index = 0;

        foreach (JsonElement entry in document.RootElement.EnumerateArray())
        {
            GridPosition start = ParsePosition(entry.GetProperty("start"));
            GridPosition end = ParsePosition(entry.GetProperty("end"));
            char[][] cells = ConvertToCharGrid(entry.GetProperty("grid"), index);

            _grids.Add(new Grid(cells, start, end));

            ++index;
        }
    }

    public static Grid GetRandomGrid()
    {
        if (_grids.Count == 0)
        {
            Load();
        }

        int index = Random.Shared.Next(_grids.Count);

        return _grids[index];
    }

    private static GridPosition ParsePosition(JsonElement position)
    {
        int x = position.GetProperty("x").GetInt32();
        int y = position.GetProperty("y").GetInt32();

        return new GridPosition(x, y);
    }

    private static char[][] ConvertToCharGrid(JsonElement gridElement, int index)
    {
        int rowCount = gridElement.GetArrayLength();
        char[][] grid = new char[rowCount][];

        int row = 0;

        foreach (JsonElement rowElement in gridElement.EnumerateArray())
        {
            int columnCount = rowElement.GetArrayLength();
            grid[row] = new char[columnCount];

            int col = 0;
            
            foreach (JsonElement element in rowElement.EnumerateArray())
            {
                string cell = element.GetString();

                if (string.IsNullOrEmpty(cell))
                {
                    throw new FormatException($"Empty cell found in grid index {index} at row {row}, col {col}.");
                }

                grid[row][col] = cell[0];
                ++col;
            }

            ++row;
        }

        return grid;
    }
}