namespace PythonCompiler.Ir;

public class Br : IrInstruction
{
    public Br(BasicBlockOperand target) : base(IrOp.Br, target)
    {
        Target = target;
    }
    
    public Br(BasicBlock target) : this(new BasicBlockOperand(target))
    {
    }

    public BasicBlockOperand Target;

    public override bool IsTerminator => true;

    public override string ToString()
    {
        return $"br {Target}";
    }
}