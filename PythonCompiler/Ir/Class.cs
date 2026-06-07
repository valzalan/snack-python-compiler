using PythonCompiler.Ast;

namespace PythonCompiler.Ir;

public class Class
{
    public Class(ClassDef classDef, Scope scope)
    {
        Name = classDef.Name;
        foreach (var node in classDef.Bases)
        {
            // Bases.Add(scope.DefinedClasses[node.Id].Last());
        }
        Symbol = scope.GetOrCreate(classDef.Name, PyType.Class);
    }

    public Class(string name, List<Class> bases, Symbol symbol)
    {
        Name = name;
        Bases = bases;
        Symbol = symbol;
    }

    public string Name;

    // public Scope Scope;
    // public List<Node> Body;

    public List<Class> Bases = [];

    //TODO: Maybe remove, store somewhere else?
    public Symbol Symbol;
    public bool HasInit;
    public string InitFunctionName;
    public Dictionary<string, string> MethodNames = new();

    //TODO?
    public List<Function> Methods = [];
}