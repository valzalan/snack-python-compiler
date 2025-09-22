using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

public interface IIrOperand;

//TODO: Might be useless but keep for now
public abstract class ImmediateOperand : IIrOperand;

public class ImmediateOperand<T> : ImmediateOperand
{
    public ImmediateOperand(T value)
    {
        Value = value;
    }

    public T Value;

    public override string ToString()
    {
        if (Value is string) return $"\"{Value}\"";
        return Value.ToString();
    }
}

public class TypeOperand : IIrOperand
{
    public TypeOperand(PyType type)
    {
        Type = type;
    }

    public PyType Type;

    public override string ToString() => Enum.GetName(Type);
}