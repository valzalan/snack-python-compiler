namespace PythonCompiler.Parsing;

public class Statement : Node;

public class FunctionDef : Statement
{
    
}

public class IfStatement : Statement
{
    public IfStatement(Expression test, List<Statement> body, List<Statement> elseBody)
    {
        Test = test;
        Body = body;
        Else = elseBody;
    }

    public Expression Test;
    public List<Statement> Body;
    public List<Statement> Else;
}

public class WhileStatement : Statement
{
    public WhileStatement(Expression test, List<Statement> body, List<Statement> elseBody)
    {
        Test = test;
        Body = body;
        Else = elseBody;
    }

    public Expression Test;
    public List<Statement> Body;
    public List<Statement> Else;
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