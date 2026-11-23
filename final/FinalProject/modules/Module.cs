abstract class Module
{
    public Module()
    {
    }

    public abstract void DisplayModule();

    public abstract void HandleInput(ConsoleKey key);

    public abstract bool IsSolved();
}   