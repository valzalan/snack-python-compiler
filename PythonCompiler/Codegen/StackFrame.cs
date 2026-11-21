using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Codegen;

//TODO: Add stack walking at some point: Need to add a way to represent memory locations with a register as the address inside
// To get to the Grandparent's frame:
// mov rax, [rbp] (Now rax is the Parent's rbp)
// mov rbx, [rax] (Now rbx is the Grandparent's rbp)
// mov rdx, [rbx + offset] (Access data in the grandparent's frame)

public class StackFrame
{
    private static int _idCount;

    public StackFrame()
    {
        Id = _idCount++;
    }

    public int Id { get; private set; }

    private int _stackSlotCount;

    private List<StackSlot> _allSlots = [];
    private Dictionary<string, StackSlot> _locals = new();
    private Dictionary<string, StackSlot> _parameters = new();
    private Dictionary<int, StackSlot> _spills = new();

    private List<Register> _usedCalleeSaveRegisters = [];

    private int _outgoingArgSlotCount;
    
    // x64 ABI requires 16-byte alignment before call
    private const int FrameAlignment = 16;

    private int _size;

    public StackSlot AllocateLocal(string name, int size)
    {
        var slot = new StackSlot(this, _stackSlotCount++, size);
        _allSlots.Add(slot);
        _locals[name] = slot;
        _size += size;
        return slot;
    }

    public StackSlot GetLocalSlot(string name)
    {
        return _locals[name];
    }

    public StackSlot GetSlot(string name)
    {
        if (_locals.ContainsKey(name))
        {
            return _locals[name];
        }

        throw new Exception();
    }

    public bool HasLocalSlot(string name)
    {
        return _locals.ContainsKey(name);
    }

    public StackSlot GetOrCreateSpillSlot(int vregId, int size)
    {
        return HasSpillSlot(vregId) ? GetSpillSlot(vregId) : CreateSpill(vregId, size);
    }

    //TODO: Do spill slots live throughout the function lifetime? I don't think so. Are we allocating more space here then necessary?
    public StackSlot CreateSpill(int vregId, int size)
    {
        var slot = new StackSlot(this, _stackSlotCount++, size);
        _allSlots.Add(slot);
        _spills[vregId] = slot;
        _size += size;
        return slot;
    }

    public StackSlot GetSpillSlot(int vregId)
    {
        return _spills[vregId];
    }

    public bool HasSpillSlot(int vregId)
    {
        return _spills.ContainsKey(vregId);
    }

    // Only includes space for locals + spills + padding for alignment
    public int GetFrameSize()
    {
        var reserved = Settings.CallingConvention.ShadowSpace
                       + _size
                       + _outgoingArgSlotCount * 8
                       + _callSaveSlotCount * 8;
        
        // Return address + rbp pushed
        var alignment = 8 + 8;
        alignment += _usedCalleeSaveRegisters.Count * 8;
        alignment += reserved;
        
        var frameSize = reserved;
        // Align to 16 byte boundary
        frameSize += alignment % FrameAlignment;
        return frameSize;
    }

    public void CalculateOffsets()
    {
        var currentOffset = _usedCalleeSaveRegisters.Count * 8;
        foreach (var slot in _allSlots)
        {
            currentOffset += slot.Size;
            slot.Assign(currentOffset);
        }
    }

    public void AddUsedCalleeSaveReg(Register reg)
    {
        if (_usedCalleeSaveRegisters.All(r => r.BaseReg != reg.BaseReg))
        {
            _usedCalleeSaveRegisters.Add(reg);
        }
    }

    public List<Register> GetUsedCalleeSaveRegisters()
    {
        return _usedCalleeSaveRegisters;
    }

    public bool HasUsedCalleeSaveRegisters()
    {
        return _usedCalleeSaveRegisters.Count > 0;
    }

    public void ReserveOutgoingArgSlots(int count)
    {
        _outgoingArgSlotCount = Math.Max(_outgoingArgSlotCount, count);
    }
    
    private int _callSaveSlotCount;

    public void ReserveCallSaveSlots(int count)
    {
        _callSaveSlotCount = Math.Max(_callSaveSlotCount, count);
    }
    
    public MemoryAddress GetCallSaveSlotAddress(int index)
    {
        var offset = Settings.CallingConvention.ShadowSpace + _outgoingArgSlotCount * 8 + index * 8;
        return new MemoryAddress(Registers.RSP, 8, offset);
    }
}