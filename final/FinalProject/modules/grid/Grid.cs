class Grid
{
    char[][] _grid;
    GridPosition _startPosition;
    GridPosition _endPosition;

    public Grid(char[][] grid, GridPosition startPosition, GridPosition endPosition)
    {
        this._grid = grid;
        this._startPosition = startPosition;
        this._endPosition = endPosition;
    }

    public char[][] GetGrid()
    {
        return this._grid;
    }

    public GridPosition GetStartPosition()
    {
        return this._startPosition;
    }

    public GridPosition GetEndPosition()
    {
        return this._endPosition;
    }
}