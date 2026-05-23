using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

/// <summary>
/// Class representing a name binding.
/// </summary>

public class NameBinding : IOperand
{
    private static int _idCounter;

    public NameBinding(string name, PyType type)
    {
        Id = _idCounter++;
        Name = name;
        //NOTE: To force runtime calls. Actual type info would be used for unboxed compilations later?
        Type = PyType.Unknown;
        // Type = type;
    }

    public int Id;
    public string Name;
    public PyType Type { get; set; }

    public override string ToString() => Name;
}