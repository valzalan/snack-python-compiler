using PythonCompiler.Ast;

namespace PythonCompiler.Ir;

public class Function
{
    public Function(FunctionDef funcDef, Scope enclosingScope)
    {
        Name = funcDef.Name;
        Scope = new Scope(enclosingScope);
        Body.AddRange(funcDef.Body);

        foreach (var arg in funcDef.Args.Args)
        {
            Arguments.Add(new Arg(arg.Name, PyType.Unknown));
        }
    }

    public string Name;
    public Scope Scope;
    public List<Node> Body = [];
    public List<Arg> Arguments = [];

    //TODO: These might be redundant, Scope should hold these?
    public List<Class> Classes = [];
    public List<Function> NestedFunctions = [];
}

public class Arg
{
    public Arg(string name, PyType type)
    {
        Name = name;
        Type = type;
    }

    public string Name;
    public PyType Type;
}