using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

public class Convert : IrInstruction
{
    public Convert(IRegister result, PyType resultType, IOperand op, PyType opType) : base(IrOp.Convert, op, result)
    {
        Result = result;
        ResultType = resultType;
        OperandType = opType;
    }

    public PyType ResultType;
    public PyType OperandType;

    public override string ToString()
    {
        var resType = ResultType.ToString().ToLower();
        var opType = OperandType.ToString().ToLower();
        return $"{Result} = convert {resType} {opType} {Operand1}";
    }
}