using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class FunctionDef : Node
{
    // https://docs.python.org/3/library/ast.html#ast.FunctionDef
    public FunctionDef(PyObject pyObject)
    {
        Name = ConvertPyObject(pyObject, "Name").ToString();
        Args = ConvertPyObject(pyObject, "args");
        Body = ConvertPyObjectList(pyObject, "body");
        DecoratorList = ConvertPyObjectList(pyObject, "decorator_list");
        Returns = ConvertPyObject(pyObject, "returns");
        TypeParams = ConvertPyObjectList(pyObject, "type_params");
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