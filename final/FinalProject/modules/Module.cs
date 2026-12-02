abstract class Module
{
    public Module()
    {
    }

    public abstract string GetName();

    public abstract void DisplayModule();

    public abstract Module.ActionResult HandleInput(ConsoleKey key);

    public abstract bool IsSolved();

    public enum ActionResult
    {
        TICKING,
        SOLVING,
        SOLVED,
        STRIKE
    }

    public enum Type
    {
        GRID,
        ASCII_RUNE,
        FUSE_BOX,
        POWER
    }
}   