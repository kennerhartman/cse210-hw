using System.Runtime.InteropServices;

abstract class Menu
{
    protected int _selectionIndex = 0;
    private List<Entry> _entries;

    public Menu()
    {
        this._entries = this.BuildEntries();
    }

    public abstract Menu.Type GetMenuType();

    public abstract List<Menu.Entry> BuildEntries();
    
    /// <summary>
    /// 
    /// </summary>
    /// <returns>The menu that should be displayed.</returns>
    public virtual Menu.Type DisplayMenu()
    {
        Console.Clear();

        for (int i = 0; i < this._entries.Count(); i++)
        {
            if (!this._entries[i].IsSelectable())
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
            }
            else if (i == this._selectionIndex)
            {
                if (this._entries[i].IsSelectable())
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                }

                Console.Write("> ");
            }

            Console.WriteLine(
                this._entries[i].IsSelectable() ? this._entries[i].GetDisplayText() : $"{this._entries[i].GetDisplayText()} (Locked)"
            );

            Console.ResetColor();
        }

        return this.ProcessUserInput();
    }
    
    protected virtual Menu.Type ProcessUserInput()
    {
        ConsoleKey key = Console.ReadKey(intercept: true).Key;

        int entryCount = this._entries.Count();

        switch (key)
        {
            case ConsoleKey.UpArrow:
                if (this._selectionIndex - 1 > -1)
                {
                    int index = this._selectionIndex - 1;
                    
                    while (index > -1)
                    {
                        Entry entry = this._entries[index];

                        if (!entry.IsSelectable())
                        {
                            --index;
                        }
                        else
                        {
                            break;
                        }
                    }

                    this._selectionIndex = index;
                }

                break;

            case ConsoleKey.DownArrow:
                if (this._selectionIndex + 1 < entryCount)
                {
                    int index = this._selectionIndex + 1;
                    
                    while (index > -1)
                    {
                        Entry entry = this._entries[index];

                        if (!entry.IsSelectable())
                        {
                            ++index;
                        }
                        else
                        {
                            break;
                        }
                    }

                    this._selectionIndex = index;
                }

                break;

            case ConsoleKey.Enter:
                return this._entries[this._selectionIndex].RunAction();
        }
        
        return this.GetMenuType();
    }

    public class Entry
    {
        private string _name;
        private Func<Menu.Type> _action;
        private bool _isSelectable;

        public Entry(string name, Func<Menu.Type> action, bool isSelectable)
        {
            this._name = name;
            this._action = action;
            this._isSelectable = isSelectable;
        }
        
        public Entry(string name, Func<Menu.Type> action) : this(name, action, true)
        {
        }
        
        public string GetDisplayText()
        {
            return this._name;
        }

        public Menu.Type RunAction()
        {
            return this._action.Invoke();
        }

        public bool IsSelectable()
        {
            return this._isSelectable;
        }
    }

    public enum Type {
        START_MENU,
        LEVEL_SELECTOR,
        QUIT
    }
}