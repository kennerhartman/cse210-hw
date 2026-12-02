#nullable enable

class LevelSelectMenu : Menu
{    
    private int _pageIndex = 0;

    protected override void DisplayHeader()
    {
        string prefix = this._pageIndex > 0 ? "[<] " : "";
        string postfix = this._pageIndex < this.GetPageCount() - 1 ? " [>]" : "";


        Console.WriteLine($"{prefix}Page {this._pageIndex + 1}/{this.GetPageCount()}{postfix}\n");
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
            if (level.GetNumber() - 1 != this._pageIndex)
            {
                continue;
            }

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

    protected override Menu.Type ProcessUserInput(ConsoleKey key)
    {
        bool rebuildEntries = false;
        int pageCount = this.GetPageCount();

        switch (key)
        {
            case ConsoleKey.LeftArrow:
                if (this._pageIndex - 1 >= 0)
                {
                    this._pageIndex -= 1;
                    rebuildEntries = true;
                }

                break;

            case ConsoleKey.RightArrow:
                if (this._pageIndex + 1 < pageCount)
                {                    
                    this._pageIndex += 1;
                    rebuildEntries = true;
                }
                
                break;
        }

        if (rebuildEntries)
        {
            this.RebuildEntryList();

            return this.GetMenuType();
        }

        return base.ProcessUserInput(key);
    }

    private int GetPageCount()
    {
        if (LevelLoader.GetLevels().Count() == 0)
        {
            LevelLoader.Load();
        }

        int maxPages = 0;

        foreach (Level level in LevelLoader.GetLevels())
        {
            int levelNumber = level.GetNumber();

            if (levelNumber > maxPages)
            {
                maxPages = levelNumber;
            }
        }

        return Math.Max(1, maxPages);
    }

    private void StartGame(Level level)
    {
        Bomb bomb = new Bomb(level);
        Console.Clear();
        bomb.DisplayMenu();

        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        long nextTick = 100;

        while (!bomb.GetState().IsGameOver())
        {
            bomb.ProcessUserInput();

            if (stopwatch.ElapsedMilliseconds >= nextTick)
            {
                nextTick += 100;
                bomb.Tick();
                bomb.DisplayMenu();
            }
            else
            {
                Thread.Sleep(5);
            }
        }

        Console.Clear();

        BombState.Reason reason = bomb.GetState().GetGameOverReason();

        if (reason == BombState.Reason.SOLVED)
        {
            LevelLoader.MarkLevelSolved(level);
        }

        this.PrintGameOverReason(reason);

        while (Console.ReadKey(intercept: true).Key != ConsoleKey.Enter)
        {
        }
    }

    private void PrintGameOverReason(BombState.Reason reason)
    {
        switch (reason)
        {
            case BombState.Reason.SOLVED: 
                SoundManager.PlayGameWinSound();
                Console.WriteLine("Game over! You solved all modules!");
                
                break;
            case BombState.Reason.TIME: 
                SoundManager.PlayExplosionSound();
                Console.WriteLine("Game over! You ran out of time!");
                
                break;
            case BombState.Reason.STRIKES: 
                SoundManager.PlayExplosionSound();
                SoundManager.PlayGameOverSound();
                Console.WriteLine("Game over! You got too many strikes!");
                
                break;
            case BombState.Reason.TICKING_MODULE_EXPLODED:
                SoundManager.PlayExplosionSound();
                Console.WriteLine("Game over! You did not keep up on the ticking module(s)!");
                
                break;
        }

        Console.WriteLine("\nPress 'Enter' to continue...");
    }

    public override Menu.Type GetMenuType()
    {
        return Menu.Type.LEVEL_SELECTOR;
    }
}