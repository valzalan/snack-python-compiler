using PythonCompiler.Assembly;

namespace PythonCompiler.Codegen;

public class StackFrame
{
    private int _stackSlotCount;
    private List<StackSlot> _allSlots = [];
    private Dictionary<string, StackSlot> _locals = new();
    private Dictionary<string, StackSlot> _parameters = new();
    private Dictionary<int, StackSlot> _spills = new();

    private List<Register> _usedCalleeSaveRegisters = [];

    // x64 ABI requires 16-byte alignment before call
    private const int FrameAlignment = 16;

    private int _size;

    public StackSlot GetOrCreateLocal(string name, int size)
    {
        if (_locals.ContainsKey(name))
        {
            return _locals[name];
        }
        else
        {
            return AllocateLocal(name, size);
        }
    }

    public StackSlot AllocateLocal(string name, int size)
    {
        var slot = new StackSlot(_stackSlotCount++, size);
        _allSlots.Add(slot);
        _locals[name] = slot;
        _size += size;
        return slot;
    }

    public StackSlot GetLocalSlot(string name)
    {
        return _locals[name];
    }

    public StackSlot CreateSpill(int vregId, int size)
    {
        var slot = new StackSlot(_stackSlotCount++, size);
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
        // Return address + rbp pushed
        var alignment = 8 + 8;
        alignment += _usedCalleeSaveRegisters.Count * 8;
        alignment += _size;
        var frameSize = _size;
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
            slot.Offset = currentOffset;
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
}