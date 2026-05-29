using PythonCompiler.Ast;

namespace PythonCompiler.Ir;

public class Module
{
    public Module(Ast.Module astModule)
    {
        Scope = new Scope();

        Body.AddRange(astModule.Body);

        foreach (var node in astModule.Body)
        {
            switch (node)
            {
                case ClassDef classDef:
                    var cls = new Class(classDef, Scope);
                    Classes.Add(cls);
                    break;
                case FunctionDef funcDef:
                    var func = new Function(funcDef, Scope);
                    Functions.Add(func);
                    break;
            }
        }
    }

    //TODO: Do modules have names?
    // public string Name;
    public Scope Scope;
    public List<Node> Body = [];

    //TODO: These might be redundant, scope should hold these?
    public List<Class> Classes = [];
    public List<Function> Functions = [];
}