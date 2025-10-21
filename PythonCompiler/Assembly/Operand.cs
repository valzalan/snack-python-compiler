using PythonCompiler.Ir;

namespace PythonCompiler.Assembly;

/// <summary>
/// Classes representing label and immediate operands for asm instructions.
/// </summary>

// TODO: FOR WHOLE PROJECT, avoid ToString overloads and create methods for each use case returning strings. ToLineString, ToOperandString?
public interface IOperand;

public class Label : IOperand, IIrOperand
{
    public Label(string name)
    {
        Name = name;
    }

    public string Name;
    
    public override string ToString() => Name;
}

public class ImmOperand : IOperand
{
    public ImmOperand(int value)
    {
        Value = value;
    }

    public int Value;

    public override string ToString() => Value.ToString();
}