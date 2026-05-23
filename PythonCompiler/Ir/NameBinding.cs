using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

/// <summary>
/// Class representing a name binding.
/// </summary>

//TODO: Why does this class exist? Id is not used, Type is always unknown.
// Well type might not be unknown forever?
public class NameBinding : IOperand
{
    private static int _idCounter;

    public NameBinding(string name, PyType type, bool isGlobal = false)
    {
        Id = _idCounter++;
        Name = name;
        //NOTE: To force runtime calls. Actual type info would be used for unboxed compilations later?
        Type = PyType.Unknown;
        // Type = type;
        IsGlobal = isGlobal;
    }

    public int Id;
    public string Name;
    public PyType Type;
    public bool IsGlobal;

    public override string ToString() => Name;
}