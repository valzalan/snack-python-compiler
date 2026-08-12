using PythonCompiler.Ir;
using PythonCompiler.Parsing;

namespace PythonCompiler.SemanticAnalysis;

public class Function
{
    public Function(int id, string definedName, string mangledName, List<Node> body, List<Parameter> parameters, Scope enclosingScope)
    {
        Id = id;
        DefinedName = definedName;
        MangledName = mangledName;
        Body = body;
        Parameters = parameters;
        
        foreach (var arg in parameters)
        {
            if (arg.Kind == ParameterKind.KwArg)
            {
                KwargName = arg.Name;
            }
            else if(arg.Kind == ParameterKind.VarArg)
            {
                VarargName = arg.Name;
            }
            else
            {
                FixedParamNames.Add(arg.Name);
            }
        }
        
        Scope = new Scope(enclosingScope);
    }

    public int Id;
    public string DefinedName;
    public string MangledName;
    
    public Scope Scope;
    public List<Node> Body;
    public IrControlFlowGraph Cfg;

    public List<Parameter> Parameters;
    public List<string> FixedParamNames = [];
    
    public string? VarargName;
    public bool HasVararg => VarargName != null;
    
    public string? KwargName;
    public bool HasKwarg => KwargName != null;
    

    public List<Function> NestedFunctions = [];
    public List<Class> Classes = [];
}