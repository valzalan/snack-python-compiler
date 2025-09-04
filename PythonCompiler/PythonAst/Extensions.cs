using PythonCompiler.Ir;
using ValueType = PythonCompiler.Assembly.ValueType;

namespace PythonCompiler.PythonAst;

public static class PythonAstExtensions
{
    public static bool TryComputeValue(this Node node, out object? value, out ValueType type)
    {
        if (node.TryGetIntValue(out var intVal))
        {
            value = intVal;
            type = ValueType.Int;
            return true;
        }
        
        if (node.TryGetFloatValue(out var floatVal))
        {
            value = floatVal;
            type = ValueType.Float;
            return true;
        }

        if (node.TryGetBoolValue(out var boolVal))
        {
            value = boolVal;
            type = ValueType.Boolean;
            return true;
        }

        if (node.TryGetStringValue(out var strVal))
        {
            value = strVal;
            type = ValueType.String;
            return true;
        }

        value = null;
        type = ValueType.Unknown;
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
            var left = binOp.Left.TryGetIntValue(out int leftVal);
            var right = binOp.Right.TryGetIntValue(out int rightVal);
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
            var leftStr = binOp.Left.TryGetStringValue(out string leftStrVal);
            var leftInt = binOp.Left.TryGetIntValue(out int leftIntVal);
            var rightStr = binOp.Right.TryGetStringValue(out string rightStrVal);
            var rightInt = binOp.Right.TryGetIntValue(out int rightIntVal);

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

    //TODO: Remove?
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
    
    // public static Type GetNodeType(this Node node, Context context)
    // {
    //     switch (node)
    //     {
    //         //TODO: add every node possible!!
    //         case Name name:
    //             var variable = context.GetVariable(name.Id);
    //             return variable.Type;
    //         case Constant constant:
    //             if (constant.Value is IntConstant) return typeof(int);
    //             if (constant.Value is FloatConstant) return typeof(float);
    //             if (constant.Value is StringConstant) return typeof(string);
    //             if (constant.Value is BoolConstant) return typeof(bool);
    //             throw new NotImplementedException();
    //         case Assign assign:
    //             return assign.Value.GetNodeType(context);
    //         case AugAssign augAssign:
    //             //TODO: Implicit conversions!!
    //             return augAssign.Value.GetNodeType(context);
    //         case BinOp binOp:
    //             if (binOp.Operator is BinaryOperators.Div) return typeof(float);
    //             var leftType = binOp.Left.GetNodeType(context);
    //             var rightType = binOp.Left.GetNodeType(context);
    //             if (leftType == rightType) return leftType;
    //             // TODO: Implicit conversions!!
    //             if (leftType == typeof(float) || rightType == typeof(float)) return typeof(float);
    //             throw new NotImplementedException();
    //         case UnaryOp unaryOp:
    //             return unaryOp.Operand.GetNodeType(context);
    //         case BoolOp _:
    //             return typeof(bool);
    //         case Compare compare:
    //             return typeof(bool);
    //         case Subscript subscript:
    //             if (subscript.TryGetNameAndIndex(out var listName, out var index))
    //             {
    //                 var item = context.GetListItem(listName, index);
    //                 return item.Type;
    //             }
    //             else
    //             {
    //                 subscript.Value.TryGetNameValue(out var listName2);
    //                 var baseVar = context.GetVariable(listName2); 
    //                 return baseVar.Type;
    //             }
    //         case Call _:
    //             //TODO: Other return types
    //             return typeof(int);
    //         default:
    //             throw new NotImplementedException();
    //     }
    // }
    
    public static ValueType GetNodeType(this Node node, IrContext context)
    {
        switch (node)
        {
            //TODO: add every node possible!!
            case Name name:
                var variable = context.GetVariable(name.Id);
                return variable.Type;
            case Constant constant:
                if (constant.Value is IntConstant) return ValueType.Int;
                if (constant.Value is FloatConstant) return ValueType.Float;
                if (constant.Value is StringConstant) return ValueType.String;
                if (constant.Value is BoolConstant) return ValueType.Boolean;
                throw new NotImplementedException();
            case Assign assign:
                return assign.Value.GetNodeType(context);
            case AugAssign augAssign:
            {
                if (augAssign.Operation is BinaryOperators.Div) return ValueType.Float;
                var leftType = augAssign.Target.GetNodeType(context);
                var rightType = augAssign.Value.GetNodeType(context);
                if (leftType == rightType) return leftType;
                if (leftType == ValueType.Float || rightType == ValueType.Float) return ValueType.Float;
                throw new NotImplementedException();
            }
            case BinOp binOp:
            {
                // GYERE APA KEZDŐDIK
                //TODO: int pow return type depends on exponent being negative or not. how to handle that? we might have to dip into dynamic types yikes
                // What if pow always returns floats? i mean... there will be impl. differences anyway. how far can we stray.
                // Maybe this issue will come back again when dealing with functions in depth. Think about it then.
                // Well we only have to decide if it should go in regular or xmm reg. That we can do easily, but it breaks later type info
                if (binOp.Operator is BinaryOperators.Div) return ValueType.Float;
                var leftType = binOp.Left.GetNodeType(context);
                var rightType = binOp.Right.GetNodeType(context);
                if (leftType == rightType) return leftType;
                if (leftType == ValueType.Float || rightType == ValueType.Float) return ValueType.Float;
                throw new NotImplementedException();
            }
            case UnaryOp unaryOp:
                return unaryOp.Operand.GetNodeType(context);
            case BoolOp boolOp:
            {
                var types = boolOp.Values.Select(value => value.GetNodeType(context)).ToList();
                if (types.All(v => v == ValueType.Boolean)) return ValueType.Boolean;
                return ValueType.Unknown;
            }
            case Compare compare:
                return ValueType.Boolean;
            // case Subscript subscript:
            //     // if (subscript.TryGetNameAndIndex(out var listName, out var index))
            //     // {
            //     //     var item = context.GetListItem(listName, index);
            //     //     return item.Type;
            //     // }
            //     // else
            //     // {
            //         subscript.Value.TryGetNameValue(out var listName2);
            //         var baseVar = context.GetVariable(listName2); 
            //         return baseVar.Type;
            //     // }
            case Call _:
                //TODO: Other return types
                return ValueType.Int;
            case List _:
                return ValueType.List;
            case Subscript _:
                //TODO: !!!!
                return ValueType.Int;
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
}