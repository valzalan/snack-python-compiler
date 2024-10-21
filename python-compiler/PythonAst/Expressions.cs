using Python.Runtime;

namespace python_compiler_dotnet;

public interface IExpression
{
}

public class Assignment : IExpression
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
    public List<IExpression> Expressions { get; set; } = [];
}

public class FunctionCall : IExpression
{
    public FunctionCall(Function functionNode)
    {
        FunctionNode = functionNode;
    }
    
    public Function FunctionNode { get; set; }
}