namespace PythonCompiler.Parsing;

public class Name : Node
{
    public Name(string id)
    {
        Id = id;
    }
    
    public string Id;
}

public class Attribute : Node
{
    public Attribute(Node value, string attr)
    {
        Value = value;
        Attr = attr;
    }

    public Node Value;
    public string Attr;
}

public class Subscript : Node
{
    public Subscript(Node value, Node index)
    {
        Value = value;
        Index = index;
    }

    public Node Value;
    //TODO: Slice?
    public Node Index;
}

public class Call : Node
{
    public Call(Node func, List<Node> args, List<Keyword> keywords)
    {
        Func = func;
        Args = args;
        Keywords = keywords;
    }
    
    public Node Func;
    public List<Node> Args;
    //TODO: Implement in parsing!
    public List<Keyword> Keywords;
}

public class Keyword : Node
{
    public Keyword(string name, Node value)
    {
        Name = name;
        Value = value;
    }

    public string Name;
    public Node Value;
}


public class UnaryExpr : Node
{
    public UnaryExpr(UnaryOperator op, Node operand)
    {
        Operator = op;
        Operand = operand;
    }

    public UnaryOperator Operator;
    public Node Operand;
}

public class BinaryExpr : Node
{
    public BinaryExpr(BinaryOperator op, Node left, Node right)
    {
        Operator = op;
        LeftOperand = left;
        RightOperand = right;
    }

    public BinaryOperator Operator;
    public Node LeftOperand;
    public Node RightOperand;
}

public class BooleanExpr : Node
{
    public BooleanExpr(BooleanOperator op, List<Node> values)
    {
        Operator = op;
        Values = values;
    }

    public BooleanOperator Operator;
    public List<Node> Values;
}

public class Compare : Node
{
    public Compare(Node left, List<ComparisonOperator> operators, List<Node> comparators)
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