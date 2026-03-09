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
    public Register(string name, int bytes, bool isVolatile = false)
    {
        Name = name;
        Size = bytes;
        IsVolatile = isVolatile;
    }

    public Register(GprRegisters baseReg, Size size, bool isVolatile = false)
    {
        BaseReg = baseReg;
        Size = (int) size;
        Name = Util.GetRegisterName(baseReg, size);
        IsVolatile = isVolatile;
    }

    public GprRegisters BaseReg { get; }
    public string Name { get; private set; }
    //TODO: How do sizes work for xmm regs? What are we currently using this stuff for?
    // XMM registers are AT LEAST 16 bytes wide? Get source! We dont care for now.
    // public Size Size { get; private set; }
    public int Size { get; private set; }

    public void SetAlias(int size)
    {
        Size = size;
        Name = Util.GetRegisterName(BaseReg, (Size) size);
    }

    public override string ToString() => Name;
    
    public bool IsVolatile { get; }
}