using PythonCompiler.Parsing;

namespace PythonCompiler.SemanticAnalysis;

public class Module
{
    public Module(string name, string filePath, List<Node> body)
    {
        Name = name;
        FilePath = filePath;
        Scope = new Scope();
        Body.AddRange(body);
    }
    
    public string Name;
    public string FilePath;
    //TODO: Is this the best place for this?
    public string EntryLabel => $"_module_init_{Name}";
    public Scope Scope;
    public List<Node> Body = [];
    
    public List<Function> Functions = [];
    public List<Class> Classes = [];
}