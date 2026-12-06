namespace PythonCompiler.Parsing;

//TODO: Rename maybe?
public class Name : Node
{
    public Name(string id)
    {
        Id = id;
    }
    
    public string Id;
}

//TODO: Rename to AttrExpr? or AttributeExpr?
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
    public Subscript(Node value, Node slice)
    {
        Value = value;
        Slice = slice;
    }

    public Node Value;
    public Node Slice;
}

public class Slice : Node
{
    public Slice(Node start, Node stop, Node step)
    {
        Start = start;
        Stop = stop;
        Step = step;
    }

    public Node Start;
    public Node Stop;
    public Node Step;
}

//TODO: Rename to CallExpr?
public class Call : Node
{
    public Call(Node func, List<Node> args, List<Keyword> keywords)
    {
        Func = func;
        Args = args;
        Keywords = keywords;
    }
    
    public Call(Node func, List<Node> args) : this(func, args, [])
    {
    }
    
    public Node Func;
    public List<Node> Args;
    public List<Keyword> Keywords;
}

public class Keyword : Node
{
    public Keyword(string? name, Node value)
    {
        Name = name;
        Value = value;
    }

    public string? Name;
    public Node Value;
}

public class Starred : Node
{
    public Starred(Node value)
    {
        Value = value;
    }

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
        Left = left;
        Right = right;
    }

    public BinaryOperator Operator;
    public Node Left;
    public Node Right;
}

//TODO: Codegen might actually produce better code with a list of values instead of left and right. Idk, it's simpler this way?
public class BooleanExpr : Node
{
    public BooleanExpr(BooleanOperator op, Node left, Node right)
    {
        Operator = op;
        Left = left;
        Right = right;
    }

    public BooleanOperator Operator;
    public Node Left;
    public Node Right;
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

public class IfExpression : Node
{
    public IfExpression(Node test, Node body, Node orElse)
    {
        Test = test;
        Body = body;
        OrElse = orElse;
    }
    
    public Node Test;
    public Node Body;
    public Node OrElse;
}

public class Comprehension : Node
{
    public Comprehension(Node target, Node iterable, List<Node> ifs)
    {
        Target = target;
        Iterable = iterable;
        Ifs = ifs;
    }

    //NOTE: Typically Name or Tuple
    public Node Target;
    public Node Iterable;
    public List<Node> Ifs;
}

public class ListComprehension : Node
{
    public ListComprehension(Node element, List<Comprehension> generators)
    {
        Element = element;
        Generators = generators;
    }

    //TODO: Rename to Expression maybe? It's definitely not an "element"
    public Node Element;
    public List<Comprehension> Generators;
}

public class SetComprehension : Node
{
    public SetComprehension(Node element, List<Comprehension> generators)
    {
        Element = element;
        Generators = generators;
    }

    //TODO: Rename to Expression maybe? It's definitely not an "element"
    public Node Element;
    public List<Comprehension> Generators;
}

public class DictComprehension : Node
{
    public DictComprehension(Node keyExpr, Node valueExpr, List<Comprehension> generators)
    {
        KeyExpr = keyExpr;
        ValueExpr = valueExpr;
        Generators = generators;
    }

    public Node KeyExpr;
    public Node ValueExpr;
    public List<Comprehension> Generators;
}