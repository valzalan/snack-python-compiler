using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

public class Call : IrInstruction
{
    public Call(Label label) : base(IrOp.Call)
    {
        IsVoid = true;
        Label = label;
    }

    public Call(Label label, List<IRegister> args, List<PyType> argTypes) : base(IrOp.Call)
    {
        IsVoid = true;
        Label = label;
        Arguments.AddRange(args);
        ArgumentTypes.AddRange(argTypes);
    }

    //TODO: Maybe IOperand args?
    public Call(Label label, IRegister result, PyType resultType, List<IRegister> args, List<PyType> argTypes) : base(IrOp.Call, result)
    {
        IsVoid = false;
        ResultType = resultType;
        Label = label;
        Arguments.AddRange(args);
        ArgumentTypes.AddRange(argTypes);
    }

    public PyType? ResultType;

    public bool IsVoid;
    //TODO: Should it be a label?
    // public string FunctionName;
    public Label Label;
    public List<IRegister> Arguments = [];
    public List<PyType> ArgumentTypes = [];

    public override string ToString()
    {
        var argStr = "(";
        for (var i = 0; i < Arguments.Count; i++)
        {
            var type = ArgumentTypes[i];
            var op = Arguments[i];
            argStr += $"{type.ToString().ToLower()} {op}";
            if (Arguments.Count > 1 && i != Arguments.Count - 1)
            {
                argStr += ", ";
            }
        }
        argStr += ")";

        if (IsVoid)
        {
            return $"call void {Label.Name}{argStr}";
        }

        var resType = ResultType.ToString()!.ToLower();
        return $"{Result} = call {resType} {Label.Name}{argStr}";
    }
}