using PythonCompiler.Assembly;

namespace PythonCompiler.Codegen;

public class StackSlot : MemoryLocation
{
    public StackSlot(int offset, int size) : base(size)
    {
        Offset = offset;
    }

    //TODO:?
    // public int Id { get; }

    public int Offset { get; }

    public override string ToString() => $"[rbp - {Offset}]";
}