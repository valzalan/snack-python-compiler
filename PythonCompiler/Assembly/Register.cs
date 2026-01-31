namespace PythonCompiler.Assembly;

public class XmmRegister : IRegister
{
    public XmmRegister(XmmRegisters xmmReg)
    {
        Enum = xmmReg;
    }

    public XmmRegisters Enum;

    public string Name => Enum.ToString().ToLower();

    public override string ToString() => Name;
}

public class Register : IRegister
{
    // public Register(string name, bool isXmmRegister = false, bool isVolatile = false)
    // {
    //     Name = name;
    //     IsXmmRegister = isXmmRegister;
    //     IsVolatile = isVolatile;
    // }
    
    // public Register(string name, Size size, bool isXmmRegister = false, bool isVolatile = false)
    // {
    //     Name = name;
    //     Size = size;
    //     // IsXmmRegister = isXmmRegister;
    //     IsVolatile = isVolatile;
    // }

    public Register(string name, int bytes, bool isVolatile = false)
    {
        Name = name;
        Size = (Size) bytes;
        // IsXmmRegister = isXmmRegister;
        IsVolatile = isVolatile;
    }

    public Register(Registers64 baseReg, Size size, bool isVolatile = false)
    {
        BaseReg = baseReg;
        Size = size;
        Name = Util.GetRegisterName(baseReg, size);
    }

    public Registers64 BaseReg { get; }
    public string Name { get; private set; }
    //TODO: How do sizes work for xmm regs? What are we currently using this stuff for?
    // XMM registers are AT LEAST 16 bytes wide? Get source! We dont care for now.
    public Size Size { get; private set; }

    public void SetAlias(Size size)
    {
        Size = size;
        Name = Util.GetRegisterName(BaseReg, size);
    }

    public override string ToString() => Name;
    
    // public bool IsXmmRegister { get; }

    public bool IsVolatile { get; }

    // public override bool Equals(object? obj)
    // {
    //     return obj is Register otherReg && otherReg.BaseReg == BaseReg;
    // }
    //
    // public override int GetHashCode()
    // {
    //     return BaseReg.GetHashCode();
    // }
}