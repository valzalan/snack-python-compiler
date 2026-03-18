using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

/// <summary>
/// Class representing a variable.
/// </summary>

public class Variable : IOperand
{
    private static int _idCounter;

    public Variable(string name, PyType type)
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