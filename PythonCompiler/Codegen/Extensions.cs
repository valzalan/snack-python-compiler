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
        switch (op)
        {
            case IrOp.Add:
                return AsmOp.Add;
            case IrOp.Fadd:
                return AsmOp.Addss;
            case IrOp.Sub:
                return AsmOp.Sub;
            case IrOp.Fsub:
                return AsmOp.Subss;
            case IrOp.Mult:
                return AsmOp.Imul;
            case IrOp.Fmult:
                return AsmOp.Mulss;
            case IrOp.Div:
                return AsmOp.Idiv;
            case IrOp.Fdiv:
                return AsmOp.Divss;
            case IrOp.Cmp:
                return AsmOp.Cmp;
            case IrOp.Fcmp:
                return AsmOp.Comiss;
            case IrOp.BitAnd:
                return AsmOp.And;
            case IrOp.BitOr:
                return AsmOp.Or;
            case IrOp.BitXor:
                return AsmOp.Xor;
            case IrOp.And:
                return AsmOp.And;
            case IrOp.Or:
                return AsmOp.Or;
            //TODO:??
            case IrOp.Invert:
                return AsmOp.Not;
            default:
                throw new NotImplementedException();
        }
    }
}