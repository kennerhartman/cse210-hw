class Program
{
    static void Main(string[] args)
    {
        BombState state = new BombState();
        Bomb bomb = new Bomb(state);

        Console.CursorVisible = false;
        Console.Clear(); 

        while (true)
        {
            bomb.ProcessUserInput();

            if (bomb.GameOver())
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