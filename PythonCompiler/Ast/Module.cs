using Python.Runtime;

namespace PythonCompiler.Ast;

public class Module : Node
{
    public Module(PyObject pyObject)
    {
        Body = pyObject.GetAttr("body").ToNodeList();
    }

    public List<Node> Body { get; set; }
}