namespace PythonCompiler.Assembly;

public abstract class Location
{
}

public abstract class Register : Location
{
    public abstract string Name { get; }
    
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

    public class Return : Register
    {
        public override string Name => "rax";
    }
    
    // NOTE: points to the base of the current stack frame
    public class FramePointer : Register
    {
        public override string Name => "rbp";
    }
    
    // NOTE: points to the top of the current stack frame
    public class StackPointer : Register
    {
        public override string Name => "rsp";
    }
    
    public static string FirstIntArg => "rdi";
    public static string SecondIntArg => "rsi";
    public static string ThirdIntArg => "rdx";
    public static string FourthIntArg => "rcx";
    public static string FifthIntArg => "r8";
    public static string SixthIntArg => "r9";
        
    #endregion

    #region GeneralPurpose

    public static string Rbx => "rbx";
        
    #region CalleeOwned
        
    public static string R10 => "r10";
    public static string R11 => "r11";
        
    #endregion
        
    #region CallerOwned
        
    public static string R12 => "r12";
    public static string R13 => "r13";
    public static string R14 => "r14";
    public static string R15 => "r15";
        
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