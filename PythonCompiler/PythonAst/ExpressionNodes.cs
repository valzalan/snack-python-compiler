using Python.Runtime;

namespace PythonCompiler.PythonAst;

//TODO: Mark expression nodes with IExpr intf?

public class Expr : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Expr
    public Expr(PyObject pyObject)
    {
        Value = ConvertPyObject(pyObject, "value");
    }

    public Node Value;
}

public class UnaryOp : Node
{
    // https://docs.python.org/3/library/ast.html#ast.UnaryOp
    public UnaryOp(PyObject pyObject)
    {
        Operator = ConvertPyObject<UnaryOperator>(pyObject, "op");
        Operand = ConvertPyObject(pyObject, "operand");
    }

    public UnaryOperator Operator;
    public Node Operand;
}

#region UnaryOperators

public class UnaryOperator : Node { }

public static class UnaryOperators
{
    public class UAdd : UnaryOperator
    {
    }

    public class USub : UnaryOperator
    {
    }

    public class Not : UnaryOperator
    {
    }

    public class Invert : UnaryOperator
    {
    }
}

#endregion

public class BinOp : Node
{
    // https://docs.python.org/3/library/ast.html#ast.BinOp
    public BinOp(PyObject pyObject)
    {
        Operator = ConvertPyObject<BinaryOperator>(pyObject, "op");
        Left = ConvertPyObject(pyObject, "left");
        Right = ConvertPyObject(pyObject, "right");
    }

    public BinaryOperator Operator;
    public Node Left;
    public Node Right;
}

#region BinaryOperators

public class BinaryOperator : Node { }

public static class BinaryOperators
{
    public class Add : BinaryOperator
    {
    }

    public class Sub : BinaryOperator
    {
    }

    public class Mult : BinaryOperator
    {
    }

    public class Div : BinaryOperator
    {
    }

    public class FloorDiv : BinaryOperator
    {
    }

    public class Mod : BinaryOperator
    {
    }

    public class Pow : BinaryOperator
    {
    }

    public class LShift : BinaryOperator
    {
    }

    public class RShift : BinaryOperator
    {
    }

    public class BitOr : BinaryOperator
    {
    }

    public class BitXor : BinaryOperator
    {
    }

    public class BitAnd : BinaryOperator
    {
    }

    public class MatMult : BinaryOperator
    {
    }
}

#endregion

public class BoolOp : Node
{
    // https://docs.python.org/3/library/ast.html#ast.BoolOp
    public BoolOp(PyObject pyObject)
    {
        Operator = ConvertPyObject<BooleanOperator>(pyObject, "op");
        Values = ConvertPyObjectList(pyObject, "values");
    }

    public BooleanOperator Operator;
    public List<Node> Values;
}

#region BooleanOperators

public class BooleanOperator : Node { }

public static class BooleanOperators
{
    public class And : BooleanOperator
    {
    }

    public class Or : BooleanOperator
    {
    }
}

#endregion

public class Compare : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Compare
    public Compare(PyObject pyObject)
    {
        Left = ConvertPyObject(pyObject, "left");
        Operators = ConvertPyObjectList<ComparisonOperator>(pyObject, "ops");
        Comparators = ConvertPyObjectList(pyObject, "comparators");
    }

    // NOTE: First value in the comparison
    public Node Left;

    public List<ComparisonOperator> Operators;
    
    // NOTE: list of values after the first element in the comparison.
    public List<Node> Comparators;
}

#region ComparisonOperators

public class ComparisonOperator : Node { }

public static class ComparisonOperators
{
    public class Eq : ComparisonOperator
    {
    }

    public class NotEq : ComparisonOperator
    {
    }

    public class Lt : ComparisonOperator
    {
    }

    public class LtE : ComparisonOperator
    {
    }

    public class Gt : ComparisonOperator
    {
    }

    public class GtE : ComparisonOperator
    {
    }

    public class Is : ComparisonOperator
    {
    }

    public class IsNot : ComparisonOperator
    {
    }

    public class In : ComparisonOperator
    {
    }

    public class NotIn : ComparisonOperator
    {
    }
}

#endregion

public class Call : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Call
    public Call(PyObject pyObject)
    {
        Func = ConvertPyObject(pyObject, "func");
        Args = ConvertPyObjectList(pyObject, "args");
        Keywords = ConvertPyObjectList(pyObject, "keywords");
    }
    
    // NOTE: 'Name' or 'Attribute'
    public Node Func;
    public List<Node> Args;
    public List<Node> Keywords;
}

public class IfExp : Node
{
    // https://docs.python.org/3/library/ast.html#ast.IfExp
    public IfExp(PyObject pyObject)
    {
        Test = ConvertPyObject(pyObject, "test");
        Body = ConvertPyObject(pyObject, "body");
        OrElse = ConvertPyObject(pyObject, "orelse");
    }

    public Node Test;
    public Node Body;
    public Node OrElse;
}

public class Attribute : Node
{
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