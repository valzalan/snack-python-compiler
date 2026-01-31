using PythonCompiler.Assembly;

namespace PythonCompiler.Codegen;

/// <summary>
/// Context used when generating assembly instructions from IR instructions. Tracks specific register usage and stack allocations.
/// </summary>

public class Context
{
    // true == free
    private readonly Dictionary<Registers64, bool> _registerDict = new()
    {
        // Volatile registers
        { Registers64.R11, true },
        { Registers64.R10, true },
        //------TODO: These are argument registers as well!
        { Registers64.R9, true },
        { Registers64.R8, true },
        { Registers64.Rcx, true },
        { Registers64.Rdx, true },
        //--------

        // Add register saving mechanism to allocator.
        // Non-volatile registers
        { Registers64.Rbx, true },
        { Registers64.R12, true },
        { Registers64.R13, true },
        { Registers64.R14, true },
        { Registers64.R15, true },

        //TODO: Add even more registers?
    };

    private Dictionary<XmmRegisters, bool> _xmmRegisterDict = new()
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
        { XmmRegisters.Xmm8, true },
        { XmmRegisters.Xmm9, true },
        { XmmRegisters.Xmm10, true },
        { XmmRegisters.Xmm11, true },
        { XmmRegisters.Xmm12, true },
        { XmmRegisters.Xmm13, true },
        { XmmRegisters.Xmm14, true },
        { XmmRegisters.Xmm15, true },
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

    public List<Registers64> GetReservedRegisters()
    {
        var result = new List<Registers64>();
        foreach (var pair in _registerDict)
        {
            if(!pair.Value) result.Add(pair.Key);
        }
        return result;
    }

    public List<XmmRegisters> GetReservedXmmRegisters()
    {
        var result = new List<XmmRegisters>();
        foreach (var pair in _xmmRegisterDict)
        {
            if(!pair.Value) result.Add(pair.Key);
        }
        return result;
    }

    public Register ReserveNextRegister()
    {
        var register = _registerDict.First(pair => pair.Value).Key;
        _registerDict[register] = false;
        return Registers.GetRegister(register);
        // return register;
    }

    public XmmRegisters ReserveNextXmmRegister()
    {
        var register = _xmmRegisterDict.First(pair => pair.Value).Key;
        _xmmRegisterDict[register] = false;
        return register;
    }

    // public Registers64 ReserveNextRegister()
    // {
    //     var register = _registerDict.First(pair => pair.Value).Key;
    //     _registerDict[register] = false;
    //     return register;
    // }

    // public void FreeRegister(Register register)
    // {
    //     if (_registerDict.ContainsKey(register))
    //     {
    //         _registerDict[register] = true;
    //     }
    //     else if(_xmmRegisterDict.ContainsKey(register))
    //     {
    //         _xmmRegisterDict[register] = true;
    //     }
    //     else
    //     {
    //         // It should and will be though.
    //         // Console.WriteLine($"Tried to free {register}, but it's not reservable.");
    //     }
    // }

    public void FreeRegister(Registers64 register)
    {
        if (_registerDict.ContainsKey(register))
        {
            _registerDict[register] = true;
        }
    }

    public void FreeRegister(XmmRegisters register)
    {
        if (_xmmRegisterDict.ContainsKey(register))
        {
            _xmmRegisterDict[register] = true;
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