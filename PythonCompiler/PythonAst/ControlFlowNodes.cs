using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class If : Node
{
    // https://docs.python.org/3/library/ast.html#ast.If
    
    // NOTE: elif clauses don’t have a special representation in the AST, but rather appear as extra If nodes within
    // the orelse section of the previous one.
    public If(PyObject pyObject)
    {
        Test = ConvertPyObject(pyObject, "test");
        Body = ConvertPyObjectList(pyObject, "body");
        OrElse = ConvertPyObjectList(pyObject, "orelse");
    }

    public Node Test;
    public List<Node> Body;
    public List<Node> OrElse;
}

public class For : Node
{
    // https://docs.python.org/3/library/ast.html#ast.For
    public For(PyObject pyObject)
    {
        Target = ConvertPyObject(pyObject, "target");
        Iter = ConvertPyObject(pyObject, "iter");
        Body = ConvertPyObjectList(pyObject, "body");
        OrElse = ConvertPyObjectList(pyObject, "orelse");
    }

    // Holds the variable(s) the loop assigns to
    public Node Target;
    // Holds the item to be looped over
    public Node Iter;
    public List<Node> Body;
    // Executed if the loop finishes normally, rather than via a break statement.
    public List<Node> OrElse;

    //TODO:
    public string TypeComment;
}

public class While : Node
{
    // https://docs.python.org/3/library/ast.html#ast.While
    public While(PyObject pyObject)
    {
        Test = ConvertPyObject(pyObject, "test");
        Body = ConvertPyObjectList(pyObject, "body");
        OrElse = ConvertPyObjectList(pyObject, "orelse");
    }
    
    public Node Test;
    public List<Node> Body;
    public List<Node> OrElse;
}

public class Break : Node
{
}

public class Continue : Node
{
}

public class Try : Node
{
}

public class TryStar : Node
{
}

public class ExceptHandler : Node
{
}

public class With : Node
{
}