namespace PythonCompiler.Codegen;

public sealed class StackFrame
{
    private Dictionary<string, StackSlot> _locals = new();
    private Dictionary<string, StackSlot> _parameters = new();
    private Dictionary<int, StackSlot> _spills = new();

    // offset grows positively (stack grows downward)
    private int _currentOffset = 0;

    // x64 ABI requires 16-byte alignment before call
    private const int FrameAlignment = 16;

    public StackSlot AllocateLocal(string name, int size)
    {
        _currentOffset += size;
        var slot = new StackSlot(_currentOffset, size);
        _locals[name] = slot;
        return slot;
    }

    public StackSlot GetLocalSlot(string name)
    {
        return _locals[name];
    }

    public StackSlot CreateSpill(int vregId, int size)
    {
        _currentOffset += size;
        var slot = new StackSlot(_currentOffset, size);
        _spills[vregId] = slot;
        return slot;
    }

    public StackSlot GetSpillSlot(int vregId)
    {
        return _spills[vregId];
    }

    public int GetFrameSize()
    {
        return _currentOffset;
    }

    //TODO:?
    // private static int Align(int value, int alignment)
    // {
    //     return (value + alignment - 1) & ~(alignment - 1);
    // }
}