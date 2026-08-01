using PythonCompiler.Ir;
using PythonCompiler.Parsing;

namespace PythonCompiler.SemanticAnalysis;

public class Function
{
    public Function(Module module, int id, string definedName, string mangledName, List<Node> body, List<Parameter> parameters, Scope enclosingScope)
    {
        Module = module;
        DefinitionId = id;
        DefinedName = definedName;
        MangledName = mangledName;
        Body = body;
        Parameters = parameters;
        
        foreach (var arg in parameters)
        {
            ParameterNames.Add(arg.Name);
            
            if (arg.Kind == ParameterKind.KwArg)
            {
                KwargName = arg.Name;
            }
            else if(arg.Kind == ParameterKind.VarArg)
            {
                VarargName = arg.Name;
            }
        }
        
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

    public string DefinedName;
    public string MangledName;
    public int DefinitionId;
    public Scope Scope;
    public Module Module;
    public List<Node> Body;
    public List<Parameter> Parameters;
    // public Arguments Arguments;

    public int ParameterCount => ParameterNames.Count;
    //TODO: This might actually be redundant now that we have List<Parameter>
    public List<string> ParameterNames = [];
    
    public string? VarargName;
    public bool HasVararg => VarargName != null;
    
    public string? KwargName;
    public bool HasKwarg => KwargName != null;
    
    public IrControlFlowGraph Cfg;

    public List<Function> NestedFunctions = [];
    public List<Class> Classes = [];

    //TODO: This is also duplicated in Module, we might add an ast generation pass? Do it like with symbolResolver? Merge Ir.Module and Ast.Module?
    private void BuildFunctionDef(FunctionDef funcDef)
    {
        var mangledName = Module.MangleFunctionName(funcDef.Name);
        var func = new Function(Module, funcDef.Id, funcDef.Name, mangledName, funcDef.Body, funcDef.Parameters, Scope);
        
        Module.AllFunctionsAndMethods.Add(func);
        NestedFunctions.Add(func);
        Scope.Functions[funcDef.Id] = func;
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