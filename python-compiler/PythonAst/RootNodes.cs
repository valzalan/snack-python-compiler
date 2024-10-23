using Python.Runtime;

namespace python_compiler_dotnet;

public class Module : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Module
    public Module(PyObject pyModuleObject)
    {
        var body = pyModuleObject.GetAttr("body");

        for (var i = 0; i < body.Length(); i++)
        {
            var pyNodeObject = body.GetItem(i);
            var node = PythonAst.ConvertPyObject(pyNodeObject);
            Statements.Add(node);
        }
    }

    public List<Node> Statements { get; set; } = [];
}