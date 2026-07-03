using PythonCompiler.Ir;

namespace PythonCompiler.Ast;

//TODO: Maybe these belong to IR actually
public static class AstExtensions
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
    
    public static bool TryGetIntValue(this Node node, out int value, bool coerce = false)
    {
        switch (node)
        {
            case IntConstant i:
                value = i.Value;
                return true;
            case BoolConstant b:
                value = b.Value ? 1 : 0;
                return coerce;
            case Constant c:
                return c.Value.TryGetIntValue(out value, coerce);
            case BinOp b:
                var left = b.Left.TryGetIntValue(out var leftVal, true);
                var right = b.Right.TryGetIntValue(out var rightVal, true);
                if (left && right)
                {
                    value = ComputeIntBinOp(b.Operator, leftVal, rightVal);
                    return true;
                }
                break;
            case UnaryOp u:
                if (u.Operand.TryGetIntValue(out var intVal))
                {
                    value = ComputeIntUnaryOp(u.Operator, intVal);
                    return true;
                }
                break;
        }

        value = 0;
        return false;
    }
    
    public static bool TryGetFloatValue(this Node node, out double value, bool coerce = false)
    {
        switch (node)
        {
            case FloatConstant f:
                value = f.Value;
                return true;
            case IntConstant i:
                value = i.Value;
                return coerce;
            case BoolConstant b:
                value = b.Value ? 1 : 0;
                return coerce;
            case Constant c:
                return c.Value.TryGetFloatValue(out value, coerce);
            case BinOp b:
                var left = b.Left.TryGetFloatValue(out var leftVal, true);
                var right = b.Right.TryGetFloatValue(out var rightVal, true);
                if (left && right)
                {
                    value = ComputeFloatBinOp(b.Operator, leftVal, rightVal);
                    return true;
                }
                break;
            case UnaryOp u:
                if (u.Operand.TryGetFloatValue(out var floatVal))
                {
                    value = ComputeFloatUnaryOp(u.Operator, floatVal);
                    return true;
                }
                break;
        }

        value = 0;
        return false;
    }
    
    public static bool TryGetStringValue(this Node node, out string value)
    {
        switch (node)
        {
            case StringConstant s:
                value = s.Value;
                return true;
            case Constant c:
                return c.Value.TryGetStringValue(out value);
            case BinOp b:
                var leftStr = b.Left.TryGetStringValue(out var leftStrVal);
                var leftInt = b.Left.TryGetIntValue(out var leftIntVal);
                var rightStr = b.Right.TryGetStringValue(out var rightStrVal);
                var rightInt = b.Right.TryGetIntValue(out var rightIntVal);

                if (leftStr && rightStr && b.Operator is BinaryOperators.Add)
                {
                    value = leftStrVal + rightStrVal;
                    return true;
                }
                if (leftStr && rightInt && b.Operator is BinaryOperators.Mult)
                {
                    value = MultiplyStringConstant(leftStrVal, rightIntVal);
                    return true;
                }
                if (leftInt && rightStr && b.Operator is BinaryOperators.Mult)
                {
                    value = MultiplyStringConstant(rightStrVal, leftIntVal);
                    return true;
                }
                break;
        }

        value = null;
        return false;
    }
    
    public static bool TryGetBoolValue(this Node node, out bool value)
    {
        switch (node)
        {
            case BoolConstant b:
                value = b.Value;
                return true;
            case Constant c:
                return c.Value.TryGetBoolValue(out value);
            case BoolOp boolOp:
                return boolOp.TryGetBoolValue(out value);
            case UnaryOp unaryOp:
                return unaryOp.TryGetBoolValue(out value);
            case Compare compare:
                //TODO:
                // return compare.TryGetBoolValue(out value);
            default:
                value = false;
                return false;
        }
    }
    
    private static bool TryGetBoolValue(this BoolOp boolOp, out bool value)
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

    private static bool TryGetBoolValue(this UnaryOp unaryOp, out bool value)
    {
        value = false;
        switch (unaryOp.Operator)
        {
            case UnaryOperators.Not:
                if (unaryOp.Operand.TryGetBoolValue(out var unaryVal))
                {
                    value = !unaryVal;
                    return true;
                }
                return false;
            default:
                return false;
        }
    }

    private static int ComputeIntBinOp(BinaryOperator op, int a, int b)
    {
        switch (op)
        {
            case BinaryOperators.Add:
                return a + b;
            case BinaryOperators.Sub:
                return a - b;
            case BinaryOperators.Mult:
                return a * b;
            case BinaryOperators.Div:
                return a / b;
            case BinaryOperators.Mod:
                return a % b;
            case BinaryOperators.Pow:
                return (int) Math.Pow(a, b);
            case BinaryOperators.FloorDiv:
                return a / b;
            case BinaryOperators.BitAnd:
                return a & b;
            case BinaryOperators.BitOr:
                return a | b;
            case BinaryOperators.BitXor:
                return a ^ b;
            case BinaryOperators.LShift:
                return a << b;
            case BinaryOperators.RShift:
                return a >> b;
            default:
                throw new Exception($"Binary operator {op} not defined for ints.");
        }
    }

    private static double ComputeFloatBinOp(BinaryOperator op, double a, double b)
    {
        switch (op)
        {
            case BinaryOperators.Add:
                return a + b;
            case BinaryOperators.Sub:
                return a - b;
            case BinaryOperators.Mult:
                return a * b;
            //TODO:?
            case BinaryOperators.Div:
                return a / b;
            case BinaryOperators.Mod:
                return a % b;
            case BinaryOperators.Pow:
                return Math.Pow(a, b);
            //TODO:?
            case BinaryOperators.FloorDiv:
                return a / b;
            default:
                throw new Exception($"Binary operator {op} not defined for floats.");
        }
    }

    private static int ComputeIntUnaryOp(UnaryOperator op, int a)
    {
        switch (op)
        {
            case UnaryOperators.USub:
                return a * -1;
            case UnaryOperators.UAdd:
                return Math.Abs(a);
            case UnaryOperators.Invert:
                return -(a + 1);
            default:
                throw new Exception($"Unary operator {op} not defined for integers.");
        }
    }

    private static double ComputeFloatUnaryOp(UnaryOperator op, double a)
    {
        switch (op)
        {
            case UnaryOperators.USub:
                return a * -1;
            case UnaryOperators.UAdd:
                return Math.Abs(a);
            case UnaryOperators.Invert:
                return -(a + 1);
            default:
                throw new Exception($"Unary operator {op} not defined for floats.");
        }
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
        switch (node)
        {
            case Name nameNode:
                return nameNode.Id;
            case Attribute attrNode:
                return attrNode.Value.GetName();
            default:
                throw new Exception();
        }
    }
    
    public static List<Name> CollectNames(this Node node)
    {
        var result = new List<Name>();
        CollectNamesInto(node, result);
        return result;
    }

    private static void CollectNamesInto(Node node, List<Name> result)
    {
        switch (node)
        {
            case Name name:
                result.Add(name);
                return;
            case BinOp binOp:
                CollectNamesInto(binOp.Left, result);
                CollectNamesInto(binOp.Right, result);
                return;
            case UnaryOp unaryOp:
                CollectNamesInto(unaryOp.Operand, result);
                return;
            case BoolOp boolOp:
                foreach (var value in boolOp.Values) CollectNamesInto(value, result);
                return;
            case Compare compare:
                CollectNamesInto(compare.Left, result);
                foreach (var comparator in compare.Comparators) CollectNamesInto(comparator, result);
                return;
            case Call call:
                //TODO: Have to avoid adding builtins into scope locals
                CollectNamesInto(call.Func, result);
                foreach (var arg in call.Args) CollectNamesInto(arg, result);
                return;
            case Attribute attribute:
                CollectNamesInto(attribute.Value, result);
                return;
            case Subscript subscript:
                CollectNamesInto(subscript.Value, result);
                CollectNamesInto(subscript.Slice, result);
                return;
            case Slice slice:
                CollectNamesInto(slice.Lower, result);
                CollectNamesInto(slice.Upper, result);
                return;
            case IfExp ifExp:
                CollectNamesInto(ifExp.Test, result);
                CollectNamesInto(ifExp.Body, result);
                CollectNamesInto(ifExp.OrElse, result);
                return;
            case For forNode:
                CollectNamesInto(forNode.Target, result);
                CollectNamesInto(forNode.Iter, result);
                return;
            case If ifNode:
                CollectNamesInto(ifNode.Test, result);
                return;
            case While whileNode:
                CollectNamesInto(whileNode.Test, result);
                return;
            case List list:
                foreach (var element in list.Elements) CollectNamesInto(element, result);
                return;
            case Tuple tuple:
                foreach (var element in tuple.Elements) CollectNamesInto(element, result);
                return;
            case Set set:
                foreach (var element in set.Elements) CollectNamesInto(element, result);
                return;
            case Dict dict:
                foreach (var key in dict.Keys) CollectNamesInto(key, result);
                foreach (var value in dict.Values) CollectNamesInto(value, result);
                return;
            case Expr expr:
                CollectNamesInto(expr.Value, result);
                return;
            case Assign assign:
                foreach (var target in assign.Targets) CollectNamesInto(target, result);
                CollectNamesInto(assign.Value, result);
                return;
            case AugAssign augAssign:
                CollectNamesInto(augAssign.Target, result);
                CollectNamesInto(augAssign.Value, result);
                return;
            case Return ret:
                CollectNamesInto(ret.Value, result);
                return;
            default:
                return;
        }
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