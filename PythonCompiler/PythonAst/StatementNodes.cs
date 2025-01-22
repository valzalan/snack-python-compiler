using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class Assign : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Assign
    public Assign(PyObject pyObject)
    {
        Targets = ConvertPyObjectList(pyObject, "targets");
        Value = ConvertPyObject(pyObject, "value");
    }

    //TODO: Name nodes?
    public List<Node> Targets;

    //TODO: 'Constant' or 'Name' or anything?
    public Node Value;
}

public class AnnAssign : Node
{
    // https://docs.python.org/3/library/ast.html#ast.AnnAssign
    public AnnAssign(PyObject pyObject)
    {
        Target = ConvertPyObject(pyObject, "target");
        Annotation = ConvertPyObject(pyObject, "annotation");
        Value = ConvertPyObject(pyObject, "value");
        // TODO:
        // Simple = ConvertPyObject(pyObject, "simple") == 0;
    }

    // NOTE: Name, Attribute or Subscript
    public Node Target;
    // NOTE: Constant or Name node
    public Node Annotation;
    // NOTE: Optional
    public Node Value;

    // NOTE: false indicates "Complex"
    // A “simple” target consists solely of a Name node that does not appear between parentheses;
    // all other targets are considered complex.
    // Only simple targets appear in the __annotations__ dictionary of modules and classes.
    public bool Simple;
}

public class AugAssign : Node
{
    // https://docs.python.org/3/library/ast.html#ast.AugAssign
    public AugAssign(PyObject pyObject)
    {
        Target = ConvertPyObject(pyObject, "target");
        Operation = ConvertPyObject(pyObject, "op");
        Value = ConvertPyObject(pyObject, "value");
    }
    
    // NOTE: The target attribute cannot be of class Tuple or List, unlike the targets of Assign.
    public Node Target;
    //TODO: Can be other than bool operators?
    public Node Operation;
    public Node Value;
}

public class Raise : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Raise
    public Raise(PyObject pyObject)
    {
        Exc = ConvertPyObject(pyObject, "exc");
        Cause = ConvertPyObject(pyObject, "cause");
    }

    public Node Exc;
    public Node Cause;
}

public class Assert : Node
{
}

public class Delete : Node
{
}

public class Pass : Node
{
}

public class TypeAlias : Node
{
}

public class Return : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Return
    public Return(PyObject pyObject)
    {
        Value = ConvertPyObject(pyObject, "value");
    }

    public Node Value;
}