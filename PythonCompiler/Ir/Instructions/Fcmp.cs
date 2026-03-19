using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

public class Fcmp : IrInstruction
{
    public Fcmp(Condition condition, IRegister result, IOperand operand1, IOperand operand2) : base(IrOp.Fcmp, operand1, operand2, result)
    {
        Condition = condition;
    }

    //TODO: Maybe shouldn't use asm condition code here, not every cc is applicable for this ir.
    public Condition Condition;

    public override string ToString()
    {
        return $"{Result} = fcmp {Condition.ToString().ToLower()}, {Operand1}, {Operand2}";
    }
}