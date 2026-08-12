using PythonCompiler.Parsing;

namespace PythonCompiler.SemanticAnalysis;

//TODO: This is apparently a scope tree / semantic model object. How do these fit into "SymbolTable"s?
public class Class
{
    public Class(int id, string definedName, string mangledName, List<Node> body, List<Class> bases, Scope enclosingScope)
    {
        Id = id;
        DefinedName = definedName;
        MangledName = mangledName;
        Body = body;
        Bases.AddRange(bases);
        EnclosingScope = enclosingScope;
    }
    
    public int Id;
    public string DefinedName;
    public string MangledName;
    public Scope EnclosingScope;
    
    public List<Node> Body;
    //TODO: This is unused currently?
    // Also we can't really know 100% statically, because expressions can appear eg.: MyClass(somExpr.Property)
    public List<Class> Bases = [];
    
    //TODO:?
    public Dictionary<string, string> MethodNames = new();
    
    public Dictionary<int, Function> Methods = [];
    public List<Class> NestedClasses = [];
}