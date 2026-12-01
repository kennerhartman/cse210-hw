#nullable enable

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
            bool isSelectable = false;

            Level? previousLevel = level.GetPreviousLevel();

            if (previousLevel == null)
            {
                isSelectable = true;
            } 
            else
            {
                isSelectable = previousLevel.IsSolved();    
            }
            
            entries.Add(
                new Entry(
                    level.GetName(), 
                    () =>
                    {
                        this.StartGame(level);
                        
                        return Menu.Type.START_MENU;
                    },
                    isSelectable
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
        Bomb bomb = new Bomb(level);

        Console.Clear(); 

        while (true)
        {
            bomb.ProcessUserInput();

            if (bomb.GetState().IsGameOver())
            {
                Console.Clear();

                BombState.Reason reason = bomb.GetState().GetGameOverReason();

                if (reason == BombState.Reason.SOLVED)
                {
                    LevelLoader.MarkLevelSolved(level);
                }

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