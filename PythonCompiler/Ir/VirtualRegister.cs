namespace PythonCompiler.Ir;

/// <summary>
/// Class representing a Virtual Register. Also used as an operand in IR instructions.
/// </summary>

public enum RegisterType
{
    General,
    Argument,
    Return,
    // RBP
    FramePointer,
    // RSP
    StackPointer
}

//TODO: Maybe virtual registers should not have a distinction between float and int?
// I mean they kinda must have in some way, unless type info is in ir, then we can use that
public class VirtualRegister : IIrOperand
{
    public VirtualRegister(RegisterType type)
    {
        Type = type;
        
        if (type == RegisterType.FramePointer)
        {
            Name = "framePtr";
        }
        else if (type == RegisterType.StackPointer)
        {
            Name = "stackPtr";
        }
        else
        {
            throw new Exception();
        }
    }

    public VirtualRegister(RegisterType type, bool isFloat)
    {
        if (type != RegisterType.Return) throw new Exception();
        
        IsFloat = isFloat;
        Type = type;
        
        Name = isFloat ? "fRet" : "rRet";
    }
    
    public VirtualRegister(RegisterType type, int id, bool isFloat)
    {
        if (type == RegisterType.FramePointer || type == RegisterType.StackPointer || type == RegisterType.Return)
            throw new Exception();
        
        Type = type;
        Id = id;
        IsFloat = isFloat;

        var name = isFloat ? "f" : "r";
        if (type == RegisterType.Argument) name += "Arg";
        name += $"{id}";
        Name = name;
    }

    public readonly int Id;
    public bool IsFloat;
    public RegisterType Type;
    public readonly string Name;

    public override string ToString() => Name;

    public static VirtualRegister FramePtr = new(RegisterType.FramePointer);
    public static VirtualRegister StackPtr = new(RegisterType.StackPointer);
    
    public static VirtualRegister Return => new(RegisterType.Return, false);
    public static VirtualRegister FloatReturn => new(RegisterType.Return, true);
    public static VirtualRegister Arg1 => new(RegisterType.Argument, 0, false);
    public static VirtualRegister Arg2 => new(RegisterType.Argument, 1, false);
    public static VirtualRegister Arg3 => new(RegisterType.Argument, 2, false);
    public static VirtualRegister Arg4 => new(RegisterType.Argument, 3, false);

    public static VirtualRegister FloatArg1 => new(RegisterType.Argument, 0, true);
    public static VirtualRegister FloatArg2 => new(RegisterType.Argument, 1, true);
    public static VirtualRegister FloatArg3 => new(RegisterType.Argument, 2, true);
    public static VirtualRegister FloatArg4 => new(RegisterType.Argument, 3, true);
}