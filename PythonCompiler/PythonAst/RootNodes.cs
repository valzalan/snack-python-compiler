using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class Module : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Module
    public Module(PyObject pyObject)
    {
        Body = ConvertPyObjectList(pyObject, "body");
    }

    public List<Node> Body { get; set; }
}