namespace PythonCompiler.Codegen.Assembly;

// TODO: This should maybe be an IEquitable struct, like System.Runtime.InteropServices.OSPlatform?
public class Register : IRegister, IEquatable<Register>
{
    public Register(string name, int bytes)
    {
        Name = name;
        Size = bytes;
    }

    public Register(GprRegisters baseReg, Size size)
    {
        BaseReg = baseReg;
        Size = (int) size;
        Name = Util.GetRegisterName(baseReg, size);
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

    public bool IsVolatile => Settings.CallingConvention.VolatileGprRegisters.Contains(this);
    
    public override bool Equals(object? obj)
    {
        return obj is Register reg && Equals(reg);
    }

    public override int GetHashCode()
    {
        return Name.GetHashCode();
    }

    public bool Equals(Register? other)
    {
        return other != null && Name == other.Name;
    }
}