using Python.Runtime;

namespace python_compiler_dotnet;

public abstract class Expression : Node
{
    public static Expression Convert(PyObject pyObject)
    {
        var expressionValue = pyObject.GetAttr("value");
        return PythonAst.ConvertPyObject(expressionValue) as Expression;
    }
}

public class Assignment : Expression
{
    public Assignment(string name, Constant value)
    {
        Name = name;
        Value = value;
    }
    
    public string Name;
    public Constant Value;

    public static Assignment Convert(PyObject pyObject)
    {
        var pyTargets = pyObject.GetAttr("targets");
        //TODO: Multiple targets possible?
        var pyTargetItem = pyTargets.GetItem(0);
        var name = pyTargetItem.GetAttr("id").ToString();
        var pyConstant = pyObject.GetAttr("value");
        var constant = Constant.Convert(pyConstant);
        return new Assignment(name, constant);
    }
}

public class Function : Node
{
    public Function(string name)
    {
        Name = name;
    }
    
    public string Name { get; set; }
    public List<Variable> Arguments { get; set; } = [];
    
    public static Function Convert(PyObject pyObject)
    {
        var name = pyObject.GetAttr("id");
        var result = new Function(name.ToString());
        return result;
    }
}

public class FunctionCall : Expression
{
    public FunctionCall(Function functionNode)
    {
        FunctionNode = functionNode;
    }
    
    public Function FunctionNode { get; set; }
    
    public new static FunctionCall Convert(PyObject pyObject)
    {
        var pyFuncObject = pyObject.GetAttr("func");
        var func = Function.Convert(pyFuncObject);
        var pyArgs = pyObject.GetAttr("args");
        for (var i = 0; i < pyArgs.Length(); i++)
        {
            var item = pyArgs.GetItem(i);
            func.Arguments.Add(Variable.Convert(item));
        }
        return new FunctionCall(func);
    }
}