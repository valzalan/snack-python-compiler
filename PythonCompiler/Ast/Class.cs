using PythonCompiler.Ir;

namespace PythonCompiler.Ast;

public class Class
{
    public Class(Ir.Module module, int id, string definedName, string mangledName, List<Node> body, List<Class> bases, Scope enclosingScope)
    {
        Module = module;
        DefinitionId = id;
        DefinedName = definedName;
        MangledName = mangledName;
        Body = body;
        Bases.AddRange(bases);
        Scope = new Scope(enclosingScope);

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

    public Ir.Module Module;
    public int DefinitionId;
    public string DefinedName;
    public string MangledName;
    public Scope Scope;

    public List<Node> Body;
    public List<Class> Bases = [];
    
    //TODO:?
    public Dictionary<string, string> MethodNames = new();
    public List<Function> Methods = [];
    public List<Class> Classes = [];
    
    private void BuildFunctionDef(FunctionDef funcDef)
    {
        var mangledName = $"{MangledName}_{funcDef.Name}";
        MethodNames.Add(funcDef.Name, mangledName);
        
        var method = new Function(Module, funcDef.Id, funcDef.Name, mangledName, funcDef.Body, funcDef.Args.Args, Scope);
        Methods.Add(method);
        Module.AllFunctions.Add(method);
    }
    
    private void BuildClassDef(ClassDef classDef)
    {
        // var bases = new List<Class>();
        // foreach (var node in classDef.Bases)
        // {
        //     bases.Add(_definedClasses[node.Id].Last());
        // }

        var mangledName = Module.MangleClassName(classDef.Name);
        var cls = new Class(Module, classDef.Id, classDef.Name, mangledName, classDef.Body, [], Scope);
        Classes.Add(cls);
        Scope.Classes[classDef.Id] = cls;
    }
}