using Python.Runtime;
using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.PythonAst;

// https://docs.python.org/3/library/ast.html

public class Node
{
    public static List<T> ConvertPyObjectList<T>(PyObject pyListObject, string attrName = null) where T : Node
    {
        return ConvertPyObjectList(pyListObject, attrName).Cast<T>().ToList();
    }
    
    public static List<Node> ConvertPyObjectList(PyObject pyListObject, string attrName = null)
    {
        var targetObj = pyListObject;
        if (attrName != null)
        {
            targetObj = pyListObject.GetAttr(attrName);
        }
        
        var result = new List<Node>();
        for (var i = 0; i < targetObj.Length(); i++)
        {
            var pyItem = targetObj.GetItem(i);
            var node = ConvertPyObject(pyItem);
            result.Add(node);
        }
        return result;
    }

    public static T ConvertPyObject<T>(PyObject pyObject, string attrName = null) where T : Node
    {
        return (T) ConvertPyObject(pyObject, attrName);
    }
    
    public static Node ConvertPyObject(PyObject pyObject, string attrName = null)
    {
        var targetObj = pyObject;
        if (attrName != null)
        {
            targetObj = pyObject.GetAttr(attrName);
        }

        var typeName = targetObj.GetPythonType().Name;
        switch (typeName)
        {
            // RootNodes
            case "Module":
                return new Module(targetObj);
            
            // LiteralNodes
            case "Constant":
                return new Constant(targetObj);
            case "int":
                return new IntConstant(targetObj);
            case "float":
                return new FloatConstant(targetObj);
            case "str":
                return new StringConstant(targetObj);
            case "bool":
                return new BoolConstant(targetObj);
            case "NoneType":
                return new NoneConstant();
            case "List":
                return new List(targetObj);
            case "Tuple":
                return new Tuple(targetObj);
            
            // VariableNodes
            case "Name":
                return new Name(targetObj);
            
            case "Store":
                return new Store();
            case "Load":
                return new Load();
            case "Del":
                return new Del();
            
            // ExpressionNodes
            case "Expr":
                return new Expr(targetObj);
            case "Call":
                return new Call(targetObj);
            
            case "UnaryOp":
                return new UnaryOp(targetObj);
            case "USub":
                return new UnaryOperators.USub();
            case "Not":
                return new UnaryOperators.Not();
            case "Invert":
                return new UnaryOperators.Invert();
            
            case "BinOp":
                return new BinOp(targetObj);
            case "Add":
                return new BinaryOperators.Add();
            case "Sub":
                return new BinaryOperators.Sub();
            case "Div":
                return new BinaryOperators.Div();
            case "Mult":
                return new BinaryOperators.Mult();
            case "Mod":
                return new BinaryOperators.Mod();
            case "Pow":
                return new BinaryOperators.Pow();
            case "FloorDiv":
                return new BinaryOperators.FloorDiv();
            case "MatMult":
                return new BinaryOperators.MatMult();
            case "BitAnd":
                return new BinaryOperators.BitAnd();
            case "BitOr":
                return new BinaryOperators.BitOr();
            case "BitXor":
                return new BinaryOperators.BitXor();
            case "LShift":
                return new BinaryOperators.LShift();
            case "RShift":
                return new BinaryOperators.RShift();
            
            case "BoolOp":
                return new BoolOp(targetObj);
            case "And":
                return new BooleanOperators.And();
            case "Or":
                return new BooleanOperators.Or();
            
            case "Compare":
                return new Compare(targetObj);
            case "Eq":
                return new ComparisonOperators.Eq();
            case "NotEq":
                return new ComparisonOperators.NotEq();
            case "Lt":
                return new ComparisonOperators.Lt();
            case "LtE":
                return new ComparisonOperators.LtE();
            case "Gt":
                return new ComparisonOperators.Gt();
            case "GtE":
                return new ComparisonOperators.GtE();
            
            // SubscriptNodes
            case "Subscript":
                return new Subscript(targetObj);
            case "Slice":
                return new Slice(targetObj);
            
            // ComprehensionNodes
            
            // StatementNodes
            case "Assign":
                return new Assign(targetObj);
            case "AugAssign":
                return new AugAssign(targetObj);
            case "Return":
                return new Return(targetObj);
            case "Break":
                return new Break();
            case "Continue":
                return new Continue();
            
            // ImportNodes
            
            // ControlFlowNodes
            case "If":
                return new If(targetObj);
            case "For":
                return new For(targetObj);
            case "While":
                return new While(targetObj);
            
            // PatternMatchingNodes
            
            // TypeParameterNodes
            
            // DefinitionNodes
            case "FunctionDef":
                return new FunctionDef(targetObj);
            case "arguments":
                return new Arguments(targetObj);
            case "arg":
                return new Arg(targetObj);
            
            default:
                throw new NotImplementedException();
        }
    }
}

public static class PythonAstExtensions
{
    public static bool TryComputeValue(this Node node, out object? value, out Type? type)
    {
        if (node.TryGetIntValue(out var intVal))
        {
            value = intVal;
            type = typeof(int);
            return true;
        }
        
        if (node.TryGetFloatValue(out var floatVal))
        {
            value = floatVal;
            type = typeof(float);
            return true;
        }

        if (node.TryGetBoolValue(out var boolVal))
        {
            value = boolVal;
            type = typeof(bool);
            return true;
        }

        if (node.TryGetStringValue(out var strVal))
        {
            value = strVal;
            type = typeof(string);
            return true;
        }

        value = null;
        type = null;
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
    
    public static Type GetNodeType(this Node node, Context context)
    {
        switch (node)
        {
            //TODO: add every node possible!!
            case Name name:
                var variable = context.GetVariable(name.Id);
                return variable.Type;
            case Constant constant:
                if (constant.Value is IntConstant) return typeof(int);
                if (constant.Value is FloatConstant) return typeof(float);
                if (constant.Value is StringConstant) return typeof(string);
                if (constant.Value is BoolConstant) return typeof(bool);
                throw new NotImplementedException();
            case Assign assign:
                return assign.Value.GetNodeType(context);
            case AugAssign augAssign:
                //TODO: Implicit conversions!!
                return augAssign.Value.GetNodeType(context);
            case BinOp binOp:
                if (binOp.Operator is BinaryOperators.Div) return typeof(float);
                var leftType = binOp.Left.GetNodeType(context);
                var rightType = binOp.Left.GetNodeType(context);
                if (leftType == rightType) return leftType;
                // TODO: Implicit conversions!!
                if (leftType == typeof(float) || rightType == typeof(float)) return typeof(float);
                throw new NotImplementedException();
            case UnaryOp unaryOp:
                return unaryOp.Operand.GetNodeType(context);
            case BoolOp _:
                return typeof(bool);
            case Compare compare:
                return typeof(bool);
            case Subscript subscript:
                if (subscript.TryGetNameAndIndex(out var listName, out var index))
                {
                    var item = context.GetListItem(listName, index);
                    return item.Type;
                }
                else
                {
                    subscript.Value.TryGetNameValue(out var listName2);
                    var baseVar = context.GetVariable(listName2); 
                    return baseVar.Type;
                }
            case Call _:
                //TODO: Other return types
                return typeof(int);
            default:
                throw new NotImplementedException();
        }
    }
    
    public static Type GetNodeType(this Node node, IrContext context)
    {
        switch (node)
        {
            //TODO: add every node possible!!
            case Name name:
                var variable = context.GetVariable(name.Id);
                return variable.Type;
            case Constant constant:
                if (constant.Value is IntConstant) return typeof(int);
                if (constant.Value is FloatConstant) return typeof(float);
                if (constant.Value is StringConstant) return typeof(string);
                if (constant.Value is BoolConstant) return typeof(bool);
                throw new NotImplementedException();
            case Assign assign:
                return assign.Value.GetNodeType(context);
            case AugAssign augAssign:
                //TODO: Implicit conversions!!
                return augAssign.Value.GetNodeType(context);
            case BinOp binOp:
            {
                // GYERE APA KEZDŐDIK
                //TODO: int pow return type depends on exponent being negative or not. how to handle that? we might have to dip into dynamic types yikes
                // What if pow always returns floats? i mean... there will be impl. differences anyway. how far can we stray.
                // Maybe this issue will come back again when dealing with functions in depth. Think about it then.
                // Well we only have to decide if it should go in regular or xmm reg. That we can do easily, but it breaks later type info
                if (binOp.Operator is BinaryOperators.Div) return typeof(float);
                var leftType = binOp.Left.GetNodeType(context);
                var rightType = binOp.Right.GetNodeType(context);
                if (leftType == rightType) return leftType;
                if (leftType == typeof(float) || rightType == typeof(float)) return typeof(float);
                throw new NotImplementedException();
            }
            case UnaryOp unaryOp:
                return unaryOp.Operand.GetNodeType(context);
            case BoolOp boolOp:
            {
                var types = boolOp.Values.Select(value => value.GetNodeType(context)).ToList();
                if (types.All(v => v == typeof(bool))) return typeof(bool);
                return typeof(UnknownType);
            }
            case Compare compare:
                return typeof(bool);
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
                return typeof(int);
            default:
                throw new NotImplementedException();
        }
    }
}