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

public class List : Node
{
    public List(List<Node> elements)
    {
        Elements = elements;
    }

    public List<Node> Elements;
}

public class Set : Node
{
    public Set(List<Node> elements)
    {
        Elements = elements;
    }

    public List<Node> Elements;
}

public class Dict : Node
{
    public Dict(List<Node> keys, List<Node> values)
    {
        Keys = keys;
        Values = values;
    }

    public List<Node> Keys;
    public List<Node> Values;
}

public class Tuple : Node
{
    public Tuple(List<Node> elements)
    {
        Elements = elements;
    }

    public List<Node> Elements;
}