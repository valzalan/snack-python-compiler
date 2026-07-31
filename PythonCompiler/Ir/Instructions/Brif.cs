using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Ir;

public class Brif : IrInstruction
{
    public Brif(IRegister value, BasicBlock trueBlock, BasicBlock falseBlock) : base(IrOp.Brif)
    {
        Value = value;
        Operand1 = value;
        if (value is VirtualRegister vr) Uses.Add(vr.Id);
        TrueBlock = trueBlock;
        Operand2 = trueBlock;
        FalseBlock = falseBlock;
        Operand3 = falseBlock;
    }

    public IRegister Value;
    public BasicBlock TrueBlock;
    public BasicBlock FalseBlock;

    public override bool IsTerminator => true;

    public override string ToString()
    {
        return $"brif {Value}, {TrueBlock}, {FalseBlock}";
    }
}