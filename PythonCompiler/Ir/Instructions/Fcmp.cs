using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

public class Fcmp : IrInstruction
{
    public Fcmp(Comparison comparison, IRegister result, IOperand operand1, IOperand operand2) : base(IrOp.Fcmp, operand1, operand2, result)
    {
        Comparison = comparison;
    }

    public Comparison Comparison;

    public override string ToString()
    {
        return $"{Result} = fcmp {Comparison.ToString().ToLower()}, {Operand1}, {Operand2}";
    }
}