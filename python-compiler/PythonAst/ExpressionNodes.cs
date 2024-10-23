using Python.Runtime;

namespace python_compiler_dotnet;

public class Expr : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Expr
    public Expr(PyObject pyExprObject)
    {
        var pyValue = pyExprObject.GetAttr("value");
        Value = PythonAst.ConvertPyObject(pyValue);
    }

    public Node Value;
}

public class UnaryOp : Node
{
}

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

public class BinOp : Node
{
}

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

public class BoolOp : Node
{
}

public class And : Node
{
}

public class Or : Node
{
}

public class Compare : Node
{
}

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

public class Call : Node
{
    // https://docs.python.org/3/library/ast.html#ast.Call
    public Call(PyObject pyCallObject)
    {
        var pyFunc = pyCallObject.GetAttr("func");
        Func = PythonAst.ConvertPyObject(pyFunc);
        
        var pyArgs = pyCallObject.GetAttr("args");
        for (var i = 0; i < pyArgs.Length(); i++)
        {
            var item = pyArgs.GetItem(i);
            var argNode = PythonAst.ConvertPyObject(item);
            Args.Add(argNode);
        }
        
        var pyKeywords = pyCallObject.GetAttr("keywords");
        for (var i = 0; i < pyKeywords.Length(); i++)
        {
            var item = pyKeywords.GetItem(i);
            var keywordNode = PythonAst.ConvertPyObject(item);
            Keywords.Add(keywordNode);
        }
    }

    //TODO: FunctionDef type instead?
    // NOTE: 'Name' or 'Attribute'
    public Node Func;
    public List<Node> Args = [];
    public List<Node> Keywords = [];
}

public class IfExp : Node
{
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