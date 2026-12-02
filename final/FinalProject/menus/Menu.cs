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

    protected void RebuildEntryList()
    {
        this._entries.Clear();
        this._entries = this.BuildEntries();
        this._selectionIndex = 0;
        this._selectionIndex = this.GetFirstAvailableEntryIndex();
    }
    
    protected virtual void DisplayHeader()
    {
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns>The menu that should be displayed.</returns>
    public virtual Menu.Type DisplayMenu()
    {
        Console.Clear();
        
        this.DisplayHeader();

        for (int i = 0; i < this._entries.Count; i++)
        {
            bool isSelectable = this._entries[i].IsSelectable();
            bool isSelected = i == this._selectionIndex;

            if (!isSelectable)
            {
                Console.ForegroundColor = ConsoleColor.DarkGray;
            }
            else if (isSelected)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
            }

            Console.Write(isSelected && isSelectable ? "> " : "  ");

            Console.WriteLine(
                isSelectable ? this._entries[i].GetDisplayText() : $"{this._entries[i].GetDisplayText()} (Locked)"
            );

            Console.ResetColor();
        }

        return this.ProcessUserInput();
    }
    
    private Menu.Type ProcessUserInput()
    {
        ConsoleKey key = Console.ReadKey(intercept: true).Key;
        
        return this.ProcessUserInput(key);
    }

    protected virtual Menu.Type ProcessUserInput(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.UpArrow:
                for (int index = this._selectionIndex - 1; index >= 0; --index)
                {
                    if (this._entries[index].IsSelectable())
                    {
                        this._selectionIndex = index;

                        break;
                    }
                }

                break;

            case ConsoleKey.DownArrow:
                this._selectionIndex = this.GetNextAvailableEntryIndex(1);

                break;

            case ConsoleKey.Enter:
                if (this._selectionIndex >= 0 && this._selectionIndex < this._entries.Count() && this._entries[this._selectionIndex].IsSelectable())
                {
                    return this._entries[this._selectionIndex].RunAction();
                }

                break;
        }

        return this.GetMenuType();
    }

    private int GetNextAvailableEntryIndex(int value)
    {
        int entryCount = this._entries.Count;

        int i = this._selectionIndex + value;
        
        while (i < entryCount)
        {
            if (this._entries[i].IsSelectable())
            {
                return i;
            }

            i += value;
        }

        return this._selectionIndex;
    }

    private int GetFirstAvailableEntryIndex()
    {
        int entryCount = this._entries.Count;

        for (int i = 0; i < entryCount; ++i)
        {
            if (this._entries[i].IsSelectable())
            {
                return i;
            }
        }

        return 0;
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
            return Program.DEBUG || this._isSelectable;
        }
    }

    public enum Type {
        START_MENU,
        LEVEL_SELECTOR,
        QUIT
    }
}