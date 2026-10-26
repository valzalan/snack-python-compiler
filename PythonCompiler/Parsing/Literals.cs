namespace PythonCompiler.Parsing;

public abstract class Literal : Node
{
    public override string ToString() => "literal";
}

public class NoneLiteral : Literal
{
    public override string ToString() => "None";
}

public class BoolLiteral : Literal
{
    public BoolLiteral(bool value)
    {
        Value = value;
    }

    public bool Value;

    public override string ToString() => Value ? "True" : "False";
}

public class StringLiteral : Literal
{
    public StringLiteral(string value)
    {
        Value = value;
    }

    public string Value;
}

public class FloatLiteral : Literal
{
    public FloatLiteral(double value)
    {
        Value = value;
    }

    public double Value;
}

public class IntLiteral : Literal
{
    public IntLiteral(long value)
    {
        Value = value;
    }

    public long Value { get; }
}

public class ListLiteral : Literal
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

public class SetLiteral : Literal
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

public class DictLiteral : Literal
{
    public DictLiteral(List<Node?> keys, List<Node> values)
    {
        Keys = keys;
        Values = values;
    }

    public DictLiteral() : this([], [])
    {
    }

    public List<Node?> Keys;
    public List<Node> Values;
}

public class TupleLiteral : Literal
{
    public TupleLiteral(List<Node> elements)
    {
        Elements = elements;
    }

    public List<Node> Elements;
}