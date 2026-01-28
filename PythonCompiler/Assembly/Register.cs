namespace PythonCompiler.Assembly;

//TODO:!!!!!!
// public class XmmRegister : Register
// {
    // public XmmRegister(string name) : base(name, isXmmRegister, isVolatile)
    // {
    // }
    //
    // public XmmRegister(string name, Size size, bool isXmmRegister = false, bool isVolatile = false) : base(name, size, isXmmRegister, isVolatile)
    // {
    // }
// }

public class Register : IOperand
{
    // public Register(string name, bool isXmmRegister = false, bool isVolatile = false)
    // {
    //     Name = name;
    //     IsXmmRegister = isXmmRegister;
    //     IsVolatile = isVolatile;
    // }
    
    public Register(string name, Size size, bool isXmmRegister = false, bool isVolatile = false)
    {
        Name = name;
        Size = size;
        IsXmmRegister = isXmmRegister;
        IsVolatile = isVolatile;
    }

    public Register(string name, int bytes, bool isXmmRegister = false, bool isVolatile = false)
    {
        Name = name;
        Size = (Size) bytes;
        IsXmmRegister = isXmmRegister;
        IsVolatile = isVolatile;
    }

    public string Name { get; }
    //TODO: How do sizes work for xmm regs? What are we currently using this stuff for?
    public Size Size { get; }

    public override string ToString() => Name;
    
    public bool IsXmmRegister { get; }

    public bool IsVolatile { get; }

    public override bool Equals(object? obj)
    {
        return obj is Register otherReg && otherReg.Name == Name;
    }
}