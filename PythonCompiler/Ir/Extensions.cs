using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Parsing;

namespace PythonCompiler.Ir;

public static class Extensions
{
    public static Comparison ToComparison(this ComparisonOperator op)
    {
        return op switch
        {
            ComparisonOperator.Eq => Comparison.Eq,
            ComparisonOperator.NotEq => Comparison.NotEq,
            ComparisonOperator.Lt => Comparison.Lt,
            ComparisonOperator.LtE => Comparison.LtE,
            ComparisonOperator.Gt => Comparison.Gt,
            ComparisonOperator.GtE => Comparison.GtE,
            ComparisonOperator.In => Comparison.In,
            ComparisonOperator.NotIn => Comparison.NotIn,
            ComparisonOperator.Is => Comparison.Is,
            ComparisonOperator.IsNot => Comparison.IsNot,
            _ => throw new NotImplementedException()
        };
    }

    public static AsmType ToAsmType(this PyType type)
    {
        switch (type)
        {
            case PyType.Int:
            case PyType.Boolean:
                return AsmType.Int64;
            case PyType.Float:
                //NOTE: Python's float numbers are implemented as doubles.
                return AsmType.Double;
            case PyType.String:
            case PyType.Unknown:
                return AsmType.Pointer;
            // case PyType.List:
            //     break;
            // case PyType.None:
            //     break;
            default:
                throw new NotImplementedException();
        }
    }

    public static bool ConvertToBool(this Node node)
    {
        switch (node)
        {
            case NoneLiteral: return false;
            case BoolLiteral b: return b.Value;
            case StringLiteral str: return str.Value.Length > 0;
            //TODO: Check if this behaves correctly
            case FloatLiteral f: return f.Value != 0;
            case IntLiteral i: return i.Value != 0;
            case ListLiteral l: return l.Elements.Count > 0;
            case SetLiteral s: return s.Elements.Count > 0;
            case DictLiteral d: return d.Keys.Count > 0;
            case TupleLiteral t: return t.Elements.Count > 0;
            default: return true;
        }
    }

    //TODO: Rename to GetPyType? Or get result type? This is for getting the type that will represent the result?
    public static PyType GetNodeType(this Node node)
    {
        switch (node)
        {
            case Name name:
            {
                return PyType.Unknown;
                //TODO: Add this back later to allow more static type inferences
                // var variable = scope.GetVariable(name.Id);
                // return variable.Type;
            }
            case IntLiteral:
                return PyType.Int;
            case FloatLiteral:
                return PyType.Float;
            case StringLiteral:
                return PyType.String;
            case BoolLiteral:
                return PyType.Boolean;
            case Assign assign:
                return assign.Value.GetNodeType();
            case AugAssign augAssign:
            {
                var leftType = augAssign.Target.GetNodeType();
                var rightType = augAssign.Value.GetNodeType();
                return GetBinOpResultType(augAssign.Operator, leftType, rightType);
            }
            case BinaryExpr binOp:
            {
                var leftType = binOp.Left.GetNodeType();
                var rightType = binOp.Right.GetNodeType();
                return GetBinOpResultType(binOp.Operator, leftType, rightType);
            }
            case UnaryExpr unaryOp:
                return unaryOp.Operand.GetNodeType();
            case BooleanExpr:
                return PyType.Unknown;
            case Compare:
                return PyType.Boolean;
            case Parsing.Call:
                return PyType.Unknown;
            case ListLiteral:
                return PyType.List;
            case TupleLiteral:
                return PyType.Tuple;
            case DictLiteral:
                return PyType.Dict;
            case SetLiteral:
                return PyType.Set;
            case Subscript:
                return PyType.Unknown;
            case Parsing.Attribute:
                return PyType.Unknown;
            case NoneLiteral:
                return PyType.None;
            default:
                throw new NotImplementedException();
        }
    }

    //TODO: int pow return type depends on exponent being negative or not. Should always return unknown then?
    private static PyType GetBinOpResultType(BinaryOperator op, PyType leftType, PyType rightType)
    {
        if (leftType == PyType.Unknown || rightType == PyType.Unknown) return PyType.Unknown;

        if (op == BinaryOperator.Div) return PyType.Float;

        if (leftType == rightType) return leftType;
        if (leftType == PyType.Float || rightType == PyType.Float) return PyType.Float;

        //TODO: I think this is correct. Bool ops require both to be bool, only option left at this point is numerical int ops,
        // which always result in integers?
        return PyType.Int;
    }

    public static IrOp ToIrOp(this BooleanOperator boolOp)
    {
        return boolOp switch
        {
            BooleanOperator.And => IrOp.And,
            BooleanOperator.Or => IrOp.Or,
            _ => throw new NotImplementedException()
        };
    }

    public static IrOp ToIrOp(this BinaryOperator binOp)
    {
        return binOp switch
        {
            BinaryOperator.Add => IrOp.Add,
            BinaryOperator.Sub => IrOp.Sub,
            BinaryOperator.Mult => IrOp.Mult,
            BinaryOperator.Div => IrOp.Div,
            BinaryOperator.Mod => IrOp.Mod,
            BinaryOperator.Pow => IrOp.Pow,
            BinaryOperator.FloorDiv => IrOp.FloorDiv,
            // case BinaryOperator.MatMult:
            //     throw new NotImplementedException();
            BinaryOperator.BitAnd => IrOp.BitAnd,
            BinaryOperator.BitOr => IrOp.BitOr,
            BinaryOperator.BitXor => IrOp.BitXor,
            BinaryOperator.LShift => IrOp.Lshift,
            BinaryOperator.RShift => IrOp.Rshift,
            _ => throw new NotImplementedException()
        };
    }
}