namespace PythonCompiler.Assembly;

public abstract class StaticData : MemoryLocation
{
    // Declaration sizes
    // db → 1 byte
    // dw → 2 bytes
    // dd → 4 bytes
    // dq → 8 bytes
    protected StaticData(string name, int size) : base(size)
    {
        Name = name;
    }

    public string Name { get; }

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