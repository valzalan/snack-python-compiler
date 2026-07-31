namespace PythonCompiler.Parsing;

public class Statement : Node;

public class ClassDef : Statement
{
    public ClassDef(string name, List<Expression> bases, List<Statement> body)
    {
        Name = name;
        Bases = bases;
        Body = body;
    }

    public string Name;
    public List<Expression> Bases;
    public List<Statement> Body;
}

public class FunctionDef : Statement
{
    public FunctionDef(string name, List<Parameter> parameters, Parameter? varArg, Parameter? kwArg, List<Statement> body)
    {
        Name = name;
        Parameters = parameters;
        VarArg = varArg;
        KwArg = kwArg;
        Body = body;
    }

    public string Name;
    public List<Parameter> Parameters;
    public Parameter? VarArg;
    public Parameter? KwArg;
    public List<Statement> Body;
}

public enum ParameterKind
{
    // before /
    PositionalOnly,
    // positional-or-keyword
    Normal,
    VarArg,
    // after * or *args
    KeywordOnly,
    KwArg
}

public class Parameter : Node
{
    public Parameter(string name, ParameterKind kind, Expression? defaultValue = null)
    {
        Name = name;
        Kind = kind;
        Default = defaultValue;
    }

    public string Name;
    public ParameterKind Kind;
    public Expression? Default;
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
        ElseBody = elseBody;
    }

    public Expression Test;
    public List<Statement> Body;
    public List<Statement> ElseBody;
}

public class ForStatement : Statement
{
    public ForStatement(Node target, Node iter, List<Statement> body, List<Statement> elseBody)
    {
        Target = target;
        Iter = iter;
        Body = body;
        ElseBody = elseBody;
    }

    // Holds the variable(s) the loop assigns to
    public Node Target;
    // Holds the item to be looped over
    public Node Iter;
    public List<Statement> Body;
    // Executed if the loop finishes normally, rather than via a break statement.
    public List<Statement> ElseBody;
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