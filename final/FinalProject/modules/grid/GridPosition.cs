class GridPosition
{
    private int _row;
    private int _column;

    public GridPosition(int row, int column)
    {
        this._row = row;
        this._column = column;
    }

    public int GetRow()
    {
        return this._row;
    }

    public void SetRow(int value)
    {
        this._row = value;
    }

    public int GetColumn()
    {
        return this._column;
    }

    public void SetColumn(int value)
    {
        this._column = value;
    }

    public override bool Equals(object obj)
    {
        return obj is GridPosition other && this._row == other._row && this._column == other._column;
    }
    
    public override int GetHashCode()
    {
        return HashCode.Combine(this._row, this._column);
    }
}