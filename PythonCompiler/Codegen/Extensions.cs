using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

public static class Extensions
{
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
            IrOp.And => AsmOp.And,
            IrOp.Or => AsmOp.Or,
            _ => throw new NotImplementedException()
        };
    }
}