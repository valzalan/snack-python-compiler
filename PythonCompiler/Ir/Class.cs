namespace PythonCompiler.Ir;

public class Class
{
    public Class(string name, List<Class> bases, NameBinding nameBinding)
    {
        Name = name;
        Bases = bases;
        NameBinding = nameBinding;
    }

    public string Name;
    public List<Class> Bases;
    //TODO: This is a bit weird, if it were to be renamed to NameBinding then maybe not
    public NameBinding NameBinding;
    public bool HasInit;
    public string InitFunctionName;
    public Dictionary<string, string> MethodNames = new();
}