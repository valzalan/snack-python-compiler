namespace PythonCompiler.Assembly;

//TODO: This enum is used for higher lvl python type logic, and lower lvl asm type logic too. Bit confusing.
//TODO: Or is it actually just for low lvl asm logic? Def check later.
// Might have to rename, there is no unknown python type? idk Figure out what it's actually used for and come up with a better name.
public enum PyType
{
    // C enum:
    // INT,    // 0
    // FLOAT,  // 1
    // BOOL,   // 2
    // STRING  // 3
    
    Int = 0,
    Float = 1,
    Boolean = 2,
    String = 3,
    //TODO: Double is not a PyType, but is required currently.
    Double,
    List,
    // Statically unknown type
    Unknown,
}

public class Context
{
    // true == free
    private Dictionary<Register, bool> _registerDict = new()
    {
        { Registers.RBX, true },
        { Registers.R12, true },
        { Registers.R13, true },
        { Registers.R14, true },
        { Registers.R15, true },
        
        { Registers.R11, true },
        { Registers.R10, true },
        { Registers.R9, true },
        { Registers.R8, true },
        { Registers.RCX, true },
        { Registers.RDX, true },
    };

    private Dictionary<Register, bool> _xmmRegisterDict = new()
    {
        //TODO: Improve reg allocator so these could also be used
        // { Registers.Xmm0, true },
        // { Registers.Xmm1, true },
        // { Registers.Xmm2, true },
        // { Registers.Xmm3, true },
        // { Registers.Xmm4, true },
        // { Registers.Xmm5, true },
        // { Registers.Xmm6, true },
        // { Registers.Xmm7, true },
        { Registers.Xmm8, true },
        { Registers.Xmm9, true },
        { Registers.Xmm10, true },
        { Registers.Xmm11, true },
        { Registers.Xmm12, true },
        { Registers.Xmm13, true },
        { Registers.Xmm14, true },
        { Registers.Xmm15, true },
    };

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
    
    public int CurrentOffset { get; set; }
    public readonly Size OffsetSize = Sizes.QWord;

    public MemoryLocation AllocateOnStack()
    {
        CurrentOffset -= OffsetSize.Bytes;
        return new MemoryLocation(Registers.FramePointer_RBP, CurrentOffset);
    }
}