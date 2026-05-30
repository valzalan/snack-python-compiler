using PythonCompiler.Assembly;

namespace PythonCompiler.Codegen;

//TODO: Add VirtualStackSlot maybe?
// Virtuals would have ids and size, but real stack slot wouldn't have id? IsAssigned would also not be needed then.
//TODO: This should also be a value struct?
public class StackSlot : MemoryAddress
{
    public StackSlot(StackFrame owner, int id, int size) : base(Registers.RBP, size, 0)
    {
        Owner = owner;
        Id = id;
    }

    //TODO:?
    public StackFrame Owner { get; private set; }

    public int Id { get; private set; }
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