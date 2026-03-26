using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

public class Cmp : IrInstruction
{
    public Cmp(Comparison comparison, IRegister result, IOperand operand1, IOperand operand2) : base(IrOp.Cmp, operand1, operand2, result)
    {
        Comparison = comparison;
    }

    public Comparison Comparison;

    public override string ToString()
    {
        return $"{Result} = cmp {Comparison.ToString().ToLower()}, {Operand1}, {Operand2}";
    }
}