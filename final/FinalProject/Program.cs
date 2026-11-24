using System;

class Program
{
    static void Main(string[] args)
    {
        FuseBoxModule module = new FuseBoxModule();

        Console.CursorVisible = false;

        while (true)
        {
            Console.Clear();

            module.DisplayModule();

            // if (module.IsSolved())
            // {
            //     break;
            // }

            ConsoleKeyInfo info = Console.ReadKey();

            ModuleActionResult result = module.HandleInput(info.Key);

            if (result == ModuleActionResult.SOLVED)
            {
                break;
            }
        }

        Console.CursorVisible = true;
    }
}

enum ModuleActionResult
{
    SOLVING,
    SOLVED,
    STRIKE
}