abstract class TickingModule : Module {
    protected int _ticks;

    public TickingModule(int startingTicks)
    {
        this._ticks = startingTicks;
    }
    
    public virtual void Tick()
    {
        if (this._ticks > 0)
        {
            this._ticks = Math.Max(0, this._ticks - 1);
        }
    }

    public virtual bool HasExploded()
    {
        return this._ticks <= 0;
    }
    
    public override bool IsSolved()
    {
        return false;
    }
}