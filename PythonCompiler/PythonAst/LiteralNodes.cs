using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class Constant : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Constant
    public Constant(PyObject pyObject)
    {
        Value = ConvertPyObject(pyObject, "value");
    }

    public Constant(int value)
    {
        Value = new IntConstant(value);
    }

    public Node Value;
}

// NOTE: Not officially defined.
public class IntConstant : Node
{
    public IntConstant(PyObject pyObject)
    {
        var pyInt = new PyInt(pyObject);
        IntValue = pyInt.ToInt32();
    }

    public IntConstant(int value)
    {
        IntValue = value;
    }

    public int IntValue;

    public override string ToString() => IntValue.ToString();
}

// NOTE: Not officially defined.
public class FloatConstant : Node
{
    public FloatConstant(PyObject pyObject)
    {
        var pyFloat = new PyFloat(pyObject);
        FloatValue = (float) pyFloat.ToDouble();
    }

    public FloatConstant(int value)
    {
        FloatValue = value;
    }

    public float FloatValue;

    public override string ToString() => FloatValue.ToString();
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

    public override string ToString() => StringValue;
}

// NOTE: Not officially defined.
public class BoolConstant : Node
{
    public BoolConstant(PyObject pyObject)
    {
        BoolValue = pyObject.As<bool>();
    }

    public bool BoolValue;

    public override string ToString() => BoolValue.ToString();
}

// NOTE: Not officially defined.
public class NoneConstant : Node
{
}

public class FormattedValue : Node
{
}

public class JoinedStr : Node
{
}

public class List : Node
{
    public List(PyObject pyObject)
    {
        Elements = ConvertPyObjectList<Node>(pyObject, "elts");
    }
    
    public List<Node> Elements;
}

// https://docs.python.org/3/library/ast.html#ast.Tuple
public class Tuple : Node
{
    public Tuple(PyObject pyObject)
    {
        Elements = ConvertPyObjectList(pyObject, "elts");
    }

    public List<Node> Elements;
}

public class Set : Node
{
}

public class Dict : Node
{
}
