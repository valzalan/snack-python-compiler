namespace PythonCompiler.Assembly;

public abstract class StaticData : IMemoryOperand
{
    // Declaration sizes
    // db → 1 byte
    // dw → 2 bytes
    // dd → 4 bytes
    // dq → 8 bytes
    protected StaticData(string name, int size)
    {
        Name = name;
        Size = size;
    }

    public string Name { get; }
    public int Size { get; set; }

    public override string ToString()
    {
        return $"[{Name}]";
    }
}

public class StaticData<T> : StaticData
{
    public StaticData(string name, T value, int size) : base(name, size)
    {
        Value = value;
    }

    public T Value { get; }
}