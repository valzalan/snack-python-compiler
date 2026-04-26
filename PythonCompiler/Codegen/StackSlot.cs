using PythonCompiler.Assembly;

namespace PythonCompiler.Codegen;

//TODO: Add VirtualStackSlot maybe?
// Virtuals would have ids and size, but real stack slot wouldn't have id? IsAssigned would also not be needed then.
public class StackSlot : MemoryAddress
{
    public StackSlot(int id, int size) : base(Registers.RBP, 0, size)
    {
        Id = id;
    }

    public int Id { get; }
    public bool IsAssigned { get; private set; }

    public void Assign(int offset)
    {
        Offset = -offset;
        IsAssigned = true;
    }

    public override string ToString()
    {
        return IsAssigned ? base.ToString() : $"%{Id}";
    }
}