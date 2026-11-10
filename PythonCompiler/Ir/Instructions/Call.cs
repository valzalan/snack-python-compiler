using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Ir;

public class Call : IrInstruction
{
    public Call(string name, List<IRegister> args, List<IRegister> varargs, IRegister? result = null) : base(IrOp.Call, result)
    {
        FunctionName = name;
        IsVoid = result == null;
        IsVariadic = varargs.Count > 0;
        Arguments.AddRange(args);
        VariadicArguments.AddRange(varargs);
        ExpectedArgCount = args.Count;
    }
    
    public Call(string name, List<IRegister> args, IRegister? result = null) : this(name, args, [], result)
    {
    }

    public Call(ExternFunction func, List<IRegister> args, List<IRegister> varargs, IRegister? result = null) : base(IrOp.Call, result)
    {
        FunctionName = func.Name;
        IsVoid = result == null;
        IsVariadic = func.IsVariadic;
        IsExtern = true;
        Arguments.AddRange(args);
        VariadicArguments.AddRange(varargs);
        ExpectedArgCount = func.ArgCount;
    }

    public Call(ExternFunction func, List<IRegister> args, IRegister? result = null) : this(func, args, [], result)
    {
        if (func.IsVariadic)
        {
            throw new Exception("ExternFunction marked variadic needs to be called with explicit varargs.");
        }
    }
    
    public Call(ExternFunction externFunction) : this(externFunction, [], [])
    {
    }

    public Call(Label label, List<IRegister> args, List<IRegister> varargs, IRegister? result = null) : this(label.ToString(), args, varargs, result)
    {
    }

    public Call(string name, bool isExtern = false) : this(name, [], [])
    {
        IsExtern = isExtern;
    }

    public Call(Label label) : this(label.ToString(), [], [])
    {
    }

    public Call(IRegister functionPtr, List<IRegister> args, IRegister? result = null) : base(IrOp.Call, result)
    {
        FunctionPtr = functionPtr;
        IsFunctionPtr = true;
        IsVoid = result == null;
        FunctionName = "";
        Arguments.AddRange(args);
        ExpectedArgCount = args.Count;
    }

    public Call(IRegister functionPtr, IRegister? result = null) : this(functionPtr, [], result)
    {
    }

    public string FunctionName;
    public bool IsExtern;
    public bool IsVoid;
    public bool IsVariadic;
    public bool IsFunctionPtr;
    public IRegister FunctionPtr;
    public List<IRegister> Arguments = [];
    public List<IRegister> VariadicArguments = [];
    public int ExpectedArgCount;

    public override string ToString()
    {
        List<IRegister> allArgs = [..Arguments, ..VariadicArguments];
        var argStr = $"({string.Join(", ", allArgs)})";
        var opStr = IsFunctionPtr ? $"{FunctionPtr}{argStr}" : $"{FunctionName}{argStr}";
        return IsVoid ? $"call {opStr}" : $"{Result} = call {opStr}";
    }
}