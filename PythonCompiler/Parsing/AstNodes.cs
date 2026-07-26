namespace PythonCompiler.Parsing;

public class Node
{
    
}

public class Statement : Node
{
    
}

public class Expression : Node
{
    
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

public enum UnaryOperator
{
    Add,
    Sub,
    Not,
    Invert
}

public class IntLiteral : Expression
{
    public IntLiteral(int value)
    {
        Value = value;
    }

    public int Value { get; }
}

public class Literal<T> : Expression
{
    public T Value { get; }
}

public class Module
{
    public Module(string name, List<Statement> body)
    {
        Name = name;
        Body = body;
    }

    public string Name;
    public List<Statement> Body;
}

public class FunctionDef : Statement
{
    
}

public class IfStatement : Statement
{
    
}

public class ReturnStatement : Statement
{
    
}

public class AssignStatement : Statement
{
    public AssignStatement(string target, Expression value)
    {
        Target = target;
        Value = value;
    }

    public string Target;
    public Expression Value;
}