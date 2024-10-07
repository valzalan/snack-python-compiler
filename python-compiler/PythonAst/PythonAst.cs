using Python.Runtime;

namespace python_compiler_dotnet;

// https://docs.python.org/3/library/ast.html

public static class PythonAst
{
    public static Node ConvertPyObject(PyObject pyObject)
    {
        var typeName = pyObject.GetPythonType().Name;
        var nodeType = ConvertNodeType(typeName);

        switch (nodeType)
        {
            case NodeType.Module:
                return Module.Convert(pyObject);
            case NodeType.Expression:
                return Expression.Convert(pyObject);
            case NodeType.Assignment:
                return Assignment.Convert(pyObject);
            case NodeType.Function:
                return Function.Convert(pyObject);
            case NodeType.FunctionCall:
                return FunctionCall.Convert(pyObject);
            case NodeType.Variable:
                return Variable.Convert(pyObject);
            case NodeType.Constant:
                return Constant.Convert(pyObject);
            
            case NodeType.String:
                return StringConstant.Convert(pyObject);
            case NodeType.Integer:
                return IntegerConstant.Convert(pyObject);
            
            default: 
                throw new ArgumentOutOfRangeException();
        }
    }
    
    public static NodeType ConvertNodeType(string pyTypeName)
    {
        switch (pyTypeName)
        {
            case "Module":
                return NodeType.Module;
            case "Expr":
                return NodeType.Expression;
            case "Assign":
                return NodeType.Assignment;
            case "FunctionType":
                return NodeType.Function;
            case "Call":
                return NodeType.FunctionCall;
            case "Constant":
                return NodeType.Constant;
            case "str":
                return NodeType.String;
            case "int":
                return NodeType.Integer;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}

//TODO: Useful?
public abstract class Node
{
    
}

public enum NodeType
{
    Module,
    Expression,
    Assignment,
    Function,
    FunctionCall,
    Variable,
    Constant,
    
    String,
    Integer,
}

public class Module : Node
{
    public List<Expression> Expressions { get; set; } = [];
    
    public static Module Convert(PyObject pyObject)
    {
        var result = new Module();
        var body = pyObject.GetAttr("body");

        for (var i = 0; i < body.Length(); i++)
        {
            var item = body.GetItem(i);
            result.Expressions.Add(Expression.Convert(item));
        }
        
        return result;
    }
}