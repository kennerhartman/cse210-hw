class StartMenu
{
    private BombState.Reason _gameOverReason = BombState.Reason.NONE;

    public bool DisplayMenu()
    {
        if (this._gameOverReason != BombState.Reason.NONE)
        {
            this.PrintGameOverReason(this._gameOverReason);
        }

        Console.WriteLine("Menu Options:");
        
        Console.WriteLine("1. Start New Game");
        Console.WriteLine("2. Quit");

        Console.Write("\nSelect a choice from the menu: ");
        
        string response = Console.ReadLine();

        if (int.TryParse(response, out int option))
        {
            return this.ProcessUserInput(option);
        } 
        else
        {
            Console.Clear();

            Console.WriteLine($"'{response}' is not a valid option!\n");
        }

        return false;
    }

    public bool ProcessUserInput(int response)
    {
        Console.Clear();

        switch (response)
        {
            case 1:
                this.StartGame();

                return false;

            case 2:
                Console.Write("Are you sure you want to quit? (y/n): ");
                string answer = Console.ReadLine();

                if (answer == "n")
                {
                    Console.Clear();
                } 
                else
                {
                    return true;
                }

                break;
        }

        return false;
    }

    private void StartGame()
    {
        this._gameOverReason = BombState.Reason.NONE;

        BombState state = new BombState();
        Bomb bomb = new Bomb(state);

        Console.CursorVisible = false;
        Console.Clear(); 

        while (true)
        {
            bomb.ProcessUserInput();

            if (bomb.GetState().IsGameOver())
            {
                this._gameOverReason = bomb.GetState().GetGameOverReason();

                break;
            }
        }

        Console.CursorVisible = true;
        Console.Clear();
    }

    private void PrintGameOverReason(BombState.Reason reason)
    {
        switch (reason)
        {
            case BombState.Reason.SOLVED: 
                Console.WriteLine("Game over! You solved all modules!");
                
                break;
            case BombState.Reason.TIME: 
                Console.WriteLine("Game over! You ran out of time!");
                
                break;
            case BombState.Reason.STRIKES: 
                Console.WriteLine("Game over! You got too many strikes!");
                
                break;
        }

        Console.WriteLine();
    }
}