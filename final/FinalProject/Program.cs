class Program
{
    public static readonly bool DEBUG = false;

    static void Main(string[] args)
    {
        StartMenu menu = new StartMenu();

        while (true)
        {
            bool shouldExit = menu.DisplayMenu();

            if (shouldExit)
            {                
                break;
            }
        }

        Console.Clear();
    }
}

enum ModuleActionResult
{
    SOLVING,
    SOLVED,
    STRIKE
}