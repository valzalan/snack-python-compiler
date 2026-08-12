using PythonCompiler.Parsing;

namespace PythonCompiler.SemanticAnalysis;

public class Module
{
    public Module(List<Node> body)
    {
        Scope = new Scope();
        Body.AddRange(body);
    }

    //TODO: Do modules have names? YES THEY DO! eg.: __main__
    // public string Name;
    public Scope Scope;
    public List<Node> Body = [];
    
    public List<Function> Functions = [];
    public List<Class> Classes = [];
}