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
        
        foreach (var param in parameters)
        {
            Parameters.Add(param);
            if (param.Kind == ParameterKind.VarArg) VarArg = param;
            if (param.Kind == ParameterKind.KwArg) KwArg = param;
            if (param.Kind == ParameterKind.PositionalOnly) PosOnlyParamNames.Add(param.Name);
            if (param.Kind == ParameterKind.Normal) StandardParamNames.Add(param.Name);
            if (param.Kind == ParameterKind.KeywordOnly) KeywordOnlyParamNames.Add(param.Name);
          
            if (param.Default != null)
            {
                if (param.Kind == ParameterKind.KeywordOnly)
                {
                    KeywordOnlyDefaults[param.Name] = param.Default;
                }
                else
                {
                    Defaults.Add(param.Default);
                }
            }
        }
        
        Scope = new Scope(enclosingScope);
    }

    public int Id;
    public string DefinedName;
    public string MangledName;
    
    public Scope Scope;
    public List<Node> Body;

    public List<Parameter> Parameters = [];
    public List<Node> Defaults = [];
    public List<string> PosOnlyParamNames = [];
    public List<string> StandardParamNames = [];
    public List<string> KeywordOnlyParamNames = [];
    public Dictionary<string, Node> KeywordOnlyDefaults = [];

    public Parameter? VarArg;
    public string? VarargName => VarArg?.Name;
    public bool HasVararg => VarArg != null;

    public Parameter? KwArg;
    public string? KwargName => KwArg?.Name;
    public bool HasKwarg => KwArg != null;
    
    public List<Function> NestedFunctions = [];
    public List<Class> Classes = [];
}