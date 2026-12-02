class PowerModule : TickingModule
{
    private const int _maxTicks = 600; // 30 seconds (20 tps * 30 seconds = 600 ticks)

    public PowerModule() : base(PowerModule._maxTicks)
    {
    }

    public override void DisplayModule()
    {
        int barWidth = 20;
        int filled = (int)Math.Round((double)this._ticks / PowerModule._maxTicks * barWidth);
        
        string bar = new string('\u2588', filled).PadRight(barWidth, '\u2591');

        Console.WriteLine("CAPACITOR DISCHARGE");
        Console.WriteLine("Hold [Up Arrow] to recharge capacitor.");
        Console.WriteLine();
        Console.WriteLine($"Power: [{bar}] {this._ticks / 20.0:0.0}s");
    }

    public override Module.ActionResult HandleInput(ConsoleKey key)
    {
        if (key == ConsoleKey.UpArrow)
        {
            this._ticks = Math.Min(PowerModule._maxTicks, this._ticks + 4);
        }

        return Module.ActionResult.TICKING;
    }

    public override string GetName()
    {
        return "Electricity Module";
    }
}