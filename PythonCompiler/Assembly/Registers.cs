namespace PythonCompiler.Assembly;

public class Location
{
}

public class Register : Location
{
    public Register(string name)
    {
        Name = name;
    }
    
    public Register(string name, Instructions.Size size)
    {
        Name = name;
        Size = size;
    }

    public string Name { get; }
    public Instructions.Size Size { get; } = Instructions.Sizes.QWord;

    public override string ToString() => Name;

    public override bool Equals(object? obj)
    {
        return obj is Register otherReg && otherReg.Name == Name;
    }
}

public class MemoryLocation : Location
{
    public MemoryLocation(Location baseLocation, int offset)
    {
        Base = baseLocation;
        Offset = offset;
    }

    public MemoryLocation(string dataLabel)
    {
        DataLabel = dataLabel;
    }

    public string? DataLabel;
    public Location? Base;
    public int Offset;
    
    public override string ToString()
    {
        if (Base != null)
        {
            
            return $"[{Base}{(Offset == 0 ? "" : Offset > 0 ? "+" + Offset : Offset)}]";
        }
        if (DataLabel != null)
        {
            return $"[{DataLabel}]";
        }

        throw new Exception();
    }

    public override bool Equals(object? obj)
    {
        if (obj is MemoryLocation otherAddr)
        {
            if (DataLabel != null) return otherAddr.DataLabel == DataLabel;
            //TODO: Check base location too
            return otherAddr.Offset == Offset;
        }
        else
        {
            return false;
        }
    }
}

public static class Registers
{
    #region SpecialPurpose
    
    // Points to the base of the current stack frame
    public static Register FramePointer_RBP = new("rbp");
    
    // Points to the top of the current stack frame
    public static Register StackPointer_RSP = new("rsp");
    
    // Return
    public static Register RAX = new("rax");
    public static Register EAX => new("eax", Instructions.Sizes.DWord);
    
    // First int arg
    public static Register RDI => new("rdi");
    public static Register EDI => new("edi", Instructions.Sizes.DWord);
    
    // Second int arg
    public static Register RSI => new("rsi");
    public static Register ESI => new("esi", Instructions.Sizes.DWord);
    
    // Third int arg
    public static Register RDX => new("rdx");
    public static Register EDX => new("edx", Instructions.Sizes.DWord);

    // Fourth int arg, loop counter
    public static Register RCX => new("rcx");
    public static Register ECX = new("ecx", Instructions.Sizes.DWord);
    public static Register CL => new("cl", Instructions.Sizes.Byte);
    
    // Fifth int arg
    public static Register R8 => new("r8");
    public static Register R8d => new("r8d", Instructions.Sizes.DWord);

    // Sixth int arg
    public static Register R9 => new("r9");
    public static Register R9d => new("r9d", Instructions.Sizes.DWord);
    
    #endregion

    #region GeneralPurpose

    public static Register RBX => new("rbx");
        
    #region CalleeOwned
    
    public static Register R10 => new("r10");
    public static Register R10d => new("r10d", Instructions.Sizes.DWord);
    public static Register R11 => new("r11");
    public static Register R11d => new("r11d", Instructions.Sizes.DWord);
    
    #endregion
        
    #region CallerOwned
        
    public static Register R12 => new("r12");
    public static Register R12d => new("r12d", Instructions.Sizes.DWord);
    public static Register R13 => new("r13");
    public static Register R13d => new("r13d", Instructions.Sizes.DWord);
    public static Register R14 => new("r14");
    public static Register R14d => new("r14d", Instructions.Sizes.DWord);
    public static Register R15 => new("r15");
    public static Register R15d => new("r15d", Instructions.Sizes.DWord);

    #endregion

    #endregion

    public static Register GetArgRegister(int pos)
    {
        if (pos == 0) return RDI;
        if (pos == 1) return RSI;
        if (pos == 2) return RDX;
        if (pos == 3) return RCX;
        if (pos == 4) return R8;
        if (pos == 5) return R9;
        throw new ArgumentException();
    }
}

public static class Flags
{
    public static string Zero => "ZF";
    public static string Sign => "SF";
    public static string Carry => "CF";
    public static string Overflow => "OF";
}