using PythonCompiler.Ast;

namespace PythonCompiler.Ir;

public class Function
{
    public Function(Module module, int id, string definedName, string mangledName, List<Node> body, List<Ast.Arg> args, Scope enclosingScope)
    {
        Module = module;
        DefinitionId = id;
        DefinedName = definedName;
        MangledName = mangledName;
        Body = body;
        Scope = new Scope(enclosingScope);

        foreach (var arg in args)
        {
            Arguments.Add(new Arg(arg.Name, PyType.Unknown));
        }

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

    public string DefinedName;
    public string MangledName;
    public int DefinitionId;
    public Scope Scope;
    public Module Module;
    public List<Node> Body;
    public List<Arg> Arguments = [];
    public IrControlFlowGraph Cfg;

    public List<Function> NestedFunctions = [];

    private Dictionary<string, List<Class>> _definedClasses = new();
    public List<Class> DefinedClasses = [];

    //TODO: This is also duplicated in Module, we might add an ast generation pass? Do it like with symbolResolver? Merge Ir.Module and Ast.Module?
    private void BuildFunctionDef(FunctionDef funcDef)
    {
        var mangledName = Module.MangleFunctionName(funcDef.Name);
        var func = new Function(Module, funcDef.Id, funcDef.Name, mangledName, funcDef.Body, funcDef.Args.Args, Scope);

        NestedFunctions.Add(func);
        Scope.Functions[funcDef.Id] = func;
    }

    private void BuildClassDef(ClassDef classDef)
    {
        //TODO: Remove!!
        var classVar = Scope.GetOrCreate(classDef.Name, PyType.Class);

        var bases = new List<Class>();
        foreach (var node in classDef.Bases)
        {
            bases.Add(_definedClasses[node.Id].Last());
        }
        var cls = new Class(classDef.Name, bases, classVar);

        if (!_definedClasses.ContainsKey(classDef.Name))
        {
            _definedClasses[classDef.Name] = [cls];
        }
        else
        {
            _definedClasses[classDef.Name].Add(cls);
        }

        foreach (var node in classDef.Body)
        {
            switch (node)
            {
                case FunctionDef funcDef:
                {
                    // BuildClassFunction(cls, funcDef);
                    // var funcName = cls.MethodNames[funcDef.Name];
                    break;
                }
                case Assign assign:
                {
                    break;
                }
                case Pass:
                    // Do nothing
                    break;
                default:
                    throw new NotImplementedException();
            }
        }
    }

    // private void BuildClassFunction(Class cls, FunctionDef funcDef)
    // {
    //     var index = _definedClasses[cls.Name].Count - 1;
    //     var mangledName = $"{cls.Name}_{funcDef.Name}{index}";
    //     cls.MethodNames.Add(funcDef.Name, mangledName);
    //     if (funcDef.Name == "__init__")
    //     {
    //         cls.HasInit = true;
    //         cls.InitFunctionName = mangledName;
    //     }
    //
    //     //TODO: Maybe add a "Method" class?
    //     // var func = new Function(funcDef.Name, mangledName, funcDef.Body, funcDef.Args.Args, Scope);
    //     // var funcBuilder = new IrBuilder();
    //     // funcBuilder.Build(func);
    //     // funcBuilder.Print();
    //     // func.Cfg = funcBuilder.FinalizeCfg();
    //
    //     // AllFunctions.Add(func);
    //     // AllFunctions.AddRange(funcBuilder.AllFunctions);
    // }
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