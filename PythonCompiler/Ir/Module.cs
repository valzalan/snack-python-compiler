using PythonCompiler.Ast;

namespace PythonCompiler.Ir;

public class Module
{
    public Module(Ast.Module astModule)
    {
        Scope = new Scope();

        Body.AddRange(astModule.Body);

        foreach (var node in Body)
        {
            switch (node)
            {
                case FunctionDef funcDef:
                    BuildFunctionDef(funcDef);
                    break;
                // case ClassDef classDef:
                //     BuildClassDef(classDef);
                //     break;
            }
        }
    }

    //TODO: Do modules have names? YES THEY DO! eg.: __main__
    // public string Name;
    public Scope Scope;
    public List<Node> Body = [];

    public List<Function> Functions = [];
    public List<Class> Classes = [];

    public string MangleFunctionName(string definedName)
    {
        if (_functionNames.ContainsKey(definedName))
        {
            _functionNames[definedName]++;
        }
        else
        {
            _functionNames[definedName] = 0;
        }

        return $"{definedName}_{_functionNames[definedName]}";
    }

    // NOTE: Name and count for mangling
    private Dictionary<string, int> _functionNames = [];

    private void BuildFunctionDef(FunctionDef funcDef)
    {
        var mangledName = MangleFunctionName(funcDef.Name);
        var func = new Function(this, funcDef.Id, funcDef.Name, mangledName, funcDef.Body, funcDef.Args.Args, Scope);

        Functions.Add(func);
        Scope.Functions[funcDef.Id] = func;
    }
}