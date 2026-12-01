class Program
{
    public static readonly bool DEBUG = false;

    static void Main(string[] args)
    {
        Console.CursorVisible = false;

        Menu menu = new StartMenu();

        bool loop = true;

        while (loop)
        {
            Menu.Type newType = menu.DisplayMenu();

            if (newType != menu.GetMenuType() || newType == Menu.Type.QUIT)
            {
                switch (newType)
                {
                    case Menu.Type.START_MENU:
                        menu = new StartMenu();
                        break;

                    case Menu.Type.LEVEL_SELECTOR:
                        menu = new LevelSelectMenu();
                        break;

                    case Menu.Type.QUIT:
                        Console.Clear();
                        
                        Console.Write("Are you sure you want to quit? (y/n): ");
                        string answer = Console.ReadLine();

                        if (answer.ToLower() == "y")
                        {
                            loop = false;
                        }

                        break;
                }   
            }
        }

        Console.CursorVisible = true;
        Console.Clear();
    }
}

enum ModuleActionResult
{
    SOLVING,
    SOLVED,
    STRIKE
}