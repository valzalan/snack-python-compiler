using PythonCompiler.Ast;
using PythonCompiler.Codegen.Assembly;
using PythonCompiler.SemanticAnalysis;
using Attribute = PythonCompiler.Ast.Attribute;
using Tuple = PythonCompiler.Ast.Tuple;

namespace PythonCompiler.Ir;

public static class Extensions
{
    public static Comparison ToComparison(this ComparisonOperator op)
    {
        switch (op)
        {
            case ComparisonOperators.Eq: return Comparison.Eq;
            case ComparisonOperators.NotEq: return Comparison.NotEq;
            case ComparisonOperators.Lt: return Comparison.Lt;
            case ComparisonOperators.LtE: return Comparison.LtE;
            case ComparisonOperators.Gt: return Comparison.Gt;
            case ComparisonOperators.GtE: return Comparison.GtE;
            case ComparisonOperators.In: return Comparison.In;
            case ComparisonOperators.NotIn: return Comparison.NotIn;
            default:
                throw new NotImplementedException();
        }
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
            case Constant constant:
                return constant.Value.GetNodeType(scope);
            case IntConstant:
                return PyType.Int;
            case FloatConstant:
                return PyType.Float;
            case StringConstant:
                return PyType.String;
            case BoolConstant:
                return PyType.Boolean;
            case Assign assign:
                return assign.Value.GetNodeType(scope);
            case AugAssign augAssign:
            {
                var leftType = augAssign.Target.GetNodeType(scope);
                var rightType = augAssign.Value.GetNodeType(scope);
                return GetBinOpResultType(augAssign.Operation, leftType, rightType);
            }
            case BinOp binOp:
            {
                var leftType = binOp.Left.GetNodeType(scope);
                var rightType = binOp.Right.GetNodeType(scope);
                return GetBinOpResultType(binOp.Operator, leftType, rightType);
            }
            case UnaryOp unaryOp:
                return unaryOp.Operand.GetNodeType(scope);
            case BoolOp boolOp:
            {
                var types = boolOp.Values.Select(value => value.GetNodeType(scope)).ToList();
                if (types.All(v => v == PyType.Boolean)) return PyType.Boolean;
                return PyType.Unknown;
            }
            case Compare:
                return PyType.Boolean;
            case Ast.Call:
                return PyType.Unknown;
            case List:
                return PyType.List;
            case Tuple:
                return PyType.Tuple;
            case Dict:
                return PyType.Dict;
            case Set:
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
            case Attribute:
                return PyType.Unknown;
            default:
                throw new NotImplementedException();
        }
    }

    //TODO: int pow return type depends on exponent being negative or not. Should always return unknown then?
    private static PyType GetBinOpResultType(BinaryOperator op, PyType leftType, PyType rightType)
    {
        if (leftType == PyType.Unknown || rightType == PyType.Unknown) return PyType.Unknown;

        if (op is BinaryOperators.Div) return PyType.Float;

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
            case BooleanOperators.And:
                return IrOp.And;
            case BooleanOperators.Or:
                return IrOp.Or;
            default:
                throw new NotImplementedException();
        }
    }

    public static IrOp ToIrOp(this BinaryOperator binOp, PyType type)
    {
        switch (binOp)
        {
            case BinaryOperators.Add:
                if (type == PyType.Int) return IrOp.Add;
                if (type == PyType.Float) return IrOp.Fadd;
                if (type == PyType.Unknown) return IrOp.Radd;
                break;
            case BinaryOperators.Sub:
                if (type == PyType.Int) return IrOp.Sub;
                if (type == PyType.Float) return IrOp.Fsub;
                if (type == PyType.Unknown) return IrOp.Rsub;
                break;
            case BinaryOperators.Mult:
                if (type == PyType.Int) return IrOp.Mult;
                if (type == PyType.Float) return IrOp.Fmult;
                if (type == PyType.Unknown) return IrOp.Rmult;
                break;
            case BinaryOperators.Div:
                if (type == PyType.Int) return IrOp.Div;
                if (type == PyType.Float) return IrOp.Fdiv;
                if (type == PyType.Unknown) return IrOp.Rdiv;
                break;
            case BinaryOperators.Mod:
                return IrOp.Mod;
            // case BinaryOperators.Pow:
            //     Emit(Operation.Convert, [VirtualRegister.FloatArg1, leftReg, PyType.Double, leftType]);
            //     Emit(Operation.Convert, [VirtualRegister.FloatArg2, rightReg, PyType.Double, rightType]);
            //     Emit(Operation.Call, [Generator.PowLabel]);
            //     Emit(Operation.Convert, [register, VirtualRegister.FloatReturn, resultType, PyType.Double]);
            //     break;
            // //TODO: Check
            // case BinaryOperators.FloorDiv:
            //     Emit(new Instructions.Mov(Registers.RAX, leftReg));
            //     Emit(new Instructions.Cdq());
            //     Emit(new Instructions.Idiv(rightReg));
            //     return Registers.RAX;
            // case BinaryOperators.MatMult:
            //     throw new NotImplementedException();
            // &
            case BinaryOperators.BitAnd:
                return IrOp.BitAnd;
            // |
            case BinaryOperators.BitOr:
                return IrOp.BitOr;
            // ^
            case BinaryOperators.BitXor:
                return IrOp.BitXor;
            // <<
            case BinaryOperators.LShift:
                return IrOp.Lshift;
            // >>
            case BinaryOperators.RShift:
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