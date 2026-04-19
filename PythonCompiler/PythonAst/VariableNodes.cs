using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class Name : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Name
    public Name(PyObject pyObject)
    {
        Id = pyObject.GetAttr("id").ToNode().ToString();
        Ctx = pyObject.GetAttr("ctx").ToNode<ReferenceContext>();
    }

    public string Id;

    // NOTE: Can be 'Load', 'Store', 'Del'
    // Variable references can be used to load the value of a variable, to assign a new value to it, or to delete it.
    // Variable references are given a context to distinguish these cases.
    public ReferenceContext Ctx;
}

public class ReferenceContext : Node
{
    
}

public class Load : ReferenceContext
{
}

public class Store : ReferenceContext
{
}

public class Del : ReferenceContext
{
}

public class Starred : Node
{
}