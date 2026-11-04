using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.SemanticAnalysis;

/// <summary>
/// Class representing a symbol.
/// </summary>

public enum SymbolStorage
{
    Local,
    Global,
    Cell,
    Class
}

//TODO: What to do with the Type property?? it's not really used? not really updated? But would be useful for actual variables to stay unboxed.
public class Symbol : IOperand
{
    private static int _idCounter;
    
    public Symbol(Scope owner, string name, SymbolStorage storage)
    {
        Id = _idCounter++;
        Owner = owner;
        Name = name;
        Storage = storage;
    }
    
    public int Id;
    public Scope Owner;
    public string Name;
    public SymbolStorage Storage;
    public bool IsGlobal => Storage == SymbolStorage.Global;
    public bool IsCaptured => Storage == SymbolStorage.Cell;
    
    //TODO: For what situation would this be needed in? Some error case I think. Use before define case?
    public bool IsDefined;

    //TODO:?
    public Function BoundFunction;

    public override string ToString() => Name;
}