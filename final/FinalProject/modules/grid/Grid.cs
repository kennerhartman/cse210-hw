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
        return new GridPosition(this._startPosition.GetRow(), this._startPosition.GetColumn());
    }

    public GridPosition GetEndPosition()
    {
        return this._endPosition;
    }
}