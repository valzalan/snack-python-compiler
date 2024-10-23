using Python.Runtime;

namespace python_compiler_dotnet;

public class Expr : Node
{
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

//TODO:
public class Assignment : Expr
{
    public Assignment(string name, object value)
    {
        Name = name;
        Value = value;
    }
    
    public string Name;
    public object Value;
}

public class Function
{
    public Function(string name)
    {
        Name = name;
    }
    
    public string Name { get; set; }
    public List<Variable> Arguments { get; set; } = [];
    public List<Variable> ScopedVariables { get; set; } = [];
    public List<Expr> Expressions { get; set; } = [];
}

public class FunctionCall : Expr
{
    public FunctionCall(Function functionNode)
    {
        FunctionNode = functionNode;
    }
    
    public Function FunctionNode { get; set; }
}