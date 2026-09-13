namespace PythonCompiler.Parsing;

public class Assign : Node
{
    public Assign(List<Node> targets, Node value)
    {
        Targets = targets;
        Value = value;
    }
    
    public Assign(Node target, Node value) : this([target], value)
    {
    }
    
    public List<Node> Targets;
    public Node Value;
}

public class AugAssign : Node
{
    public AugAssign(Node target, BinaryOperator op, Node value)
    {
        Target = target;
        Operator = op;
        Value = value;
    }

    public Node Target;
    public BinaryOperator Operator;
    public Node Value;
}

public class ClassDef : Node
{
    private static int _idCounter;
    
    public ClassDef(string name, List<Node> bases, List<Node> body)
    {
        Id = _idCounter++;
        Name = name;
        Bases = bases;
        Body = body;
    }
    
    public int Id;
    public string Name;
    public List<Node> Bases;
    public List<Node> Body;
}

public class FunctionDef : Node
{
    private static int _idCounter;
    public FunctionDef(string name, List<Node> body, List<Parameter> parameters)
    {
        Id = _idCounter++;
        Name = name;
        Body = body;
        Parameters = parameters;
        // foreach (var param in parameters)
        // {
        //     Parameters.Add(param);
        //     if (param.Kind == ParameterKind.VarArg) VarArg = param;
        //     if (param.Kind == ParameterKind.KwArg) KwArg = param;
        //     if (param.Kind == ParameterKind.PositionalOnly) PosOnlyCount++;
        // }
    }

    public int Id;
    public string Name;
    public List<Node> Body;
    public List<Parameter> Parameters;
    // public int PosOnlyCount;
    // public Parameter? VarArg;
    // public Parameter? KwArg;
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
    public Parameter(string name, ParameterKind kind = ParameterKind.Normal, Node? defaultValue = null)
    {
        Name = name;
        Kind = kind;
        Default = defaultValue;
    }

    public string Name;
    public ParameterKind Kind;
    public Node? Default;
}

public class If : Node
{
    public If(Node test, List<Node> body, List<Node> elseBody)
    {
        Test = test;
        Body = body;
        ElseBody = elseBody;
    }

    public If(Node test, List<Node> body) : this(test, body, [])
    {
    }

    public Node Test;
    public List<Node> Body;
    public List<Node> ElseBody;
    public bool HasElse => ElseBody?.Count > 0;
}

public class Import : Node
{
    public Import(List<Alias> names)
    {
        Names = names;
    }

    public List<Alias> Names;
}

public class Alias : Node
{
    public Alias(string originalName, string? aliasName = null)
    {
        OriginalName = originalName;
        AliasName = aliasName;
    }

    public string OriginalName;
    public string? AliasName;
    public string GetName() => AliasName ?? OriginalName;
}

public class While : Node
{
    public While(Node test, List<Node> body, List<Node> elseBody)
    {
        Test = test;
        Body = body;
        ElseBody = elseBody;
    }

    public Node Test;
    public List<Node> Body;
    public List<Node> ElseBody;
}

//TODO: Rename to ForLoop?
public class For : Node
{
    public For(Node target, Node iter, List<Node> body, List<Node> elseBody)
    {
        Target = target;
        Iter = iter;
        Body = body;
        ElseBody = elseBody;
    }
    
    public For(Node target, Node iter, List<Node> body) : this(target, iter, body, [])
    {
    }

    // Holds the variable(s) the loop assigns to
    public Node Target;
    // Holds the item to be looped over
    public Node Iter;
    public List<Node> Body;
    // Executed if the loop finishes normally, rather than via a break statement.
    public List<Node> ElseBody;
    public bool HasElse => ElseBody.Count > 0;
}

public class Return : Node
{
    public Return(Node? value)
    {
        Value = value;
    }

    //TODO: Maybe it should never be null but None?
    public Node? Value;
}

public class Pass : Node;
public class Break : Node;
public class Continue : Node;

public class Global : Node
{
    public Global(List<string> names)
    {
        Names = names;
    }

    public List<string> Names;
}

public class Nonlocal : Node
{
    public Nonlocal(List<string> names)
    {
        Names = names;
    }

    public List<string> Names;
}