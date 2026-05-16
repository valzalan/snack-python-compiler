namespace PythonCompiler.Ir;

public class Class
{
    public Class(string name, List<Class> bases, Variable variable)
    {
        Name = name;
        Bases = bases;
        Variable = variable;
    }

    public string Name;
    public List<Class> Bases;
    //TODO: This is a bit weird, if it were to be renamed to NameBinding then maybe not
    public Variable Variable;
    public bool HasInit;
    public string InitFunctionName;
    public Dictionary<string, string> MethodNames = new();
}