using System;

class Program
{
    static void Main(string[] args)
    {
        AsciiRuneModule module = new AsciiRuneModule();

        Console.CursorVisible = false;

        while (true)
        {
            Console.Clear();

            module.DisplayModule();

            if (module.IsSolved())
            {
                break;
            }

            ConsoleKeyInfo info = Console.ReadKey();

            module.HandleInput(info.Key);
        }

        Console.CursorVisible = true;
    }
}