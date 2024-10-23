using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class Module : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Module
    public Module(PyObject pyModuleObject)
    {
        var body = pyModuleObject.GetAttr("body");
        Statements = ConvertPyObjectList(body);
    }

    public List<Node> Statements { get; set; }
}