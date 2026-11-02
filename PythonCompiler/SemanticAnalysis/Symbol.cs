using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.SemanticAnalysis;

/// <summary>
/// Class representing a symbol.
/// </summary>

//TODO: What to do with the Type property?? it's not really used? not really updated? But would be useful for actual variables to stay unboxed.
public class Symbol : IOperand
{
    private static int _idCounter;

    public Symbol(Scope owner, string name, bool isGlobal = false)
    {
        Id = _idCounter++;
        Owner = owner;
        Name = name;
        IsGlobal = isGlobal;
    }

    public int Id;
    public Scope Owner;
    public string Name;
    public bool IsGlobal;
    public bool IsCaptured;
    
    //TODO: For what situation would this be needed in? Some error case I think. Use before define case?
    public bool IsDefined;

    //TODO:?
    public Function BoundFunction;

    public override string ToString() => Name;
}