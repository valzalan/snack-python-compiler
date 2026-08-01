using PythonCompiler.Parsing;

namespace PythonCompiler.SemanticAnalysis;

//TODO: This is apparently a scope tree / semantic model object. How do these fit into "SymbolTable"s?
public class Class
{
    public Class(Module module, int id, string definedName, string mangledName, List<Node> body, List<Class> bases, Scope enclosingScope)
    {
        Module = module;
        DefinitionId = id;
        DefinedName = definedName;
        MangledName = mangledName;
        Body = body;
        Bases.AddRange(bases);
        EnclosingScope = enclosingScope;
        
        foreach (var node in Body)
        {
            switch (node)
            {
                case FunctionDef funcDef:
                    BuildFunctionDef(funcDef);
                    break;
                case ClassDef classDef:
                    BuildClassDef(classDef);
                    break;
            }
        }
    }

    public Module Module;
    public int DefinitionId;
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
    
    private void BuildFunctionDef(FunctionDef funcDef)
    {
        var mangledName = $"{MangledName}_{funcDef.Name}";
        MethodNames.Add(funcDef.Name, mangledName);
        
        var method = new Function(Module, funcDef.Id, funcDef.Name, mangledName, funcDef.Body, funcDef.Parameters, EnclosingScope);
        Module.AllFunctionsAndMethods.Add(method);
        Methods.Add(funcDef.Id, method);
        //TODO: Does this cause any problems?
        // EnclosingScope.Functions[funcDef.Id] = method;
    }
    
    private void BuildClassDef(ClassDef classDef)
    {
        // var bases = new List<Class>();
        // foreach (var node in classDef.Bases)
        // {
        //     bases.Add(_definedClasses[node.Id].Last());
        // }

        var mangledName = Module.MangleClassName(classDef.Name);
        var cls = new Class(Module, classDef.Id, classDef.Name, mangledName, classDef.Body, [], EnclosingScope);
        NestedClasses.Add(cls);
        //TODO: Does this cause any problems?
        // EnclosingScope.Classes[classDef.Id] = cls;
    }
}