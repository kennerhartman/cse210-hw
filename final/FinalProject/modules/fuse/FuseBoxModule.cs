class FuseBoxModule : Module
{
    private readonly byte _initialBits = 0b0000_0000;
    private byte _bits = 0b0000_0000;

    private BombState _bombState;
    private FuseType _fuseType;

    private int _selectPosition = 0;

    // is need to ensure that the IsSolved doesn't return false after a condition changes from another module
    private bool _isSolved = false; 

    public FuseBoxModule(BombState bombState)
    {
        this._bombState = bombState;

        Random random = new Random();

        this._initialBits ^= (byte)random.Next(256);
        this._bits = this._initialBits;

        int fuseTypeIndex = random.Next(3);

        switch (fuseTypeIndex)
        {
            case 0:
                this._fuseType = FuseType.FUSE_A;
                break;
            case 1:
                this._fuseType = FuseType.FUSE_B;
                break;
            case 2:
                this._fuseType = FuseType.FUSE_C;
                break;
        }

        Console.WriteLine($"{this._bits:B8}");
    }

    public override string GetName()
    {
        return "Fuse Box Module";
    }

    public override void DisplayModule()
    {
        for (int i = 7; i >= 0; --i)
        {
            int bit = this.ReadBit(this._bits, i) ? 1 : 0;

            if (this._selectPosition == i)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
            }

            Console.Write($"[{bit}] ");

            Console.ResetColor();
        }

        Console.Write("\n\n");
        Console.WriteLine(this._fuseType.ToString());
    }

    public override Module.ActionResult HandleInput(ConsoleKey key)
    {
        if (key == ConsoleKey.Enter)
        {
            this._isSolved = this._isSolved || this.IsConditionSatisfied();

            if (!this._isSolved)
            {
                this._bits = this._initialBits;
            }

            return this._isSolved ? Module.ActionResult.SOLVED : Module.ActionResult.STRIKE;
        }

        switch (key)
        {
            case ConsoleKey.LeftArrow:
                if (this._selectPosition + 1 < 8)
                {
                    this._selectPosition += 1;
                }
                
                break;
            case ConsoleKey.RightArrow:
                if (this._selectPosition - 1 >= 0)
                {
                    this._selectPosition -= 1;
                }
                
                break;
            
            case ConsoleKey.UpArrow or ConsoleKey.DownArrow:
                this.FlipBit(this._selectPosition);
                
                break;
        }

        return Module.ActionResult.SOLVING;
    }

    public override bool IsSolved()
    {
        return this._isSolved;
    }

    private bool IsConditionSatisfied()
    {
        int flippedInitialBits = this.NumberOfFlippedBits(this._initialBits);

        switch (this._fuseType)
        {
            case FuseType.FUSE_A:
                if (flippedInitialBits > 3)
                {
                    return this.NumberOfFlippedBits(this._bits) == 3 && !this.ReadBit(this._bits, 0) && !this.ReadBit(this._bits, 4);
                }
                else if (flippedInitialBits % 2 == 1)
                {
                    return this.NumberOfFlippedBits(this._bits) == 3 && this.ReadBit(this._bits, 2);
                } 
                else
                {
                    return this.NumberOfFlippedBits(this._bits) == 2 && this.ReadBit(this._bits, 0);
                }
            case FuseType.FUSE_B:
                if (this._bombState.GetStrikes() >= 1)
                {
                    string time = this._bombState.DisplayTime();
                    int colonIndex = time.LastIndexOf(':');
                    string secondsPart = colonIndex >= 0 ? time[(colonIndex + 1)..].Trim() : time.Trim();

                    bool isSecondsEven = int.TryParse(secondsPart, out int seconds) && seconds % 2 == 0;
                    bool hasEvenOnesFlipped = this.NumberOfFlippedBits(this._bits) % 2 == 0;
                    bool isIndexFourSet = this.ReadBit(this._bits, 4);

                    return isSecondsEven && hasEvenOnesFlipped && isIndexFourSet;
                }
                else if (this.ReadBit(this._initialBits, 0))
                {
                    return this.NumberOfFlippedBits(this._bits) == 3 && !this.ReadBit(this._bits, 1);
                }
                else
                {
                    return this.NumberOfFlippedBits(this._bits) == 2 && this.ReadBit(this._bits, 3);
                }
            case FuseType.FUSE_C:
                if (this.ReadBit(this._initialBits, 0) == this.ReadBit(this._initialBits, 7))
                {
                    return this._bits == 0b0010_0100;
                }
                else if (this.ReadBit(this._initialBits, 2) && this.ReadBit(this._initialBits, 5))
                {
                    return this._bits == 0b1010_1010;
                }
                else
                {
                    return this._bits == 0b0101_0010;
                }
        }

        return false;
    }

    private void FlipBit(int index)
    {
        this._bits ^= (byte) (1 << index);
    }

    private bool ReadBit(byte bits, int index)
    {
        return ((bits >> index) & 1) == 1;
    }

    private int NumberOfFlippedBits(byte bits)
    {
        int count = 0;
        
        for (int i = 0; i < 8; ++i)
        {
            if (this.ReadBit(bits, i))
            {
                ++count;
            }
        }
        
        return count;
    }

    private enum FuseType
    {
        FUSE_A,
        FUSE_B,
        FUSE_C
    }
}