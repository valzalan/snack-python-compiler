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