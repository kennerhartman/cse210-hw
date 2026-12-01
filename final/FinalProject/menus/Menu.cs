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
            if (i == this._selectionIndex)
            {
                Console.ForegroundColor = ConsoleColor.Blue;

                Console.Write("> ");
            }

            Console.WriteLine(this._entries[i].GetDisplayText());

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
                    this._selectionIndex -= 1;
                }

                break;

            case ConsoleKey.DownArrow:
                if (this._selectionIndex + 1 < entryCount)
                {
                    this._selectionIndex += 1;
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

        public Entry(string name, Func<Menu.Type> action)
        {
            this._name = name;
            this._action = action;
        }
        
        public string GetDisplayText()
        {
            return this._name;
        }

        public Menu.Type RunAction()
        {
            return this._action.Invoke();
        }
    }

    public enum Type {
        START_MENU,
        LEVEL_SELECTOR,
        QUIT
    }
}