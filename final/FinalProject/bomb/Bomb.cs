class Bomb
{
    private BombState _bombState;
    private Module _selectedModule;
    
    private int _selectionIndex = 0;
    private bool _needsRedraw = true;
    private Module _lastRenderedModule;

    public Bomb(Level level)
    {
        this._bombState = new BombState(level);
    }

    public void Tick()
    {
        if (this._bombState.IsGameOver())
        {
            return;
        }

        foreach (Module module in this._bombState.GetModules())
        {
            if (module is TickingModule tickingModule && !tickingModule.IsSolved())
            {
                tickingModule.Tick();

                if (tickingModule.HasExploded())
                {
                    this._bombState.ForceGameOver(BombState.Reason.TICKING_MODULE_EXPLODED); 

                    return;
                }

                if (this._selectedModule == tickingModule || tickingModule.IsSolved())
                {
                    this._needsRedraw = true;
                }
            }
        }
    }

    public BombState GetState()
    {
        return this._bombState;
    }

    public void ProcessUserInput()
    {
        while (Console.KeyAvailable)
        {
            ConsoleKey key = Console.ReadKey(intercept: true).Key;

            if (Program.DEBUG)
            {
                if (key == ConsoleKey.F2)
                {
                    this._bombState.ForceGameOver(BombState.Reason.SOLVED);

                    return;
                }
            }

            if (this._bombState.IsGameOver())
            {
                return;
            }

            if (this._selectedModule == null)
            {
                this.HandleInput(key);
                this._needsRedraw = true;
            }
            else if (key == ConsoleKey.Escape)
            {
                this.LeaveModule();
                this._needsRedraw = true;
            }
            else
            {
                Module.ActionResult result = this._selectedModule.HandleInput(key);
                this._needsRedraw = true;

                switch (result)
                {
                    case Module.ActionResult.SOLVED:
                        this.LeaveModule();

                        break;

                    case Module.ActionResult.STRIKE:
                        SoundManager.PlayHurtSound();
                        this._bombState.IncrementStrike();

                        break;
                }
            }
        }

        if (this._selectedModule != this._lastRenderedModule)
        {
            this._needsRedraw = true;
            this._lastRenderedModule = this._selectedModule;
        }

        this.DisplayMenu();
    }

    public void DisplayMenu()
    {
        int width = Math.Max(1, Console.WindowWidth - 1);
        int height = Math.Max(3, Console.WindowHeight);

        Console.SetCursorPosition(0, 0);
        Console.Write($"{this._bombState.DisplayTime()} ");

        for (int i = 0; i < this._bombState.GetMaxStrikes(); ++i)
        {
            if (i < this._bombState.GetStrikes())
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Write("\u2716 "); // bold x
                Console.ResetColor();
            }
            else
            {
                Console.Write("\u25A1 "); // hallow square   
            }
        }

        Console.SetCursorPosition(0, 1);
        Console.Write(new string(' ', width));

        if (!this._needsRedraw)
        {
            return;
        }

        ClearBody(2, width, height);

        if (this._selectedModule == null)
        {
            List<Module> modules = this._bombState.GetModules();

            for (int i = 0; i < modules.Count; ++i)
            {
                Console.SetCursorPosition(0, 2 + i);

                bool isSelected = i == this._selectionIndex;
                bool isSolved = modules[i].IsSolved();

                if (isSolved)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write("\u25C9 ");
                }
                else
                {
                    if (isSelected)
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                    }

                    Console.Write("\u25CC ");
                }

                Console.ResetColor();

                if (isSelected)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                }

                string label = modules[i].GetName();
                int remainingWidth = Math.Max(0, width - 2);

                Console.Write(label.PadRight(remainingWidth));
                Console.ResetColor();
            }
        }
        else
        {
            Console.SetCursorPosition(0, 2);
            this._selectedModule.DisplayModule();
        }

        this._needsRedraw = false;
    }

    private static void ClearBody(int rowStart, int width, int endRow)
    {
        string blankLine = new string(' ', width);

        for (int row = rowStart; row < endRow; ++row)
        {
            Console.SetCursorPosition(0, row);
            Console.Write(blankLine);
        }
    }

    private void HandleInput(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                if (this._selectionIndex - 1 > -1)
                {
                    --this._selectionIndex;
                }

                break;

            case ConsoleKey.DownArrow:
                if (this._selectionIndex + 1 < this._bombState.GetModules().Count)
                {
                    ++this._selectionIndex;
                }

                break;

            case ConsoleKey.Enter:
                Module module = this._bombState.GetModules()[this._selectionIndex];

                if (!module.IsSolved())
                {
                    this._selectedModule = module;
                }
                
                break;
        }
    }

    private void LeaveModule()
    {
        this._selectedModule = null;
    }
}