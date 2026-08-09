namespace PythonCompiler.Parsing;

public class NoneLiteral : Node;

public class BoolLiteral : Node
{
    public BoolLiteral(bool value)
    {
        Value = value;
    }

    public bool Value;
}

public class StringLiteral : Node
{
    public StringLiteral(string value)
    {
        Value = value;
    }

    public string Value;
}

public class FloatLiteral : Node
{
    public FloatLiteral(double value)
    {
        Value = value;
    }

    public double Value;
}

public class IntLiteral : Node
{
    public IntLiteral(int value)
    {
        Value = value;
    }

    public int Value { get; }
}

public class ListLiteral : Node
{
    public ListLiteral(List<Node> elements)
    {
        Elements = elements;
    }

    public ListLiteral() : this([])
    {
    }

    public List<Node> Elements;
}

public class SetLiteral : Node
{
    public SetLiteral(List<Node> elements)
    {
        Elements = elements;
    }

    public SetLiteral() : this([])
    {
    }

    public List<Node> Elements;
}

public class DictLiteral : Node
{
    public DictLiteral(List<Node> keys, List<Node> values)
    {
        Keys = keys;
        Values = values;
    }

    public DictLiteral() : this([], [])
    {
    }

    public List<Node> Keys;
    public List<Node> Values;
}

public class TupleLiteral : Node
{
    public TupleLiteral(List<Node> elements)
    {
        Elements = elements;
    }

    public List<Node> Elements;
}