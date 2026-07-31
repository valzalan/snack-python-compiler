namespace PythonCompiler.Codegen.Assembly;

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