namespace PythonCompiler.Parsing;

public class NoneLiteral : Expression;

public class BoolLiteral : Expression
{
    public BoolLiteral(bool value)
    {
        Value = value;
    }

    public bool Value;
}

public class StringLiteral : Expression
{
    public StringLiteral(string value)
    {
        Value = value;
    }

    public string Value;
}

public class FloatLiteral : Expression
{
    public FloatLiteral(double value)
    {
        Value = value;
    }

    public double Value;
}

public class IntLiteral : Expression
{
    public IntLiteral(int value)
    {
        Value = value;
    }

    public int Value { get; }
}

public class ListLiteral : Expression
{
    public ListLiteral(List<Expression> elements)
    {
        Elements = elements;
    }

    public List<Expression> Elements;
}

public class SetLiteral : Expression
{
    public SetLiteral(List<Expression> elements)
    {
        Elements = elements;
    }

    public List<Expression> Elements;
}

public class DictLiteral : Expression
{
    public DictLiteral(List<Expression> keys, List<Expression> values)
    {
        Keys = keys;
        Values = values;
    }

    public List<Expression> Keys;
    public List<Expression> Values;
}

public class TupleLiteral : Expression
{
    public TupleLiteral(List<Expression> elements)
    {
        Elements = elements;
    }

    public List<Expression> Elements;
}