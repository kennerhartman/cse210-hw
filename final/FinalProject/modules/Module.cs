abstract class Module
{
    public Module()
    {
    }

    public abstract string GetName();

    public abstract void DisplayModule();

    public abstract ModuleActionResult HandleInput(ConsoleKey key);

    public abstract bool IsSolved();
}   