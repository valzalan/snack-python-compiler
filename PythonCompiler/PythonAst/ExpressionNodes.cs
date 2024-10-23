using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class Expr : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Expr
    public Expr(PyObject pyExprObject)
    {
        Value = ConvertPyObject(pyExprObject, "value");
    }

    public Node Value;
}

public class UnaryOp : Node
{
    // https://docs.python.org/3/library/ast.html#ast.UnaryOp
    public UnaryOp(PyObject pyObject)
    {
        Operator = ConvertPyObject(pyObject, "op");
        Operand = ConvertPyObject(pyObject, "operand");
    }

    // NOTE: UnaryOperatorToken
    public Node Operator;

    // NOTE: Expression node
    public Node Operand;
}

#region UnaryOperatorTokens

public class UAdd : Node
{
}

public class USub : Node
{
}

public class Not : Node
{
}

public class Invert : Node
{
}

#endregion

public class BinOp : Node
{
    // https://docs.python.org/3/library/ast.html#ast.BinOp
    public BinOp(PyObject pyObject)
    {
        Operator = ConvertPyObject(pyObject, "op");
        Left = ConvertPyObject(pyObject, "left");
        Right = ConvertPyObject(pyObject, "right");
    }

    // NOTE: BinaryOperatorToken
    public Node Operator;
    public Node Left;
    public Node Right;
}

#region BinaryOperatorTokens

public class Add : Node
{
}

public class Sub : Node
{
}

public class Mult : Node
{
}

public class Div : Node
{
}

public class FloorDiv : Node
{
}

public class Mod : Node
{
}

public class Pow : Node
{
}

public class LShift : Node
{
}

public class RShift : Node
{
}

public class BitOr : Node
{
}

public class BitXor : Node
{
}

public class BitAnd : Node
{
}

public class MatMult : Node
{
}

#endregion

public class BoolOp : Node
{
    // https://docs.python.org/3/library/ast.html#ast.BoolOp
    public BoolOp(PyObject pyObject)
    {
        Operator = ConvertPyObject(pyObject, "op");
        Values = ConvertPyObjectList(pyObject, "values");
    }

    // NOTE: BooleanOperatorToken
    public Node Operator;
    public List<Node> Values;
}

#region BooleanOperatorTokens

public class And : Node
{
}

public class Or : Node
{
}

#endregion

public class Compare : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Compare
    public Compare(PyObject pyObject)
    {
        Left = ConvertPyObject(pyObject, "left");
        Operators = ConvertPyObjectList(pyObject, "ops");
        Comparators = ConvertPyObjectList(pyObject, "comparators");
    }

    // NOTE: First value in the comparison
    public Node Left;

    // NOTE: ComparisonOperatorTokens
    public List<Node> Operators;
    
    // NOTE: list of values after the first element in the comparison.
    public List<Node> Comparators;
}

#region ComparisonOperatorTokens

public class Eq : Node
{
}

public class NotEq : Node
{
}

public class Lt : Node
{
}

public class LtE : Node
{
}

public class Gt : Node
{
}

public class GtE : Node
{
}

public class Is : Node
{
}

public class IsNot : Node
{
}

public class In : Node
{
}

public class NotIn : Node
{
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

    //TODO: FunctionDef type instead?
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