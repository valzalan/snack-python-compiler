using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class Constant : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Constant
    public Constant(PyObject pyObject)
    {
        Value = pyObject.GetAttr("value").ToNode();
    }

    public Node Value;
}

// NOTE: Not officially defined.
public class IntConstant : Node
{
    public IntConstant(PyObject pyObject)
    {
        var pyInt = new PyInt(pyObject);
        Value = pyInt.ToInt32();
    }

    public IntConstant(int value)
    {
        Value = value;
    }

    public int Value;

    public override string ToString() => Value.ToString();
}

// NOTE: Not officially defined.
public class FloatConstant : Node
{
    public FloatConstant(PyObject pyObject)
    {
        var pyFloat = new PyFloat(pyObject);
        Value = pyFloat.ToDouble();
    }

    public FloatConstant(double value)
    {
        Value = value;
    }

    public double Value;

    public override string ToString() => Value.ToString();
}

// NOTE: Not officially defined.
public class StringConstant : Node
{
    public StringConstant(PyObject pyObject)
    {
        var pyStr = new PyString(pyObject);
        Value = pyStr.ToString();
    }

    public string Value;

    public override string ToString() => Value;
}

// NOTE: Not officially defined.
public class BoolConstant : Node
{
    public BoolConstant(PyObject pyObject)
    {
        Value = pyObject.As<bool>();
    }

    public bool Value;

    public override string ToString() => Value.ToString();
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
        Elements = pyObject.GetAttr("elts").ToNodeList();
    }
    
    public List<Node> Elements;
}

// https://docs.python.org/3/library/ast.html#ast.Tuple
public class Tuple : Node
{
    public Tuple(PyObject pyObject)
    {
        Elements = pyObject.GetAttr("elts").ToNodeList();
    }

    public List<Node> Elements;
}

public class Set : Node
{
    public Set(PyObject pyObject)
    {
        Elements = pyObject.GetAttr("elts").ToNodeList();
    }

    public List<Node> Elements;
}

public class Dict : Node
{
    public Dict(PyObject pyObject)
    {
        Keys = pyObject.GetAttr("keys").ToNodeList();
        Values = pyObject.GetAttr("values").ToNodeList();
    }

    public List<Node> Keys;
    public List<Node> Values;
}
