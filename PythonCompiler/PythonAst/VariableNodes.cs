using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class Name : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Name
    public Name(PyObject pyNameObject)
    {
        Id = pyNameObject.GetAttr("id").ToString();
    }

    public string Id;

    // NOTE: Can be 'Load', 'Store', 'Del'
    // Variable references can be used to load the value of a variable, to assign a new value to it, or to delete it.
    // Variable references are given a context to distinguish these cases.
    public Node Ctx;
}

public class Load : Node
{
}

public class Store : Node
{
}

public class Del : Node
{
}

public class Starred : Node
{
}