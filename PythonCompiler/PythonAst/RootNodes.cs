using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class Module : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Module
    public Module(PyObject pyObject)
    {
        Statements = ConvertPyObjectList(pyObject, "body");
    }

    public List<Node> Statements { get; set; }
}