using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

public class Call : IrInstruction
{
    public Call(string name, List<IRegister> args, IRegister? result = null, bool isVariadic = false) : base(IrOp.Call, result)
    {
        FunctionName = name;
        IsVoid = result == null;
        IsVariadic = isVariadic;
        Arguments.AddRange(args);
        ExpectedArgCount = args.Count;
    }

    public Call(ExternFunction func, List<IRegister> args, IRegister? result = null) : base(IrOp.Call, result)
    {
        FunctionName = func.Label.Name;
        IsVoid = result == null;
        IsVariadic = func.IsVariadic;
        Arguments.AddRange(args);
        ExpectedArgCount = func.ArgCount;
    }

    public Call(ExternFunction externFunction) : this(externFunction, [])
    {
    }

    public Call(Label label, List<IRegister> args, IRegister? result = null, bool isVariadic = false) : this(label.Name, args, result, isVariadic)
    {
    }

    public Call(string name) : this(name, [])
    {
    }

    public Call(Label label) : this(label.Name, [])
    {
    }

    public Call(IRegister functionPtr, List<IRegister> args, IRegister? result = null) : base(IrOp.Call, result)
    {
        FunctionPtr = functionPtr;
        IsFunctionPointer = true;
        IsVoid = result == null;
        FunctionName = "";
        Arguments.AddRange(args);
        ExpectedArgCount = args.Count;
    }

    public Call(IRegister functionPtr, IRegister? result = null) : this(functionPtr, [], result)
    {
    }

    public string FunctionName;
    public bool IsVoid;
    public bool IsVariadic;
    public bool IsFunctionPointer;
    public IRegister FunctionPtr;
    public List<IRegister> Arguments = [];
    public int ExpectedArgCount;

    public override string ToString()
    {
        var argStr = $"({string.Join(", ", Arguments)})";
        var opStr = IsFunctionPointer ? $"{FunctionPtr}{argStr}" : $"{FunctionName}{argStr}";
        return IsVoid ? $"call {opStr}" : $"{Result} = call {opStr}";
    }
}