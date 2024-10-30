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

    public string Name { get; }

    public override string ToString() => Name;
}

public class MemoryLocation : Location
{
    public MemoryLocation(Location baseLocation, int offset)
    {
        Base = baseLocation;
        Offset = offset;
    }
    
    public Location Base;
    public int Offset;
    
    public override string ToString() => $"[{Base}{(Offset == 0 ? "" : Offset.ToString())}]";
}

public static class Registers
{
    #region SpecialPurpose

    public static Register Return_RAX = new("rax");
    
    // NOTE: points to the base of the current stack frame
    public static Register FramePointer_RBP = new("rbp");
    
    // NOTE: points to the top of the current stack frame
    public static Register StackPointer_RSP = new("rsp");
    
    public static Register FirstIntArg => new("rdi");
    public static Register SecondIntArg => new("rsi");
    public static Register ThirdIntArg => new("rdx");
    public static Register FourthIntArg => new("rcx");
    public static Register FifthIntArg => new("r8");
    public static Register SixthIntArg => new("r9");
        
    #endregion

    #region GeneralPurpose

    public static Register Rbx => new("rbx");
        
    #region CalleeOwned
        
    public static Register R10 => new("r10");
    public static Register R11 => new("r11");
        
    #endregion
        
    #region CallerOwned
        
    public static Register R12 => new("r12");
    public static Register R13 => new("r13");
    public static Register R14 => new("r14");
    public static Register R15 => new("r15");
        
    #endregion

    #endregion
}

public static class Flags
{
    public static string Zero => "ZF";
    public static string Sign => "SF";
    public static string Carry => "CF";
    public static string Overflow => "OF";
}