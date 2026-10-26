using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Parsing;

namespace PythonCompiler.Ir;

public static class Util
{
    public static PyType GetPyType(object? value)
    {
        return value switch
        {
            IntLiteral or int or long or null => PyType.Int,
            FloatLiteral or double => PyType.Float,
            BoolLiteral or bool => PyType.Boolean,
            StringLiteral or string => PyType.String,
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
            case IrOp.Sub:
                return new Sub(result, operand1, operand2);
            case IrOp.Mult:
                return new Mult(result, operand1, operand2);
            case IrOp.Div:
                return new Div(result, operand1, operand2);
            // case IrOp.Mod:
            //     // return new Mod(resultReg, op1, op2);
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
            default:
                throw new NotImplementedException();
        }

        throw new Exception();
    }
}