using System.Globalization;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen.Assembly;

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

//TODO: This should be removed
public interface IMemoryOperand : IOperand
{
    public int Size { get; }
}

//TODO: Should operands be pass by value structs?
// Maybe this should be called something else
public class MemoryAddress : IMemoryOperand
{
    public MemoryAddress(IRegister register, int size = 8, int offset = 0)
    {
        BaseRegister = register;
        Size = size;
        Offset = offset;
    }

    public MemoryAddress(Label label)
    {
        Label = label;
    }

    public IRegister? BaseRegister { get; }
    public int Size { get; }
    public virtual int Offset { get; protected set; }
    public Label? Label { get; }

    public override string ToString()
    {
        if (Label != null) return $"[{Label}]";
        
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
    
    public Label(string name, bool isExtern = false, bool isGlobal = false)
    {
        Name = name;
        IsExtern = isExtern;
        IsGlobal = isGlobal;
    }

    public string Name;
    public bool IsExtern;
    public bool IsGlobal;

    public override string ToString()
    {
        var prefix = (IsExtern || IsGlobal) && OperatingSystem.IsMacOS() ? "_" : "";
        return $"{prefix}{Name}";
    }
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