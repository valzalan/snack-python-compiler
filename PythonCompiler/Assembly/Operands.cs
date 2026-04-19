using System.Globalization;
using PythonCompiler.Ir;

namespace PythonCompiler.Assembly;

/// <summary>
/// Classes representing label and immediate operands for asm instructions.
/// </summary>

// TODO: FOR WHOLE PROJECT, avoid ToString overloads and create methods for each use case returning strings. ToLineString, ToOperandString?
public interface IOperand;

public interface IRegister : IOperand
{
    public string Name { get; }
}

public abstract class MemoryLocation : IOperand
{
    protected MemoryLocation(int size)
    {
        Size = size;
    }

    public int Size { get; }
}

public class Label : IOperand
{
    public Label(string name)
    {
        Name = name;
    }

    public string Name;
    
    public override string ToString() => Name;
}

//TODO: Rename to ValueOperand? "Immediate" is used in asm context, there is no bool and str and stuff in asm land for imm values
public abstract class ImmOperand : IOperand;

public class ImmOperand<T> : ImmOperand
{
    public ImmOperand(T value)
    {
        Value = value;
    }

    public T Value;

    public override string ToString()
    {
        if (Value is string) return $"\"{Value}\"";
        if (Value is bool boolVal) return boolVal ? "1" : "0";
        if (Value is double fval)
        {
            var formatInfo = new NumberFormatInfo
            {
                NumberDecimalSeparator = "."
            };
            return fval.ToString("0.0########", formatInfo);
        }

        return Value.ToString();
    }
}

//TODO: Is this still useful?
public class TypeOperand : IOperand
{
    public TypeOperand(PyType type)
    {
        Type = type;
    }

    public PyType Type;

    public override string ToString() => Type.ToString();
}