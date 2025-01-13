using Python.Runtime;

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
            case "str":
                return new StringConstant(targetObj);
            case "NoneType":
                return new NoneConstant();
            case "List":
                return new List(targetObj);
            case "Tuple":
                return new Tuple(targetObj);
            
            // VariableNodes
            case "Name":
                return new Name(targetObj);
            
            // ExpressionNodes
            case "Expr":
                return new Expr(targetObj);
            case "Call":
                return new Call(targetObj);
            case "UnaryOp":
                return new UnaryOp(targetObj);
            case "USub":
                return new UnaryOperators.USub();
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
            case "Return":
                return new Return(targetObj);
            
            // ImportNodes
            
            // ControlFlowNodes
            case "If":
                return new If(targetObj);
            case "For":
                return new For(targetObj);
            // PatternMatchingNodes
            
            // TypeParameterNodes
            
            // DefinitionNodes
            case "FunctionDef":
                return new FunctionDef(targetObj);
            case "arguments":
                return new Arguments(targetObj);
            
            default:
                throw new NotImplementedException();
        }
    }
}

public static class PythonAstExtensions
{
    public static bool TryGetNodeValue(this Node node, out int value)
    {
        if (node is IntConstant intConstant)
        {
            value = intConstant.IntValue;
            return true;
        }

        if (node is Constant constant)
        {
            var success = constant.Value.TryGetNodeValue(out int intVal);
            value = intVal;
            return success;
        }

        if (node is BinOp binOp)
        {
            var left = binOp.Left.TryGetNodeValue(out int leftVal);
            var right = binOp.Right.TryGetNodeValue(out int rightVal);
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
                    // case BinaryOperators.BitAnd:
                    //     break;
                    // case BinaryOperators.BitOr:
                    //     break;
                    // case BinaryOperators.BitXor:
                    //     break;
                    // case BinaryOperators.FloorDiv:
                    //     break;
                    // case BinaryOperators.LShift:
                    //     break;
                    // case BinaryOperators.MatMult:
                    //     break;
                    // case BinaryOperators.RShift:
                    //     break;
                    default:
                        value = 0;
                        throw new NotImplementedException();
                }
                return true;
            }
        }

        if (node is UnaryOp unaryOp)
        {
            var success = TryGetNodeValue(unaryOp.Operand, out int intVal);
            switch (unaryOp.Operator)
            {
                case UnaryOperators.USub:
                    value = intVal * -1;
                    break;
                case UnaryOperators.UAdd:
                    value = Math.Abs(intVal);
                    break;
                // case UnaryOperators.Not:
                //     break;
                // case UnaryOperators.Invert:
                //     break;
                default:
                    throw new NotImplementedException();
            }
            return success;
        }

        value = 0;
        return false;
    }
    
    public static bool TryGetNodeValue(this Node node, out string nameValue)
    {
        if (node is Name name)
        {
            nameValue = name.Id;
            return true;
        }
        nameValue = null;
        return false;
    }
    
    public static int ToInt(this Node node)
    {
        return ((IntConstant) ((Constant) node).Value).IntValue;
    }
    
    public static string ToString(this Node node)
    {
        return ((StringConstant) ((Constant) node).Value).StringValue;
    }
}