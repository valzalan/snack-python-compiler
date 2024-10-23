using Python.Runtime;

namespace python_compiler_dotnet;

// https://docs.python.org/3/library/ast.html

public class Node
{
}

public static class PythonAst
{
    public static Node ConvertPyObject(PyObject pyObject)
    {
        var typeName = pyObject.GetPythonType().Name;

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