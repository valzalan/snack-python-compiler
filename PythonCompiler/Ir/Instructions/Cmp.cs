using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

public class Cmp : IrInstruction
{
    public Cmp(Condition condition, IRegister result, IOperand operand1, IOperand operand2) : base(IrOp.Cmp, operand1, operand2, result)
    {
        Condition = condition;
    }

    //TODO: Maybe shouldn't use asm condition code here, not every cc is applicable for this ir.
    public Condition Condition;

    public override string ToString()
    {
        return $"{Result} = cmp {Condition.ToString().ToLower()}, {Operand1}, {Operand2}";
    }
}