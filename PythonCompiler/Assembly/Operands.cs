using System.Globalization;
using PythonCompiler.Ir;

namespace PythonCompiler.Assembly;

/// <summary>
/// Classes representing label and immediate operands for asm instructions.
/// </summary>

// TODO: FOR WHOLE PROJECT, avoid ToString overloads and create methods for each use case returning strings. ToLineString, ToOperandString?
// Or maybe even better would be "ToAsmString", "ToIrString", and regular "ToString"? or "ToDebugString"?
public interface IOperand;

public interface IRegister : IOperand
{
    public string Name { get; }
}

public interface IMemoryOperand : IOperand
{
    public int Size { get; }
}

public class MemoryAddress : IMemoryOperand
{
    public MemoryAddress(Register register, int offset, int size)
    {
        BaseRegister = register;
        Offset = offset;
        Size = size;
    }

    public int Size { get; }
    public Register BaseRegister { get; }
    public int Offset { get; set; }

    public override string ToString()
    {
        var sign = Offset < 0 ? "-" : "+";
        var offsetStr = $" {sign} {Math.Abs(Offset)}";
        return $"[{BaseRegister}{(Offset != 0 ? offsetStr : "")}]";
    }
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

public abstract class ValueOperand : IOperand;

public class ValueOperand<T> : ValueOperand
{
    public ValueOperand(T value)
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