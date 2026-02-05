using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

public static class Extensions
{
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
            case IrOp.Move:
                return isFloat ? AsmOp.Movss : AsmOp.Mov;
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