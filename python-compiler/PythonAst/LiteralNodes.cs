using Python.Runtime;

namespace python_compiler_dotnet;

public class Constant : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Constant
    public Constant(PyObject pyConstantObject)
    {
        var value = pyConstantObject.GetAttr("value");
        Value = PythonAst.ConvertPyObject(value);
    }

    public Node Value;
}

// NOTE: Not officially defined.
//TODO: Think about integer sizes
public class IntConstant : Node
{
    public IntConstant(PyObject pyObject)
    {
        var pyInt = new PyInt(pyObject);
        IntValue = pyInt.ToInt32();
    }

    public int IntValue;
}

// NOTE: Not officially defined.
public class StringConstant : Node
{
    public StringConstant(PyObject pyObject)
    {
        var pyStr = new PyString(pyObject);
        StringValue = pyStr.ToString();
    }

    public string StringValue;
}

public class FormattedValue : Node
{
}

public class JoinedStr : Node
{
}

public class List : Node
{
}

public class Tuple : Node
{
}

public class Set : Node
{
}

public class Dict : Node
{
}
