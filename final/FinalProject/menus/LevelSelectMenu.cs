class LevelSelectMenu : Menu
{    
    public override Menu.Type GetMenuType()
    {
        return Menu.Type.LEVEL_SELECTOR;
    }

    public override List<Entry> BuildEntries()
    {
        if (LevelLoader.GetLevels().Count() == 0)
        {
            LevelLoader.Load();
        }
        
        List<Entry> entries = new List<Entry>();

        foreach (Level level in LevelLoader.GetLevels())
        {
            entries.Add(
                new Entry(level.GetName(), () =>
                    {
                        this.StartGame(level);
                        
                        return Menu.Type.START_MENU;
                    }
                )
            );
        }

        entries.Add(
            new Entry("Back", () => Menu.Type.START_MENU)
        );
        
        return entries;
    }

    private void StartGame(Level level)
    {
        BombState state = new BombState();
        Bomb bomb = new Bomb(state);

        Console.Clear(); 

        while (true)
        {
            bomb.ProcessUserInput();

            if (bomb.GetState().IsGameOver())
            {
                Console.Clear();

                this.PrintGameOverReason(bomb.GetState().GetGameOverReason());

                while (Console.ReadKey(intercept: true).Key != ConsoleKey.Enter)
                {
                }

                break;
            }
        }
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

        Console.WriteLine("\nPress 'Enter' to continue...");
    }
}