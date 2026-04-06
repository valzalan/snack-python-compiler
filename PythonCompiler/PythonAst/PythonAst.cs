using Python.Runtime;
using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.PythonAst;

// https://docs.python.org/3/library/ast.html

public class Node
{
    public static List<T> ConvertPyObjectList<T>(PyObject pyListObject, string? attrName = null) where T : Node
    {
        return ConvertPyObjectList(pyListObject, attrName).Cast<T>().ToList();
    }
    
    public static List<Node> ConvertPyObjectList(PyObject pyListObject, string? attrName = null)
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

    public static T ConvertPyObject<T>(PyObject pyObject, string? attrName = null) where T : Node
    {
        return (T) ConvertPyObject(pyObject, attrName);
    }
    
    public static Node ConvertPyObject(PyObject pyObject, string? attrName = null)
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
            case "Attribute":
                return new Attribute(targetObj);
            case "UnaryOp":
                return new UnaryOp(targetObj);
            case "UAdd":
                return new UnaryOperators.UAdd();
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