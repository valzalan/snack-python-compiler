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
        Type = PyType.Unknown;
        // Type = type;
    }

    public int Id;
    public string Name;
    public PyType Type { get; set; }

    public override string ToString() => Name;
}