namespace PythonCompiler.Ir;

public class Class
{
    public Class(string name, Variable variable, bool hasInit)
    {
        Name = name;
        Variable = variable;
        HasInit = hasInit;
    }

    public string Name;
    public Variable Variable;
    public bool HasInit;
    public string InitFunctionName;
    public Dictionary<string, string> MethodNames = new();
}