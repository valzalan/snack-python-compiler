using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Ir;

public static class Util
{
    public static PyType GetPyType(object? value)
    {
        return value switch
        {
            int or null => PyType.Int,
            double => PyType.Float,
            bool => PyType.Boolean,
            string => PyType.String,
            _ => PyType.Unknown
        };
    }
    
    public static IrInstruction CreateIrInstruction(IrOp op, IRegister result, IOperand operand1, IOperand operand2)
    {
        switch (op)
        {
            // case IrOp.Box:
                // return new Box(resultReg, op1, type);
                // break;
            case IrOp.Add:
                return new Add(result, operand1, operand2);
            case IrOp.Fadd:
                return new Fadd(result, operand1, operand2);
            case IrOp.Radd:
                return new Radd(result, operand1, operand2);
            case IrOp.Sub:
                return new Sub(result, operand1, operand2);
            case IrOp.Fsub:
                return new Fsub(result, operand1, operand2);
            case IrOp.Rsub:
                break;
            case IrOp.Mult:
                return new Mult(result, operand1, operand2);
            case IrOp.Fmult:
                return new Fmult(result, operand1, operand2);
            case IrOp.Rmult:
                break;
            case IrOp.Div:
                return new Div(result, operand1, operand2);
            case IrOp.Fdiv:
                return new Fdiv(result, operand1, operand2);
            case IrOp.Rdiv:
                break;
            // case IrOp.Mod:
            //     // return new Mod(resultReg, op1, op2);
            //     break;
            // case IrOp.Fmod:
            //     break;
            // case IrOp.Umod:
            //     break;
            // case IrOp.BitAnd:
            //     break;
            // case IrOp.BitOr:
            //     break;
            // case IrOp.BitXor:
            //     break;
            // case IrOp.Lshift:
            //     break;
            // case IrOp.Rshift:
            //     break;
            // case IrOp.And:
            //     break;
            // case IrOp.Or:
            //     break;
            // case IrOp.Neg:
            //     break;
            // case IrOp.Fneg:
            //     break;
            // case IrOp.Not:
            //     break;
            // case IrOp.Invert:
            //     break;
            // case IrOp.Cmp:
            //     break;
            // case IrOp.Fcmp:
            //     break;
            // case IrOp.Ucmp:
            //     break;
            default:
                throw new NotImplementedException();
        }

        throw new Exception();
    }
}