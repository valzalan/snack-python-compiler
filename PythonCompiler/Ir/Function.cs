using PythonCompiler.Ast;

namespace PythonCompiler.Ir;

public class Function
{
    public Function(string definedName, string mangledName, List<Node> body, List<Ast.Arg> args, Scope enclosingScope)
    {
        DefinedName = definedName;
        MangledName = mangledName;
        Body = body;
        Scope = new Scope(enclosingScope);

        foreach (var arg in args)
        {
            Arguments.Add(new Arg(arg.Name, PyType.Unknown));
        }
    }

    public string DefinedName;
    public string MangledName;
    public Scope Scope;
    public List<Node> Body;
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