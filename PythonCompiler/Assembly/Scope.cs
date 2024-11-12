namespace PythonCompiler.Assembly;

public class Scope
{
    public Scope()
    {
        for (var i = 1; i < 100; i++)
        {
            _virtualRegisterDict.Add(new Register($"r{i}"), true);
        }
    }

    private Dictionary<string, MemoryLocation> _localVariables = [];

    private int _tempVariableCount;

    //TODO: Better solution?
    //TODO: Handle case when more needed
    // true == free
    private Dictionary<Register, bool> _virtualRegisterDict = new();
    private Dictionary<Register, bool> _realRegisterDict = new()
    {
        { Registers.R12, true },
        { Registers.R13, true },
        { Registers.R14, true },
        { Registers.R15, true },
    };

    private Dictionary<Register, bool> _registerDict => _virtualRegisterDict;

    
    public MemoryLocation StoreVariable(string name)
    {
        if (_localVariables.ContainsKey(name))
        {
            return _localVariables[name];
        }
        
        if (name == NextTempVariableName)
        {
            _tempVariableCount++;
        }

        var address = GetNextStackAddress();
        _localVariables.Add(name, address);
        return address;
    }

    public string NextTempVariableName => $"~temp{_tempVariableCount}";
    
    public MemoryLocation GetVariableAddress(string name)
    {
        return _localVariables[name];
    }

    public int CalculateNextOffset()
    {
        var int32Size = 4;
        return (_localVariables.Count + 1) * int32Size * -1;
    }

    public MemoryLocation GetNextStackAddress()
    {
        var offset = CalculateNextOffset();
        return new MemoryLocation(Registers.FramePointer_RBP, offset);
    }
    
    public Register ReserveNextRegister()
    {
        var register = _registerDict.First(pair => pair.Value).Key;
        _registerDict[register] = false;
        return register;
    }

    public void FreeRegister(Register register)
    {
        _registerDict[register] = true;
    }
    
    //TODO: Check if needed for every stack addition
    //     // var int32Size = 4;
    //     // Make room for a 4-byte local variable
    //     // Instructions.Add(new Instructions.Sub(Registers.StackPointer_RSP, int32Size));
    
    public MemoryLocation StoreIntVariable(List<Instruction> instructions, Operand value, string? name = null)
    {
        if (value is ImmediateOperand imm) return StoreIntVariable(instructions, imm.ImmediateValue, name);
        if (value is RegisterOperand reg) return StoreIntVariable(instructions, reg.RegisterValue, name);
        if (value is MemoryOperand mem) return StoreIntVariable(instructions, mem.AddressValue, name);
        throw new ArgumentException();
    }
    
    public MemoryLocation StoreIntVariable(List<Instruction> instructions, int value, string? name = null)
    {
        name ??= NextTempVariableName;
        var address = StoreVariable(name);
        instructions.Add(new Instructions.Mov(address, value));
        return address;
    }
    
    public MemoryLocation StoreIntVariable(List<Instruction> instructions, Register register, string? name = null)
    {
        name ??= NextTempVariableName;
        var address = StoreVariable(name);
        instructions.Add(new Instructions.Mov(address, register));
        return address;
    }
    
    public MemoryLocation StoreIntVariable(List<Instruction> instructions, MemoryLocation srcAddress, string? name = null)
    {
        name ??= NextTempVariableName;
        var address = StoreVariable(name);
        var reg = ReserveNextRegister();
        instructions.Add(new Instructions.Mov(reg, srcAddress));
        instructions.Add(new Instructions.Mov(address, reg));
        FreeRegister(reg);
        return address;
    }
    
    // NOTE: Free after call
    public Register LoadIntVariable(List<Instruction> instructions, string name)
    {
        var address = GetVariableAddress(name);
        return LoadIntVariable(instructions, address);
    }
    
    // NOTE: Free after call
    public Register LoadIntVariable(List<Instruction> instructions, MemoryLocation srcAddress)
    {
        var register = ReserveNextRegister();
        instructions.Add(new Instructions.Mov(register, srcAddress));
        return register;
    }
    
    // NOTE: Free after call
    public Register LoadIntValue(List<Instruction> instructions, int value)
    {
        var register = ReserveNextRegister();
        instructions.Add(new Instructions.Mov(register, value));
        return register;
    }
}