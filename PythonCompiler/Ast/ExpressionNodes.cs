using Python.Runtime;

namespace PythonCompiler.Ast;

//TODO: Mark expression nodes with IExpr intf?

public class Expr : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Expr
    public Expr(PyObject pyObject)
    {
        Value = pyObject.GetAttr("value").ToNode();
    }

    public Node Value;
}

public class UnaryOp : Node
{
    // https://docs.python.org/3/library/ast.html#ast.UnaryOp
    public UnaryOp(PyObject pyObject)
    {
        Operator = pyObject.GetAttr("op").ToNode<UnaryOperator>();
        Operand = pyObject.GetAttr("operand").ToNode();
    }

    public UnaryOperator Operator;
    public Node Operand;
}

#region UnaryOperators

public class UnaryOperator : Node;

public static class UnaryOperators
{
    public class UAdd : UnaryOperator;
    public class USub : UnaryOperator;
    public class Not : UnaryOperator;
    public class Invert : UnaryOperator;
}

#endregion

public class BinOp : Node
{
    // https://docs.python.org/3/library/ast.html#ast.BinOp
    public BinOp(PyObject pyObject)
    {
        Operator = pyObject.GetAttr("op").ToNode<BinaryOperator>();
        Left = pyObject.GetAttr("left").ToNode();
        Right = pyObject.GetAttr("right").ToNode();
    }

    public BinaryOperator Operator;
    public Node Left;
    public Node Right;
}

#region BinaryOperators

// https://docs.python.org/3/library/ast.html#ast.BinOp

public class BinaryOperator : Node;

public static class BinaryOperators
{
    public class Add : BinaryOperator;
    public class Sub : BinaryOperator;
    public class Mult : BinaryOperator;
    public class Div : BinaryOperator;
    public class FloorDiv : BinaryOperator;
    public class Mod : BinaryOperator;
    public class Pow : BinaryOperator;
    public class LShift : BinaryOperator;
    public class RShift : BinaryOperator;
    public class BitOr : BinaryOperator;
    public class BitXor : BinaryOperator;
    public class BitAnd : BinaryOperator;
    public class MatMult : BinaryOperator;
}

#endregion

public class BoolOp : Node
{
    // https://docs.python.org/3/library/ast.html#ast.BoolOp
    public BoolOp(PyObject pyObject)
    {
        Operator = pyObject.GetAttr("op").ToNode<BooleanOperator>();
        Values = pyObject.GetAttr("values").ToNodeList();
    }

    public BooleanOperator Operator;
    public List<Node> Values;
}

#region BooleanOperators

public class BooleanOperator : Node;

public static class BooleanOperators
{
    public class And : BooleanOperator;
    public class Or : BooleanOperator;
}

#endregion

public class Compare : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Compare
    public Compare(PyObject pyObject)
    {
        Left = pyObject.GetAttr("left").ToNode();
        Operators = pyObject.GetAttr("ops").ToNodeList<ComparisonOperator>();
        Comparators = pyObject.GetAttr("comparators").ToNodeList();
    }

    // NOTE: First value in the comparison
    public Node Left;

    public List<ComparisonOperator> Operators;
    
    // NOTE: list of values after the first element in the comparison.
    public List<Node> Comparators;
}

#region ComparisonOperators

public class ComparisonOperator : Node;

public static class ComparisonOperators
{
    public class Eq : ComparisonOperator;
    public class NotEq : ComparisonOperator;
    public class Lt : ComparisonOperator;
    public class LtE : ComparisonOperator;
    public class Gt : ComparisonOperator;
    public class GtE : ComparisonOperator;
    public class Is : ComparisonOperator;
    public class IsNot : ComparisonOperator;
    public class In : ComparisonOperator;
    public class NotIn : ComparisonOperator;
}

#endregion

public class Call : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Call
    public Call(PyObject pyObject)
    {
        Func = pyObject.GetAttr("func").ToNode();
        Args = pyObject.GetAttr("args").ToNodeList();
        Keywords = pyObject.GetAttr("keywords").ToNodeList<Keyword>();
    }
    
    // NOTE: 'Name' or 'Attribute'
    public Node Func;
    public List<Node> Args;
    public List<Keyword> Keywords;
}

public class Keyword : Node
{
    public Keyword(PyObject pyObject)
    {
        Name = pyObject.GetAttr("arg").ToNode().ToString();
        Value = pyObject.GetAttr("value").ToNode();
    }
    
    public string Name;
    public Node Value;
}

public class IfExp : Node
{
    // https://docs.python.org/3/library/ast.html#ast.IfExp
    public IfExp(PyObject pyObject)
    {
        Test = pyObject.GetAttr("test").ToNode();
        Body = pyObject.GetAttr("body").ToNode();
        OrElse = pyObject.GetAttr("orelse").ToNode();
    }

    public Node Test;
    public Node Body;
    public Node OrElse;
}

public class Attribute : Node
{
    public Attribute(PyObject pyObject)
    {
        Value = pyObject.GetAttr("value").ToNode();
        Attr = pyObject.GetAttr("attr").ToNode<StringConstant>();
        Ctx = pyObject.GetAttr("ctx").ToNode();
    }

    public Node Value;
    public StringConstant Attr;
    public Node Ctx;
}

public class NamedExpr : Node
{
}

public class Yield : Node
{
}

public class YieldFrom : Node
{
}

public class Await : Node
{
}