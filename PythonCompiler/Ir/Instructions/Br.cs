namespace PythonCompiler.Ir;

public class Br : IrInstruction
{
    public Br(BasicBlock block) : base(IrOp.Br, block)
    {
        Block = block;
    }

    public BasicBlock Block;

    public override bool IsTerminator => true;

    public override string ToString()
    {
        return $"br {Block}";
    }
}