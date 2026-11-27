class FuseBoxModule : Module
{
    private readonly byte _initialBits = 0b0_0000; // TODO: change to be 8 bits
    private byte _bits = 0b0_0000;

    private FuseType _fuseType = FuseType.FUSE_A; // TODO: randomize

    private int _selectPosition = 0;

    public FuseBoxModule()
    {
        Random random = new Random();

        this._initialBits ^= (byte)random.Next(32);
        this._bits = this._initialBits;

        Console.WriteLine($"{this._bits:B8}");
    }

    public override string GetName()
    {
        return "Fuse Box Module";
    }

    public override void DisplayModule()
    {
        for (int i = 0; i < 5; ++i)
        {
            int bit = this.ReadBit(this._bits, i) ? 1 : 0;

            if (this._selectPosition == i)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
            }

            Console.Write($"[{bit}] ");

            Console.ResetColor();
        }
    }

    public override ModuleActionResult HandleInput(ConsoleKey key)
    {
        if (key == ConsoleKey.Enter)
        {
            bool isSolved = this.IsSolved();

            if (!isSolved)
            {
                this._bits = this._initialBits;
            }

            return isSolved ? ModuleActionResult.SOLVED : ModuleActionResult.STRIKE;
        }

        switch (key)
        {
            case ConsoleKey.LeftArrow:
                if (this._selectPosition - 1 >= 0)
                {
                    this._selectPosition -= 1;
                }
                
                break;
            case ConsoleKey.RightArrow:
                if (this._selectPosition + 1 < 5)
                {
                    this._selectPosition += 1;
                }
                
                break;
            
            case ConsoleKey.UpArrow or ConsoleKey.DownArrow:
                this.FlipBit(this._selectPosition);
                
                break;
        }

        return ModuleActionResult.SOLVING;
    }

    public override bool IsSolved()
    {
        return this.IsConditionSatisfied();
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
                // TODO: If there is at least one strike, wait until remaining seconds are even and make 
                  // index 4 equal to 1 with an even number of 1s.
                // ELSE: If index 0 is 1, make three 1s total with index 1 set to 0.                  
                // OTHERWISE: Make two 1s total, with index 3 set to 1.
                
                break;
            case FuseType.FUSE_C:
                if (this.ReadBit(this._initialBits, 0) == this.ReadBit(this._initialBits, 4))
                {
                    return this._bits == 0b0_0100;
                } 
                else if (this.ReadBit(this._initialBits, 1) && this.ReadBit(this._initialBits, 3))
                {
                    return this._bits == 0b1_0101;
                } 
                else
                {
                    return this._bits == 0b0_1010;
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
        
        for (int i = 0; i < 5; ++i)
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