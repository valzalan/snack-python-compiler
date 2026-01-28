using PythonCompiler.Assembly;

namespace PythonCompiler.Codegen;

/// <summary>
/// Context used when generating assembly instructions from IR instructions. Tracks specific register usage and stack allocations.
/// </summary>

public class Context
{
    // true == free
    private readonly Dictionary<Register, bool> _registerDict = new()
    {
        // Volatile registers
        { Registers.R11, true },
        { Registers.R10, true },
        //------TODO: These are argument registers as well!
        { Registers.R9, true },
        { Registers.R8, true },
        { Registers.RCX, true },
        { Registers.RDX, true },
        //--------

        // Add register saving mechanism to allocator.
        // Non-volatile registers
        { Registers.RBX, true },
        { Registers.R12, true },
        { Registers.R13, true },
        { Registers.R14, true },
        { Registers.R15, true },

        //TODO: Add even more registers?
    };

    private Dictionary<Register, bool> _xmmRegisterDict = new()
    {
        //TODO: Improve reg allocator so these could also be used
        // ------ -Argument registers
        // { Registers.Xmm0, true },
        // { Registers.Xmm1, true },
        // { Registers.Xmm2, true },
        // { Registers.Xmm3, true },
        // { Registers.Xmm4, true },
        // { Registers.Xmm5, true },
        // { Registers.Xmm6, true },
        // { Registers.Xmm7, true },
        // --------------------------
        { Registers.Xmm8, true },
        { Registers.Xmm9, true },
        { Registers.Xmm10, true },
        { Registers.Xmm11, true },
        { Registers.Xmm12, true },
        { Registers.Xmm13, true },
        { Registers.Xmm14, true },
        { Registers.Xmm15, true },
    };

    public bool FreeRegisterAvailable(bool isFloat)
    {
        if (isFloat)
        {
            return _xmmRegisterDict.Any(pair => pair.Value);
        }
        else
        {
            return _registerDict.Any(pair => pair.Value);
        }
    }

    public List<Register> GetReservedRegisters()
    {
        var result = new List<Register>();
        foreach (var pair in _registerDict)
        {
            if(!pair.Value) result.Add(pair.Key);
        }
        foreach (var pair in _xmmRegisterDict)
        {
            if(!pair.Value) result.Add(pair.Key);
        }
        return result;
    }

    public Register ReserveNextRegister(bool xmmreg = false)
    {
        if (xmmreg)
        {
            var register = _xmmRegisterDict.First(pair => pair.Value).Key;
            _xmmRegisterDict[register] = false;
            return register;
        }
        else
        {
            var register = _registerDict.First(pair => pair.Value).Key;
            _registerDict[register] = false;
            return register;
        }
    }

    public void FreeRegister(Register register)
    {
        if (_registerDict.ContainsKey(register))
        {
            _registerDict[register] = true;
        }
        else if(_xmmRegisterDict.ContainsKey(register))
        {
            _xmmRegisterDict[register] = true;
        }
        else
        {
            // It should and will be though.
            // Console.WriteLine($"Tried to free {register}, but it's not reservable.");
        }
    }

    //TODO: Add StackFrame & StackSlot classes instead
    public int CurrentOffset { get; set; }
    public readonly int OffsetSize = (int) Size.Qword;

    public MemoryLocation AllocateOnStack()
    {
        CurrentOffset -= OffsetSize;
        return new MemoryLocation(Registers.RBP, CurrentOffset);
    }

    private int _generatedLocalLabelCounter;
    public string GetNewLocalLabelName()
    {
        return $".L{_generatedLocalLabelCounter++}";
    }

    public Label GetNewLocalLabel()
    {
        return new Label(GetNewLocalLabelName());
    }
}