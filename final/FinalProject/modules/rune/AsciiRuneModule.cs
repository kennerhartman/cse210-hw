class AsciiRuneModule : Module
{
    private int _runeIndex;
    private char[][] _runes =
    [
        ['@', '%', '!', '^', '&'],
        ['#', '*', '(', '$', ')'],
        ['!', '(', '%', ')', '@'],
        ['^', '$', '&', '#', '*']
    ];

    private string _runeToSolve;

    private int _insertPosition = 0;
    private char[] _inputtedRunes = {' ', ' ', ' ', ' '};

    public AsciiRuneModule()
    {
        Random random = new Random();

        this._runeIndex = random.Next(this._runes.Length);

        char[] runes = this._runes[this._runeIndex]
            .OrderBy(_ => random.Next())
            .Take(4)
            .ToArray();

        this._runeToSolve = new string(runes);
    }

    public override void DisplayModule()
    {
        Console.CursorVisible = false;

        Console.WriteLine($"{this._runeToSolve[0]}{this._runeToSolve[1]}");
        Console.WriteLine($"{this._runeToSolve[2]}{this._runeToSolve[3]}\n");

        for (int i = 0; i < this._runeToSolve.Length; i++)
        {
            if (i == this._insertPosition)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
            }

            char value = this._inputtedRunes[i];

            Console.Write($"[{value}] ");

            Console.ResetColor();
        }

        if (Program.DEBUG)
        {
            Console.Write("\n\n");
            Console.WriteLine(this.RuneOrdered());
        }
    }

    public override string GetName()
    {
        return "Ascii Rune Module";
    }

    public override Module.ActionResult HandleInput(ConsoleKey key)
    {
        if (key == ConsoleKey.Backspace)
        {
            if (this._insertPosition > 0)
            {
                this._insertPosition -= 1;

                this._inputtedRunes[this._insertPosition] = ' ';
            }
        }
        
        int? slotIndex = key switch
        {
            ConsoleKey.D1 or ConsoleKey.NumPad1 => 0,
            ConsoleKey.D2 or ConsoleKey.NumPad2 => 1,
            ConsoleKey.D3 or ConsoleKey.NumPad3 => 2,
            ConsoleKey.D4 or ConsoleKey.NumPad4 => 3,
            _ => null
        };

        if (slotIndex is null)
        {
            return Module.ActionResult.SOLVING;
        }

        char value = this._runeToSolve[slotIndex.Value];

        this._inputtedRunes[this._insertPosition] = value;

        this._insertPosition += 1;

        if (this._insertPosition == 4)
        {
            if (!this.IsSolved())
            {
                Array.Fill(this._inputtedRunes, ' ');
                this._insertPosition = 0;

                return Module.ActionResult.STRIKE;
            } 
            else
            {
                return Module.ActionResult.SOLVED;
            }
        }

        return Module.ActionResult.SOLVING;
    }

    public override bool IsSolved()
    {
        return this.RuneOrdered().SequenceEqual(this._inputtedRunes);
    }

    public char[] RuneOrdered() {
        char[] values = this._runeToSolve.ToArray();
        char[] column = this._runes[this._runeIndex];
        
        SortedDictionary<int, char> orderedValues = new SortedDictionary<int, char>();

        for (int i = 0; i < values.Length; ++i)
        {
            char value = values[i];
            int indexOfChar = column.IndexOf(value);

            orderedValues.Add(indexOfChar, value);
        }

        char[] result = new char[orderedValues.Count];

        int index = 0;

        foreach (char ch in orderedValues.Values)
        {
            result[index] = ch;
            
            ++index;
        }
        
        return result;
    }
}