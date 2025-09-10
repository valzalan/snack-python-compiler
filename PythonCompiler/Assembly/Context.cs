namespace PythonCompiler.Assembly;

public class Variable
{
    public string Name;
    public MemoryLocation Address;
    //TODO: Statically unknown types?
    // We could store type infos dynamically in a table, do lookups everytime its needed and dispatch based on that? I mean it was coming sooner or later
    public PyType Type;
    public bool IsList;
}

//TODO: This enum is used for higher lvl python type logic, and lower lvl asm type logic too. Bit confusing.
//TODO: Or is it actually just for low lvl asm logic? Def check later.
public enum PyType
{
    Int,
    Float,
    //TODO: Double is not a PyType, but is required currently.
    Double,
    Boolean,
    String,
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
    
    public List<Variable> Variables = [];
    
    public int CurrentOffset { get; set; }
    public readonly Instructions.Size OffsetSize = Instructions.Sizes.QWord;

    public MemoryLocation GetNextStackAddress()
    {
        var offset = CalculateNextOffset();
        return new MemoryLocation(Registers.FramePointer_RBP, offset);
    }
    
    public int CalculateNextOffset()
    {
        return CurrentOffset - OffsetSize.Bytes;
    }

    private int _tempVarCount;
    public string GetTempVariableName()
    {
        return $"~temp{_tempVarCount++}";
    }

    public Variable SetVariable(PyType type, string? name = null, bool isList = false)
    {
        name ??= GetTempVariableName();
        
        if (NameExists(name))
        {
            var existingVar = GetVariable(name);
            existingVar.Type = type;
            return existingVar;
        }
        else
        {
            var variable = new Variable
            {
                Name = name, 
                Type = type,
                IsList = isList,
                Address = GetNextStackAddress()
            };
            Variables.Add(variable);
            CurrentOffset -= OffsetSize.Bytes;
            return variable;
        }
    }

    public void AddVariable(string name, PyType type, MemoryLocation address)
    {
        Variables.Add(new Variable
        {
            Name = name,
            Type = type,
            Address = address
        });
    }

    public bool NameExists(string name)
    {
        return Variables.Any(item => item.Name == name);
    }
    
    public Variable GetVariable(string name)
    {
        return Variables.First(item => item.Name == name);
    }

    public Variable GetVariable(int offset)
    {
        return Variables.First(item => item.Address.Offset == offset);
    }
    
    public Variable GetListItem(string listName, int index)
    {
        var firstItem = GetVariable(listName);
        return GetVariable(firstItem.Address.Offset - index * OffsetSize.Bytes);
    }
}