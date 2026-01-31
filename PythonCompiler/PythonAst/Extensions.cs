using PythonCompiler.Assembly;
using PythonCompiler.Codegen;
using PythonCompiler.Ir;

namespace PythonCompiler.PythonAst;

public static class PythonAstExtensions
{
    public static bool TryComputeValue(this Node node, out object value, out PyType type)
    {
        if (node.TryGetIntValue(out var intVal))
        {
            value = intVal;
            type = PyType.Int;
            return true;
        }
        
        if (node.TryGetFloatValue(out var floatVal))
        {
            value = floatVal;
            type = PyType.Float;
            return true;
        }

        if (node.TryGetBoolValue(out var boolVal))
        {
            value = boolVal;
            type = PyType.Boolean;
            return true;
        }

        if (node.TryGetStringValue(out var strVal))
        {
            value = strVal;
            type = PyType.String;
            return true;
        }

        value = null;
        type = PyType.Unknown;
        return false;
    }
    
    public static bool TryGetIntValue(this Node node, out int value)
    {
        if (node is IntConstant intConstant)
        {
            value = intConstant.IntValue;
            return true;
        }

        if (node is Constant constant)
        {
            return constant.Value.TryGetIntValue(out value);
        }

        if (node is BinOp binOp)
        {
            var left = binOp.Left.TryGetIntValue(out var leftVal);
            var right = binOp.Right.TryGetIntValue(out var rightVal);
            if (left && right)
            {
                switch (binOp.Operator)
                {
                    case BinaryOperators.Add:
                        value = leftVal + rightVal;
                        break;
                    case BinaryOperators.Sub:
                        value = leftVal - rightVal;
                        break;
                    case BinaryOperators.Mult:
                        value = leftVal * rightVal;
                        break;
                    case BinaryOperators.Div:
                        value = leftVal / rightVal;
                        break;
                    case BinaryOperators.Mod:
                        value = leftVal % rightVal;
                        break;
                    case BinaryOperators.Pow:
                        value = (int) Math.Pow(leftVal, rightVal);
                        break;
                    case BinaryOperators.FloorDiv:
                        value = leftVal / rightVal;
                        break;
                    // case BinaryOperators.MatMult:
                    //     break;
                    case BinaryOperators.BitAnd:
                        value = leftVal & rightVal;
                        break;
                    case BinaryOperators.BitOr:
                        value = leftVal | rightVal;
                        break;
                    case BinaryOperators.BitXor:
                        value = leftVal ^ rightVal;
                        break;
                    case BinaryOperators.LShift:
                        value = leftVal << rightVal;
                        break;
                    case BinaryOperators.RShift:
                        value = leftVal >> rightVal;
                        break;
                    default:
                        value = 0;
                        throw new NotImplementedException();
                }
                return true;
            }
        }

        if (node is UnaryOp unaryOp)
        {
            if (unaryOp.Operand.TryGetIntValue(out var intVal))
            {
                // https://docs.python.org/3/reference/expressions.html#unary-arithmetic-and-bitwise-operations
                switch (unaryOp.Operator)
                {
                    case UnaryOperators.USub:
                        value = intVal * -1;
                        return true;
                    case UnaryOperators.UAdd:
                        value = Math.Abs(intVal);
                        return true;
                    // The bitwise inversion of x is defined as -(x+1).
                    case UnaryOperators.Invert:
                        value = -(intVal + 1);
                        return true;
                }
            }
        }

        value = 0;
        return false;
    }
    
    public static bool TryGetFloatValue(this Node node, out float value)
    {
        if (node is FloatConstant floatConstant)
        {
            value = floatConstant.FloatValue;
            return true;
        }

        if (node is Constant constant)
        {
            return constant.Value.TryGetFloatValue(out value);
        }

        if (node is BinOp binOp)
        {
            var left = binOp.Left.TryGetIntValue(out var leftVal);
            var right = binOp.Right.TryGetIntValue(out var rightVal);
            if (left && right)
            {
                switch (binOp.Operator)
                {
                    case BinaryOperators.Add:
                        value = leftVal + rightVal;
                        break;
                    case BinaryOperators.Sub:
                        value = leftVal - rightVal;
                        break;
                    case BinaryOperators.Mult:
                        value = leftVal * rightVal;
                        break;
                    //TODO:
                    case BinaryOperators.Div:
                        value = leftVal / rightVal;
                        break;
                    case BinaryOperators.Mod:
                        value = leftVal % rightVal;
                        break;
                    case BinaryOperators.Pow:
                        value = (int) Math.Pow(leftVal, rightVal);
                        break;
                    //TODO:
                    case BinaryOperators.FloorDiv:
                        value = leftVal / rightVal;
                        break;
                    // case BinaryOperators.MatMult:
                    //     break;
                    case BinaryOperators.BitAnd:
                        value = leftVal & rightVal;
                        break;
                    case BinaryOperators.BitOr:
                        value = leftVal | rightVal;
                        break;
                    case BinaryOperators.BitXor:
                        value = leftVal ^ rightVal;
                        break;
                    case BinaryOperators.LShift:
                        value = leftVal << rightVal;
                        break;
                    case BinaryOperators.RShift:
                        value = leftVal >> rightVal;
                        break;
                    default:
                        value = 0;
                        throw new NotImplementedException();
                }
                return true;
            }
        }

        if (node is UnaryOp unaryOp)
        {
            if (unaryOp.Operand.TryGetFloatValue(out var floatVal))
            {
                // https://docs.python.org/3/reference/expressions.html#unary-arithmetic-and-bitwise-operations
                switch (unaryOp.Operator)
                {
                    case UnaryOperators.USub:
                        value = floatVal * -1;
                        return true;
                    case UnaryOperators.UAdd:
                        value = Math.Abs(floatVal);
                        return true;
                    // The bitwise inversion of x is defined as -(x+1).
                    case UnaryOperators.Invert:
                        value = -(floatVal + 1);
                        return true;
                }
            }
        }

        value = 0;
        return false;
    }
    
    public static bool TryGetStringValue(this Node node, out string str)
    {
        if (node is StringConstant strConstant)
        {
            str = strConstant.StringValue;
            return true;
        }

        if (node is Constant constant)
        {
            return constant.Value.TryGetStringValue(out str);
        }

        if (node is BinOp binOp)
        {
            var leftStr = binOp.Left.TryGetStringValue(out var leftStrVal);
            var leftInt = binOp.Left.TryGetIntValue(out var leftIntVal);
            var rightStr = binOp.Right.TryGetStringValue(out var rightStrVal);
            var rightInt = binOp.Right.TryGetIntValue(out var rightIntVal);

            if (leftStr && rightStr && binOp.Operator is BinaryOperators.Add)
            {
                str = leftStrVal + rightStrVal;
                return true;
            }
            if (leftStr && rightInt && binOp.Operator is BinaryOperators.Mult)
            {
                str = MultiplyStringConstant(leftStrVal, rightIntVal);
                return true;
            }
            if (leftInt && rightStr && binOp.Operator is BinaryOperators.Mult)
            {
                str = MultiplyStringConstant(rightStrVal, leftIntVal);
                return true;
            }
        }
        str = null;
        return false;
    }
    
    public static bool TryGetBoolValue(this Node node, out bool value)
    {
        if (node is BoolConstant boolConstant)
        {
            value = boolConstant.BoolValue;
            return true;
        }
        if (node is Constant constant)
        {
            return constant.Value.TryGetBoolValue(out value);
        }
        if (node is BoolOp boolOp)
        {
            bool result;
            if (boolOp.Values[0].TryGetBoolValue(out var firstVal))
            {
                result = firstVal;
            }
            else
            {
                value = false;
                return false;
            }
           
            foreach (var item in boolOp.Values)
            {
                if (item.TryGetBoolValue(out var itemVal))
                {
                    switch (boolOp.Operator)
                    {
                        case BooleanOperators.And:
                            result = result && itemVal;
                            break;
                        case BooleanOperators.Or:
                            result = result || itemVal;
                            break;
                    }
                }
                else
                {
                    value = false;
                    return false;
                }
            }

            value = result;
            return true;
        }

        if (node is UnaryOp unaryOp && unaryOp.Operator is UnaryOperators.Not)
        {
            if (unaryOp.Operand.TryGetBoolValue(out var unaryVal))
            {
                value = !unaryVal;
                return true;
            }
        }

        value = false;
        return false;
    }

    //TODO: Remove, or expand rather?
    public static bool TryGetNameValue(this Node node, out string name)
    {
        if (node is Name nameNode)
        {
            name = nameNode.Id;
            return true;
        }

        name = null;
        return false;
    }

    public static string GetName(this Node node)
    {
        var nameNode = node as Name;
        return nameNode.Id;
    }

    public static bool TryGetNameAndIndex(this Node node, out string name, out int index)
    {
        if (node is Subscript subscript && subscript.Value.TryGetNameValue(out name))
        {
            return subscript.Slice.TryGetIntValue(out index);
        }
        else
        {
            name = null;
            index = 0;
            return false;
        }
    }
    
    public static string MultiplyStringConstant(string str, int count)
    {
        var res = "";
        for (var i = 0; i < count; i++)
        {
            res += str;
        }
        return res;
    }
    
    //TODO: Rename to GetPyType? Or get result type? This is for getting the type that will represent the result?
    public static PyType GetNodeType(this Node node, IrContext context)
    {
        switch (node)
        {
            //TODO: add every node possible!!
            case Name name:
            {
                var variable = context.GetVariable(name.Id);
                return variable.Type;
            }
            case Constant constant:
                if (constant.Value is IntConstant) return PyType.Int;
                if (constant.Value is FloatConstant) return PyType.Float;
                if (constant.Value is StringConstant) return PyType.String;
                if (constant.Value is BoolConstant) return PyType.Boolean;
                throw new NotImplementedException();
            case Assign assign:
                return assign.Value.GetNodeType(context);
            case AugAssign augAssign:
            {
                if (augAssign.Operation is BinaryOperators.Div) return PyType.Float;
                var leftType = augAssign.Target.GetNodeType(context);
                var rightType = augAssign.Value.GetNodeType(context);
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
                var leftType = binOp.Left.GetNodeType(context);
                var rightType = binOp.Right.GetNodeType(context);
                if (leftType == rightType) return leftType;
                if (leftType == PyType.Float || rightType == PyType.Float) return PyType.Float;
                throw new NotImplementedException();
            }
            case UnaryOp unaryOp:
                return unaryOp.Operand.GetNodeType(context);
            case BoolOp boolOp:
            {
                var types = boolOp.Values.Select(value => value.GetNodeType(context)).ToList();
                if (types.All(v => v == PyType.Boolean)) return PyType.Boolean;
                return PyType.Unknown;
            }
            case Compare:
                return PyType.Boolean;
            case Call:
                //TODO: Other return types
                return PyType.Int;
            case List:
                return PyType.List;
            case Subscript subscript:
            {
                var listName = subscript.Value.GetName();
                // Statically known index
                if (subscript.Slice.TryGetIntValue(out var index))
                {
                    var variable = context.GetVariable(listName);
                    return variable.ItemTypes[index];
                }
                // Unknown index
                else
                {
                    //TODO: Later, if we know that this list contains only one type, we can return that.
                    return PyType.Unknown;
                    // throw new NotImplementedException();
                }
            }
            default:
                throw new NotImplementedException();
        }
    }
    
    public static RangeValues GetRangeValues(this Call rangeCallNode)
    {
        if (rangeCallNode.Func is Name funcName && funcName.Id == "range")
        {
            var args = rangeCallNode.Args;

            var result = new RangeValues();
        
            if (args.Count == 1)
            {
                result.End = args[0];
                return result;
            }

            if (args.Count == 2)
            {
                result.Start = args[0];
                result.End = args[1];
                return result;
            }

            if (args.Count == 3)
            {
                result.Start = args[0];
                result.End = args[1];
                result.Increment = args[2];
                return result;
            }
            
            throw new NotImplementedException();
        }
        else
        {
            throw new ArgumentException();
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
                return IrOp.LShift;
            // >>
            case BinaryOperators.RShift:
                return IrOp.RShift;
            default:
                throw new NotImplementedException();
        }
    }

    public static IrOp ToJumpIrOp(this ComparisonOperator comparison, bool invert, bool isFloat)
    {
        switch (comparison)
        {
            case ComparisonOperators.Eq:
                return invert ? IrOp.JmpNotEq : IrOp.JmpEq;
            case ComparisonOperators.NotEq:
                return invert ? IrOp.JmpEq : IrOp.JmpNotEq;
            case ComparisonOperators.Lt:
                if (isFloat)
                {
                    return invert ? IrOp.JmpAboveEq : IrOp.JmpBelow;
                }
                return invert ? IrOp.JmpGreaterEq : IrOp.JmpLess;
            case ComparisonOperators.LtE:
                if (isFloat)
                {
                    return invert ? IrOp.JmpAbove : IrOp.JmpBelowEq;
                }
                return invert ? IrOp.JmpGreater : IrOp.JmpLessEq;
            case ComparisonOperators.Gt:
                if (isFloat)
                {
                    return invert ? IrOp.JmpBelowEq : IrOp.JmpAbove;
                }
                return invert ? IrOp.JmpLessEq : IrOp.JmpGreater;
            case ComparisonOperators.GtE:
                if (isFloat)
                {
                    return invert ? IrOp.JmpBelow : IrOp.JmpAboveEq;
                }
                return invert ? IrOp.JmpLess : IrOp.JmpGreaterEq;
            default:
                throw new NotImplementedException();
        }
    }

    //TODO: Some of these could be dangerous later too
    // NOTE: Should only contain cases where there is an EXACT one-to-one mapping, and semantically the same too
    public static AsmOp ToAsmOp(this IrOp op, bool isFloat = false)
    {
        switch (op)
        {
            case IrOp.Add:
                return isFloat ? AsmOp.Addss : AsmOp.Add;
            case IrOp.Sub:
                return isFloat ? AsmOp.Subss : AsmOp.Sub;
            case IrOp.Mult:
                return isFloat ? AsmOp.Mulss : AsmOp.Imul;
            case IrOp.Div:
                return isFloat ? AsmOp.Divss : AsmOp.Idiv;
            // TODO: Maybe this one should be removed later, for floats there's comiss, ucomiss for different cases.
            case IrOp.Compare:
                return isFloat ? AsmOp.Comiss : AsmOp.Cmp;
            case IrOp.Move:
                return isFloat ? AsmOp.Movss : AsmOp.Mov;
            case IrOp.Jump:
                return AsmOp.Jmp;
            case IrOp.JmpEq:
                return AsmOp.Je;
            case IrOp.JmpNotEq:
                return AsmOp.Jne;
            case IrOp.JmpGreater:
                return AsmOp.Jg;
            case IrOp.JmpAbove:
                return AsmOp.Ja;
            case IrOp.JmpGreaterEq:
                return AsmOp.Jge;
            case IrOp.JmpAboveEq:
                return AsmOp.Jae;
            case IrOp.JmpLess:
                return AsmOp.Jl;
            case IrOp.JmpBelow:
                return AsmOp.Jb;
            case IrOp.JmpLessEq:
                return AsmOp.Jle;
            case IrOp.JmpBelowEq:
                return AsmOp.Jbe;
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