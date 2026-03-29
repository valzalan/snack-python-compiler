using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

public class Call : IrInstruction
{
    public Call(string name) : base(IrOp.Call)
    {
        IsVoid = true;
        FunctionName = name;
    }

    public Call(string name, List<IRegister> args, IRegister? result = null) : base(IrOp.Call, result)
    {
        IsVoid = result == null;
        FunctionName = name;
        Arguments.AddRange(args);
    }

    public Call(Label label) : this(label.Name)
    {
    }

    public Call(Label label, List<IRegister> args, IRegister? result = null) : this(label.Name, args, result)
    {
    }

    public bool IsVoid;
    public string FunctionName;
    public List<IRegister> Arguments = [];

    public override string ToString()
    {
        var argStr = $"({string.Join(", ", Arguments)})";
        return IsVoid ?
            $"call {FunctionName}{argStr}" :
            $"{Result} = call {FunctionName}{argStr}";
    }
}