using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class Assign : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Assign
    public Assign(PyObject pyAssignObject)
    {
        var pyTargets = pyAssignObject.GetAttr("targets");
       
        for (var i = 0; i < pyTargets.Length(); i++)
        {
            var pyNode = pyTargets.GetItem(i);
            var node = ConvertPyObject(pyNode);
            Targets.Add(node);
        }

        var pyValue = pyAssignObject.GetAttr("value");
        Value = ConvertPyObject(pyValue);
    }

    public List<Node> Targets = [];

    public Node Value;
}

public class AnnAssign : Node
{
}

public class AugAssign : Node
{
}

public class Raise : Node
{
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
}