using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Ir;

public class Brif : IrInstruction
{
    public Brif(IRegister value, BasicBlockOperand trueTarget, BasicBlockOperand falseTarget) : base(IrOp.Brif)
    {
        Value = value;
        Operand1 = value;
        if (value is VirtualRegister vr) Uses.Add(vr.Id);
        TrueTarget = trueTarget;
        Operand2 = trueTarget;
        FalseTarget = falseTarget;
        Operand3 = falseTarget;
    }
    
    public Brif(IRegister value, BasicBlock trueBlock, BasicBlock falseBlock) 
        : this(value, new BasicBlockOperand(trueBlock), new BasicBlockOperand(falseBlock))
    {
    }

    public IRegister Value;
    public BasicBlockOperand TrueTarget;
    public BasicBlockOperand FalseTarget;

    public override bool IsTerminator => true;

    public override string ToString()
    {
        return $"brif {Value}, {TrueTarget}, {FalseTarget}";
    }
}