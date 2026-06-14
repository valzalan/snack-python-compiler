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
                    BuildClassFunction(funcDef);
                    break;
                case ClassDef classDef:
                    // BuildClassDef(classDef);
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

    public bool HasInit;
    public string InitFunctionName;
    //TODO:?
    public Dictionary<string, string> MethodNames = new();

    public List<Function> Methods = [];

    private void BuildClassFunction(FunctionDef funcDef)
    {
        var mangledName = $"{MangledName}_{funcDef.Name}";
        MethodNames.Add(funcDef.Name, mangledName);
        if (funcDef.Name == "__init__")
        {
            HasInit = true;
            InitFunctionName = mangledName;
        }

        //TODO: Maybe add a "Method" class?
        var method = new Function(Module, funcDef.Id, funcDef.Name, mangledName, funcDef.Body, funcDef.Args.Args, Scope);
        Methods.Add(method);
    }
}