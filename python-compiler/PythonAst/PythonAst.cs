using Python.Runtime;

namespace python_compiler_dotnet;

// https://docs.python.org/3/library/ast.html

public class Node
{
}

public static class PythonAst
{
    public static Module ConvertPyModule(PyObject pyObject)
    {
        var result = new Module();
        var body = pyObject.GetAttr("body");

        for (var i = 0; i < body.Length(); i++)
        {
            var item = body.GetItem(i);
            // result.Expressions.Add(ConvertPyExpression(item));
        }
        
        return result;
    }
    
    public static object ConvertPyConstant(PyObject pyObject)
    {
        var value = pyObject.GetAttr("value");
        var result = ConvertPyObject(value);
        return result;
    }
    
    public static int ConvertPyInteger(PyObject pyObject)
    {
        var pyInt = new PyInt(pyObject);
        return pyInt.ToInt32();
    }
    
    public static string ConvertPyString(PyObject pyObject)
    {
        var pyStr = new PyString(pyObject);
        return pyStr.ToString();
    }
    
    public static Expr ConvertPyExpression(PyObject pyObject)
    {
        var value = pyObject.GetAttr("value");
        var result = ConvertPyObject(value);
        return result as Expr;
    }
    
    public static Assignment ConvertPyAssignment(PyObject pyObject)
    {
        var pyTargets = pyObject.GetAttr("targets");
        //TODO: Multiple targets possible?
        var pyTargetItem = pyTargets.GetItem(0);
        var name = pyTargetItem.GetAttr("id").ToString();
        var pyConstant = pyObject.GetAttr("value");
        var constant = ConvertPyConstant(pyConstant);
        return new Assignment(name, constant);
    }
    
    public static Function ConvertPyFunction(PyObject pyObject)
    {
        var name = pyObject.GetAttr("id");
        var result = new Function(name.ToString());
        return result;
    }
    
    public static FunctionCall ConvertPyFunctionCall(PyObject pyObject)
    {
        var pyFuncObject = pyObject.GetAttr("func");
        var func = ConvertPyFunction(pyFuncObject);
        var pyArgs = pyObject.GetAttr("args");
        for (var i = 0; i < pyArgs.Length(); i++)
        {
            var item = pyArgs.GetItem(i);
            func.Arguments.Add(ConvertPyVariable(item));
        }
        return new FunctionCall(func);
    }
    
    public static Variable ConvertPyVariable(PyObject pyObject)
    {
        //TODO: Extract name from source file
        //TODO: *args, **kwargs case?
        // var pyType = pyObject.GetPythonType().Name;
        var nameStr = "";
        var constant = ConvertPyConstant(pyObject);
        var result = new Variable(nameStr, constant);
        return result;
    }

    public static string ConvertPyName(PyObject pyNameObject)
    {
        return pyNameObject.GetAttr("id").ToString();
    }
    
    public static object ConvertPyObject(PyObject pyObject)
    {
        var typeName = pyObject.GetPythonType().Name;
        var nodeType = ParseNodeType(typeName);
        
        // switch (nodeType)
        // {
        //     case RootNodeType.Module:
        //         return ConvertPyModule(pyObject);
        //     case ExpressionNodeType.Expr:
        //         return ConvertPyExpression(pyObject);
        //     case StatementNodeType.Assign:
        //         return ConvertPyAssignment(pyObject);
        //     case DefinitionNodeType.FunctionDef:
        //         return ConvertPyFunction(pyObject);
        //     case ExpressionNodeType.Call:
        //         return ConvertPyFunctionCall(pyObject);
        //     default:
        //         throw new ArgumentException();
        // }
        return default;
    }
    
    public static Type ParseNodeType(string pyTypeName)
    {
        // switch (pyTypeName)
        // {
        //     case "Module":
        //         return NodeType.Module;
        //     case "Expr":
        //         return NodeType.Expression;
        //     case "Assign":
        //         return NodeType.Assignment;
        //     case "FunctionType":
        //         return NodeType.Function;
        //     case "Call":
        //         return NodeType.FunctionCall;
        //     case "Constant":
        //         return NodeType.Constant;
        //     //TODO: Confusing maybe?
        //     case "Name":
        //         return NodeType.Identifier;
        //     case "str":
        //         return NodeType.String;
        //     case "int":
        //         return NodeType.Integer;
        //     default:
        //         throw new ArgumentOutOfRangeException();
        // }
        return default;
    }
}