using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

/// <summary>
/// Context used when generating assembly instructions from IR instructions. Tracks specific register usage and stack allocations.
/// </summary>

public class Context
{
    //TODO: Not used currently
    // private int _generatedLocalLabelCounter;
    // public string GetNewLocalLabelName()
    // {
    //     return $".L{_generatedLocalLabelCounter++}";
    // }
    //
    // public Label GetNewLocalLabel()
    // {
    //     return new Label(GetNewLocalLabelName());
    // }

    //TODO: These might not be needed:
    private GprRegisters ReserveNextRegister()
    {
        var regEnum = _registerDict.First(pair => pair.Value).Key;
        _registerDict[regEnum] = false;
        // return Registers.GetRegister(regEnum);
        return regEnum;
    }

    private bool FreeRegisterAvailable()
    {
        return _registerDict.Any(pair => pair.Value);
    }

    private XmmRegisters ReserveNextXmmRegister()
    {
        var regEnum = _xmmRegisterDict.First(pair => pair.Value).Key;
        _xmmRegisterDict[regEnum] = false;
        // return Registers.GetXmmRegister(regEnum);
        return regEnum;
    }

    private bool FreeXmmRegAvailable()
    {
        return _xmmRegisterDict.Any(pair => pair.Value);
    }

    private void FreeAllRegisters()
    {
        foreach (var key in _registerDict.Keys)
        {
            _registerDict[key] = true;
        }

        foreach (var key in _xmmRegisterDict.Keys)
        {
            _xmmRegisterDict[key] = true;
        }
    }

    // true == free
    private readonly Dictionary<GprRegisters, bool> _registerDict = new()
    {
        // Volatile registers
        { GprRegisters.R11, true },
        { GprRegisters.R10, true },
        //------TODO: These are argument registers as well!
        { GprRegisters.R9, true },
        { GprRegisters.R8, true },
        { GprRegisters.Rcx, true },
        { GprRegisters.Rdx, true },
        //--------

        // Add register saving mechanism to allocator.
        // Non-volatile registers
        { GprRegisters.Rbx, true },
        { GprRegisters.R12, true },
        { GprRegisters.R13, true },
        { GprRegisters.R14, true },
        { GprRegisters.R15, true },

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
}