using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.SemanticAnalysis;

public class SymbolTable
{
    public SymbolTable(Module module)
    {
        Module = module;
    }

    public Dictionary<int, Function> Functions = [];
    public Dictionary<int, Class> Classes = [];
    public Module Module;
    
    public List<string> Imports = [];
    
    // public static HashSet<string> BuiltinModules = ["builtins", "random"];

    public static Dictionary<string, Label> BuiltinModules = new()
    {
        {"builtins", new Label("_builtins_initModule", true)},
        {"random", new Label("_random_initModule", true)},
    };
    
    public Dictionary<string, Module> ImportedModules = [];
    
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