namespace PythonCompiler.Parsing;

public class Expression : Node;

public class NameExpression : Expression
{
    public NameExpression(string name)
    {
        Name = name;
    }

    public string Name;
}

public class UnaryExpression : Expression
{
    public UnaryExpression(UnaryOperator op, Expression operand)
    {
        Operator = op;
        Operand = operand;
    }

    public UnaryOperator Operator;
    public Expression Operand;
}

public class BinaryExpression : Expression
{
    public BinaryExpression(BinaryOperator op, Expression left, Expression right)
    {
        Operator = op;
        LeftOperand = left;
        RightOperand = right;
    }

    public BinaryOperator Operator;
    public Expression LeftOperand;
    public Expression RightOperand;
}