namespace PythonCompiler.Parsing;

public class Statement : Node;

public class FunctionDef : Statement
{
    
}

public class IfStatement : Statement
{
    
}

public class ReturnStatement : Statement
{
    public ReturnStatement(Expression? value)
    {
        Value = value;
    }

    public Expression? Value { get; }
}

public class PassStatement : Statement;
public class BreakStatement : Statement;
public class ContinueStatement : Statement;

public class GlobalStatement : Statement
{
    public GlobalStatement(List<string> names)
    {
        Names = names;
    }

    public List<string> Names;
}

public class NonlocalStatement : Statement
{
    public NonlocalStatement(List<string> names)
    {
        Names = names;
    }

    public List<string> Names;
}

public class AssignStatement : Statement
{
    public AssignStatement(List<Expression> targets, Expression value)
    {
        Targets = targets;
        Value = value;
    }
    
    public List<Expression> Targets;
    public Expression Value;
}

public class AugAssignStatement : Statement
{
    public AugAssignStatement(Expression target, BinaryOperator op, Expression value)
    {
        Target = target;
        Operator = op;
        Value = value;
    }

    public Expression Target;
    public BinaryOperator Operator;
    public Expression Value;
}

public class ExpressionStatement : Statement
{
    public ExpressionStatement(Expression expression)
    {
        Expression = expression;
    }

    public Expression Expression;
}