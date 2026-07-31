namespace PythonCompiler.Parsing;

public class Expression : Node;

public class NameExpression : Expression
{
    public NameExpression(string name)
    {
        Name = name;
    }

    //TODO: Rename to Id for now
    public string Name;
}

public class AttributeExpression : Expression
{
    public AttributeExpression(Expression target, string attribute)
    {
        Target = target;
        Attribute = attribute;
    }

    public Expression Target;
    public string Attribute;
}

public class SubscriptExpression : Expression
{
    public SubscriptExpression(Expression target, Expression index)
    {
        Target = target;
        Index = index;
    }

    public Expression Target;
    public Expression Index;
}

public class CallExpression : Expression
{
    public CallExpression(Expression target, List<Expression> arguments)
    {
        Target = target;
        Arguments = arguments;
    }

    public Expression Target;
    public List<Expression> Arguments;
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

public class BooleanExpression : Expression
{
    public BooleanExpression(BooleanOperator op, List<Expression> values)
    {
        Operator = op;
        Values = values;
    }

    public BooleanOperator Operator;
    public List<Expression> Values;
}

public class CompareExpression : Expression
{
    public CompareExpression(Node left, List<ComparisonOperator> operators, List<Node> comparators)
    {
        Left = left;
        Operators = operators;
        Comparators = comparators;
    }

    // NOTE: First value in the comparison
    public Node Left;
    public List<ComparisonOperator> Operators;
    // NOTE: list of values after the first element in the comparison.
    public List<Node> Comparators;
}