using PythonCompiler.Assembly;
using PythonCompiler.PythonAst;

namespace PythonCompiler.Ir;

public class Brif : IrInstruction
{
    public Brif(VirtualRegister value, BasicBlock thenb, BasicBlock elseb) : base(IrOp.Brif, [value, thenb, elseb])
    {
        Value = value;
        ThenBlock = thenb;
        ElseBlock = elseb;
    }

    public VirtualRegister Value;
    public BasicBlock ThenBlock;
    public BasicBlock ElseBlock;

    public override bool IsTerminator => true;
}

public class Br : IrInstruction
{
    public Br(BasicBlock block) : base(IrOp.Br, block)
    {
        Block = block;
    }

    public BasicBlock Block;

    public override bool IsTerminator => true;
}

public class Cmp : IrInstruction
{
    public Cmp(Condition condition, bool isFloat, IOperand result, IOperand operand1, IOperand operand2) : base(IrOp.Compare, [result, operand1, operand2])
    {
        Condition = condition;
        IsFloat = isFloat;
        Result = result;
        Operand1 = operand1;
        Operand2 = operand2;
    }

    //TODO: Maybe shouldn't use asm condition code here, not every cc is applicable for this ir.
    public Condition Condition;
    public bool IsFloat;
    public IOperand Result;
    public IOperand Operand1;
    public IOperand Operand2;

    public override string ToString()
    {
        return $"compare {Result}, {Condition}, {Operand1}, {Operand2}";
    }
}

public class Ret : IrInstruction
{
    public Ret() : base(IrOp.Return)
    {
    }

    public override bool IsTerminator => true;
}