using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Codegen;

//TODO: Add VirtualStackSlot maybe?
// Virtuals would have ids and size, but real stack slot wouldn't have id? IsAssigned would also not be needed then.
//TODO: This should also be a value struct?
//TODO: Maybe StackSlot shouldn't be inheriting from MemoryAddress. It should stay as an IOperand though.
public class StackSlot : MemoryAddress
{
    public StackSlot(StackFrame owner, int id, int size) : base(Registers.RBP, size, 0)
    {
        Owner = owner;
        Id = id;
    }
    
    public StackFrame Owner { get; private set; }
    public int Id { get; private set; }
    public bool IsAssigned { get; private set; }

    public override int Offset
    {
        get
        {
            if (!IsAssigned)
            {
                throw new Exception("StackSlot is not yet assigned!");
            }
            return base.Offset;
        }
        
        protected set => base.Offset = value;
    }

    public void Assign(int offset)
    {
        IsAssigned = true;
        Offset = -offset;
    }

    public override string ToString()
    {
        return IsAssigned ? base.ToString() : $"%{Id}";
    }
}