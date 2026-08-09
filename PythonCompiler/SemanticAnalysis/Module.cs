using PythonCompiler.Parsing;

namespace PythonCompiler.SemanticAnalysis;

public class Module
{
    public Module(List<Node> body)
    {
        Scope = new Scope();
        Body.AddRange(body);

        //TODO: Add proper AST walking, bc eg.: func defs inside if bodies are not registered currently.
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

    //TODO: Do modules have names? YES THEY DO! eg.: __main__
    // public string Name;
    public Scope Scope;
    public List<Node> Body = [];
    
    // Aggregator for every function defined in classes, functions, etc. Used only to generate subroutines
    public List<Function> AllFunctionsAndMethods = [];
    
    public List<Function> Functions = [];
    public List<Class> Classes = [];

    private void BuildFunctionDef(FunctionDef funcDef)
    {
        var mangledName = MangleFunctionName(funcDef.Name);
        var func = new Function(this, funcDef.Id, funcDef.Name, mangledName, funcDef.Body, funcDef.Parameters, Scope);
        
        AllFunctionsAndMethods.Add(func);
        Functions.Add(func);
        Scope.Functions[funcDef.Id] = func;
    }

    // NOTE: Name and count for mangling
    private Dictionary<string, int> _functionNames = [];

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

    private void BuildClassDef(ClassDef classDef)
    {
        // var bases = new List<Class>();
        // foreach (var node in classDef.Bases)
        // {
        //     bases.Add(_definedClasses[node.Id].Last());
        // }

        var mangledName = MangleClassName(classDef.Name);
        var cls = new Class(this, classDef.Id, classDef.Name, mangledName, classDef.Body, [], Scope);
        Classes.Add(cls);
        Scope.Classes[classDef.Id] = cls;
    }

    // NOTE: Name and count for mangling
    private Dictionary<string, int> _classNames = [];
    public string MangleClassName(string definedName)
    {
        if (_classNames.ContainsKey(definedName))
        {
            _classNames[definedName]++;
        }
        else
        {
            _classNames[definedName] = 0;
        }

        return $"{definedName}_{_classNames[definedName]}";
    }
}