using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

public static class Extensions
{
    public static List<Label> CollectLabels(this Instruction instr)
    {
        var result = new List<Label>();
        if (instr.Operand1 is Label l1) result.Add(l1);
        if (instr.Operand2 is Label l2) result.Add(l2);
        if (instr.Operand1 is MemoryAddress { Label: not null } m1) result.Add(m1.Label);
        if (instr.Operand2 is MemoryAddress { Label: not null } m2) result.Add(m2.Label);
        return result;
    }
    
    public static Condition ToConditionCode(this Comparison comp, bool isFloat, bool invert)
    {
        switch (comp)
        {
            case Comparison.Eq:
                return invert ? Condition.NotEqual : Condition.Equal;
            case Comparison.NotEq:
                return invert ? Condition.Equal : Condition.NotEqual;
            case Comparison.Gt:
                if (invert)
                {
                    return isFloat ? Condition.BelowOrEqual : Condition.LessOrEqual;
                }
                else
                {
                    return isFloat ? Condition.Above : Condition.Greater;
                }
            case Comparison.GtE:
                if (invert)
                {
                    return isFloat ? Condition.Below : Condition.Less;
                }
                else
                {
                    return isFloat ? Condition.AboveOrEqual : Condition.GreaterOrEqual;
                }
            case Comparison.Lt:
                if (invert)
                {
                    return isFloat ? Condition.AboveOrEqual : Condition.GreaterOrEqual;
                }
                else
                {
                    return isFloat ? Condition.Below : Condition.Less;
                }
            case Comparison.LtE:
                if (invert)
                {
                    return isFloat ? Condition.Above : Condition.Greater;
                }
                else
                {
                    return isFloat ? Condition.BelowOrEqual : Condition.LessOrEqual;
                }
            default:
                throw new NotImplementedException();
        }
    }

    // NOTE: Should only contain cases where there is an EXACT one-to-one mapping, and semantically the same too
    public static AsmOp ToAsmOp(this IrOp op, bool isFloat = false)
    {
        return op switch
        {
            IrOp.Add => AsmOp.Add,
            IrOp.Sub => AsmOp.Sub,
            IrOp.Mult => AsmOp.Imul,
            IrOp.Div => AsmOp.Idiv,
            IrOp.Cmp => AsmOp.Cmp,
            IrOp.BitAnd => AsmOp.And,
            IrOp.BitOr => AsmOp.Or,
            IrOp.BitXor => AsmOp.Xor,
            _ => throw new NotImplementedException()
        };
    }
}