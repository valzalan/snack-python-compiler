using Python.Runtime;

namespace PythonCompiler.Ast;

public class Assign : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Assign
    public Assign(PyObject pyObject)
    {
        Targets = pyObject.GetAttr("targets").ToNodeList();
        Value = pyObject.GetAttr("value").ToNode();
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
        Target = pyObject.GetAttr("target").ToNode();
        Annotation = pyObject.GetAttr("annotation").ToNode();
        Value = pyObject.GetAttr("value").ToNode();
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
        Target = pyObject.GetAttr("target").ToNode();
        Operation = pyObject.GetAttr("op").ToNode<BinaryOperator>();
        Value = pyObject.GetAttr("value").ToNode();
    }
    
    // NOTE: The target attribute cannot be of class Tuple or List, unlike the targets of Assign.
    public Node Target;
    public BinaryOperator Operation;
    public Node Value;
}

public class Raise : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Raise
    public Raise(PyObject pyObject)
    {
        Exc = pyObject.GetAttr("exc").ToNode();
        Cause = pyObject.GetAttr("cause").ToNode();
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
        Value = pyObject.GetAttr("value").ToNode();
    }

    public Node Value;
}

public class Global : Node
{
    public Global(PyObject pyObject)
    {
        Names = pyObject.GetAttr("names").ToNodeList<StringConstant>()
            .Select(node => node.Value)
            .ToList();
    }

    public List<string> Names;
}

public class Nonlocal : Node
{
    public Nonlocal(PyObject pyObject)
    {
        Names = pyObject.GetAttr("names").ToNodeList<StringConstant>()
            .Select(node => node.Value)
            .ToList();
    }

    public List<string> Names;
}