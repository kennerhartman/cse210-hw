class GridModule : Module
{
    private char[][] _grid;

    private int _gridSize = 5;

    private GridPosition _playerPosition;
    private GridPosition _goalPosition;

    public GridModule() {
        Grid grid = GridLoader.GetRandomGrid();

        this._grid = grid.GetGrid();
        this._playerPosition = grid.GetStartPosition();
        this._goalPosition = grid.GetEndPosition();
    }

    public override string GetName()
    {
        return "Grid Module";
    }

    public override void DisplayModule()
    {
        for (int y = 0; y < this._grid.Length; y++)
        {
            for (int x = 0; x < this._grid[y].Length; x++)
            {
                if (x == this._playerPosition.GetRow() && y == this._playerPosition.GetColumn())
                {
                    Console.Write('@');
                } 
                else if (x == this._goalPosition.GetRow() && y == this._goalPosition.GetColumn())
                {
                    Console.Write('X');
                }
                else
                {
                    Console.Write(this._grid[y][x]);
                }
            }

            Console.WriteLine();
        }
    }

    public override ModuleActionResult HandleInput(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                this.MoveVertical(-1);
                break;
            case ConsoleKey.DownArrow:
                this.MoveVertical(1);
                break;
            case ConsoleKey.LeftArrow:
                this.MoveHorizontal(-1);
                break;
            case ConsoleKey.RightArrow:
                this.MoveHorizontal(1);
                break;
        }

        return this.IsSolved() ? ModuleActionResult.SOLVED : ModuleActionResult.SOLVING;
    }

    public override bool IsSolved()
    {
        return this._playerPosition.Equals(this._goalPosition);
    }

    private void MoveHorizontal(int value)
    {
        int newValue = value += this._playerPosition.GetRow();

        if (this.IsValidPosition(this._grid, this._playerPosition.GetColumn(), newValue))
        {
            this._playerPosition.SetRow(newValue);
        }
    }

    private void MoveVertical(int value)
    {
        int newValue = value += this._playerPosition.GetColumn();

        if (this.IsValidPosition(this._grid, newValue, this._playerPosition.GetRow()))
        {
            this._playerPosition.SetColumn(newValue);
        }
    }

    private bool IsValidPosition(in char[][] grid, in int column, in int row)
    {
        if ((column < 0 || column >= this._gridSize) || (row < 0 || row >= this._gridSize) || (grid[column][row] == '#'))
        {
            return false;
        }

        return true;
    }
}