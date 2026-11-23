using System;

class Program
{
    static void Main(string[] args)
    {
        Module module = new GridModule();

        while (true)
        {
            module.DisplayModule();

            if (module.IsSolved())
            {
                break;
            }

            ConsoleKeyInfo info = Console.ReadKey();

            module.HandleInput(info.Key);
        }
    }
}