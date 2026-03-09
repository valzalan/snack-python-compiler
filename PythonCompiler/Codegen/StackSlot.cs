using PythonCompiler.Assembly;

namespace PythonCompiler.Codegen;

public class StackSlot : MemoryLocation
{
    public StackSlot(int id, int size) : base(size)
    {
        Id = id;
    }

    public int Id { get; }
    public bool IsAssigned { get; private set; }

    private int _offset;
    public int Offset
    {
        get => _offset;
        set
        {
            _offset = value;
            IsAssigned = true;
        }
    }

    public override string ToString()
    {
        return IsAssigned ? $"[rbp - {Offset}]" : $"%{Id}";
    }
}