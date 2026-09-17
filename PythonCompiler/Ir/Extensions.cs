using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Parsing;
using PythonCompiler.SemanticAnalysis;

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
    public static PyType GetNodeType(this Node node, Scope scope)
    {
        switch (node)
        {
            //TODO: add every node possible!!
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
                return assign.Value.GetNodeType(scope);
            case AugAssign augAssign:
            {
                var leftType = augAssign.Target.GetNodeType(scope);
                var rightType = augAssign.Value.GetNodeType(scope);
                return GetBinOpResultType(augAssign.Operator, leftType, rightType);
            }
            case BinaryExpr binOp:
            {
                var leftType = binOp.Left.GetNodeType(scope);
                var rightType = binOp.Right.GetNodeType(scope);
                return GetBinOpResultType(binOp.Operator, leftType, rightType);
            }
            case UnaryExpr unaryOp:
                return unaryOp.Operand.GetNodeType(scope);
            case BooleanExpr boolOp:
            {
                var types = boolOp.Values.Select(value => value.GetNodeType(scope)).ToList();
                if (types.All(v => v == PyType.Boolean)) return PyType.Boolean;
                return PyType.Unknown;
            }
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
            case Subscript subscript:
            {
                return PyType.Unknown;
                // var listName = subscript.Value.GetName();
                // // Statically known index
                // if (subscript.Slice.TryGetIntValue(out var index))
                // {
                //     var variable = scope.GetVariable(listName);
                //     return variable.ItemTypes[index];
                // }
                // // Unknown index
                // else
                // {
                //     //TODO: Later, if we know that this list contains only one type, we can return that.
                //     return PyType.Unknown;
                //     // throw new NotImplementedException();
                // }
            }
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
        switch (boolOp)
        {
            case BooleanOperator.And:
                return IrOp.And;
            case BooleanOperator.Or:
                return IrOp.Or;
            default:
                throw new NotImplementedException();
        }
    }

    public static IrOp ToIrOp(this BinaryOperator binOp, PyType type)
    {
        switch (binOp)
        {
            case BinaryOperator.Add:
                if (type == PyType.Int) return IrOp.Add;
                if (type == PyType.Float) return IrOp.Fadd;
                if (type == PyType.Unknown) return IrOp.Radd;
                break;
            case BinaryOperator.Sub:
                if (type == PyType.Int) return IrOp.Sub;
                if (type == PyType.Float) return IrOp.Fsub;
                if (type == PyType.Unknown) return IrOp.Rsub;
                break;
            case BinaryOperator.Mult:
                if (type == PyType.Int) return IrOp.Mult;
                if (type == PyType.Float) return IrOp.Fmult;
                if (type == PyType.Unknown) return IrOp.Rmult;
                break;
            case BinaryOperator.Div:
                if (type == PyType.Int) return IrOp.Div;
                if (type == PyType.Float) return IrOp.Fdiv;
                if (type == PyType.Unknown) return IrOp.Rdiv;
                break;
            case BinaryOperator.Mod:
                return IrOp.Mod;
            // case BinaryOperator.Pow:
            //     Emit(Operation.Convert, [VirtualRegister.FloatArg1, leftReg, PyType.Double, leftType]);
            //     Emit(Operation.Convert, [VirtualRegister.FloatArg2, rightReg, PyType.Double, rightType]);
            //     Emit(Operation.Call, [Generator.PowLabel]);
            //     Emit(Operation.Convert, [register, VirtualRegister.FloatReturn, resultType, PyType.Double]);
            //     break;
            // //TODO: Check
            // case BinaryOperator.FloorDiv:
            //     Emit(new Instructions.Mov(Registers.RAX, leftReg));
            //     Emit(new Instructions.Cdq());
            //     Emit(new Instructions.Idiv(rightReg));
            //     return Registers.RAX;
            // case BinaryOperator.MatMult:
            //     throw new NotImplementedException();
            // &
            case BinaryOperator.BitAnd:
                return IrOp.BitAnd;
            // |
            case BinaryOperator.BitOr:
                return IrOp.BitOr;
            // ^
            case BinaryOperator.BitXor:
                return IrOp.BitXor;
            // <<
            case BinaryOperator.LShift:
                return IrOp.Lshift;
            // >>
            case BinaryOperator.RShift:
                return IrOp.Rshift;
            default:
                throw new NotImplementedException();
        }

        throw new Exception();
    }

    // public static IrOp ToJumpIrOp(this ComparisonOperator comparison, bool invert, bool isFloat)
    // {
    //     switch (comparison)
    //     {
    //         case ComparisonOperators.Eq:
    //             return invert ? IrOp.JmpNotEq : IrOp.JmpEq;
    //         case ComparisonOperators.NotEq:
    //             return invert ? IrOp.JmpEq : IrOp.JmpNotEq;
    //         case ComparisonOperators.Lt:
    //             if (isFloat)
    //             {
    //                 return invert ? IrOp.JmpAboveEq : IrOp.JmpBelow;
    //             }
    //             return invert ? IrOp.JmpGreaterEq : IrOp.JmpLess;
    //         case ComparisonOperators.LtE:
    //             if (isFloat)
    //             {
    //                 return invert ? IrOp.JmpAbove : IrOp.JmpBelowEq;
    //             }
    //             return invert ? IrOp.JmpGreater : IrOp.JmpLessEq;
    //         case ComparisonOperators.Gt:
    //             if (isFloat)
    //             {
    //                 return invert ? IrOp.JmpBelowEq : IrOp.JmpAbove;
    //             }
    //             return invert ? IrOp.JmpLessEq : IrOp.JmpGreater;
    //         case ComparisonOperators.GtE:
    //             if (isFloat)
    //             {
    //                 return invert ? IrOp.JmpBelow : IrOp.JmpAboveEq;
    //             }
    //             return invert ? IrOp.JmpLess : IrOp.JmpGreaterEq;
    //         default:
    //             throw new NotImplementedException();
    //     }
    // }
}