using PythonCompiler.Codegen;
using PythonCompiler.PythonAst;

namespace PythonCompiler.Ir;

public static class Extensions
{
    //TODO: Rename to GetPyType? Or get result type? This is for getting the type that will represent the result?
    public static PyType GetNodeType(this Node node, Scope scope)
    {
        // if (node is Constant constant)
        // {
        //     if (constant.Value is IntConstant) return PyType.Int;
        //     if (constant.Value is FloatConstant) return PyType.Float;
        //     if (constant.Value is StringConstant) return PyType.String;
        //     if (constant.Value is BoolConstant) return PyType.Boolean;
        // }
        //
        // return PyType.Unknown;

        switch (node)
        {
            //TODO: add every node possible!!
            case Name name:
            {
                var variable = scope.GetVariable(name.Id);
                return variable.Type;
            }
            case Constant constant:
                if (constant.Value is IntConstant) return PyType.Int;
                if (constant.Value is FloatConstant) return PyType.Float;
                if (constant.Value is StringConstant) return PyType.String;
                if (constant.Value is BoolConstant) return PyType.Boolean;
                throw new NotImplementedException();
            case Assign assign:
                return assign.Value.GetNodeType(scope);
            case AugAssign augAssign:
            {
                if (augAssign.Operation is BinaryOperators.Div) return PyType.Float;
                var leftType = augAssign.Target.GetNodeType(scope);
                var rightType = augAssign.Value.GetNodeType(scope);
                if (leftType == rightType) return leftType;
                if (leftType == PyType.Float || rightType == PyType.Float) return PyType.Float;
                throw new NotImplementedException();
            }
            case BinOp binOp:
            {
                //TODO: int pow return type depends on exponent being negative or not. how to handle that? we might have to dip into dynamic types yikes
                // What if pow always returns floats? i mean... there will be impl. differences anyway. how far can we stray.
                // Maybe this issue will come back again when dealing with functions in depth. Think about it then.
                // Well we only have to decide if it should go in regular or xmm reg. That we can do easily, but it breaks later type info
                if (binOp.Operator is BinaryOperators.Div) return PyType.Float;
                var leftType = binOp.Left.GetNodeType(scope);
                var rightType = binOp.Right.GetNodeType(scope);
                if (leftType == rightType) return leftType;
                if (leftType == PyType.Float || rightType == PyType.Float) return PyType.Float;
                throw new NotImplementedException();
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
            case PythonAst.Call:
                return PyType.Unknown;
            case List:
                return PyType.List;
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
            default:
                throw new NotImplementedException();
        }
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

    public static IrOp ToIrOp(this BinaryOperator binOp)
    {
        switch (binOp)
        {
            case BinaryOperators.Add:
                return IrOp.Add;
            case BinaryOperators.Sub:
                return IrOp.Sub;
            case BinaryOperators.Mult:
                return IrOp.Mult;
            case BinaryOperators.Div:
                return IrOp.Div;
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