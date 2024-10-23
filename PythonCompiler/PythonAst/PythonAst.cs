using Python.Runtime;

namespace PythonCompiler.PythonAst;

// https://docs.python.org/3/library/ast.html

public class Node
{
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
                return new Module(pyObject);
            
            // LiteralNodes
            case "Constant":
                return new Constant(pyObject);
            case "int":
                return new IntConstant(pyObject);
            case "str":
                return new StringConstant(pyObject);
            
            // VariableNodes
            case "Name":
                return new Name(pyObject);
            
            // ExpressionNodes
            case "Expr":
                return new Expr(pyObject);
            case "Call":
                return new Call(pyObject);
            
            // SubscriptNodes
            
            // ComprehensionNodes
            
            // StatementNodes
            case "Assign":
                return new Assign(pyObject);
            
            // ImportNodes
            
            // ControlFlowNodes
            
            // PatternMatchingNodes
            
            // TypeParameterNodes
            
            // DefinitionNodes
            
            default:
                throw new ArgumentException();
        }
    }
}