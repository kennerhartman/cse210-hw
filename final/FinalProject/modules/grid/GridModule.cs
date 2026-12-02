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
                    if (Program.DEBUG)
                    {
                        Console.Write(this._grid[y][x]);
                    } 
                    else
                    {
                        Console.Write('.');
                    }
                }
            }

            Console.WriteLine();
        }
    }

    public override Module.ActionResult HandleInput(ConsoleKey key)
    {
        Module.ActionResult result = Module.ActionResult.SOLVING;

        switch (key)
        {
            case ConsoleKey.UpArrow:
                result = this.MoveVertical(-1);
                break;
            case ConsoleKey.DownArrow:
                result = this.MoveVertical(1);
                break;
            case ConsoleKey.LeftArrow:
                result = this.MoveHorizontal(-1);
                break;
            case ConsoleKey.RightArrow:
                result = this.MoveHorizontal(1);
                break;
        }

        return this.IsSolved() ? Module.ActionResult.SOLVED : result;
    }

    public override bool IsSolved()
    {
        return this._playerPosition.Equals(this._goalPosition);
    }

    private Module.ActionResult MoveHorizontal(int value)
    {
        int newValue = value += this._playerPosition.GetRow();

        if (this.IsValidPosition(this._grid, this._playerPosition.GetColumn(), newValue))
        {
            this._playerPosition.SetRow(newValue);
        }
        else
        {
            return Module.ActionResult.STRIKE; // hit invalid position!
        }

        return Module.ActionResult.SOLVING;
    }

    private Module.ActionResult MoveVertical(int value)
    {
        int newValue = value += this._playerPosition.GetColumn();

        if (this.IsValidPosition(this._grid, newValue, this._playerPosition.GetRow()))
        {
            this._playerPosition.SetColumn(newValue);
        }
        else
        {
            return Module.ActionResult.STRIKE; // hit invalid position!
        }

        return Module.ActionResult.SOLVING;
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