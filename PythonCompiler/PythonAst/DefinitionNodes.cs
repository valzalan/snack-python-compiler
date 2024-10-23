using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class FunctionDef : Node
{
    // https://docs.python.org/3/library/ast.html#ast.FunctionDef
    public FunctionDef(PyObject pyFunctionDefObject)
    {
        Name = ConvertPyObject(pyFunctionDefObject, "Name").ToString();
        Args = ConvertPyObject(pyFunctionDefObject, "args");
        Body = ConvertPyObjectList(pyFunctionDefObject, "body");
        DecoratorList = ConvertPyObjectList(pyFunctionDefObject, "decorator_list");
        Returns = ConvertPyObject(pyFunctionDefObject, "returns");
        TypeParams = ConvertPyObjectList(pyFunctionDefObject, "type_params");
    }

    public string Name;
    
    //TODO: 'Arguments' node type?
    public Node Args;
    
    public List<Node> Body;
    
    // decorator_list is the list of decorators to be applied, stored outermost first (i.e. the first in the list will be applied last).
    public List<Node> DecoratorList;
    
    public Node Returns;
    
    //TODO:?
    public List<Node> TypeParams;
}

public class Lambda : Node
{
}

public class ClassDef : Node
{
}

public class AsyncFunctionDef : Node
{
}