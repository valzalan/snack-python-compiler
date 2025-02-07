namespace PythonCompiler.Assembly;

public class Variable
{
    public string Name;
    public virtual MemoryLocation Address { get; set; }
    public virtual Type Type { get; set; }
}

public class Scope
{
    public Scope()
    {
        for (var i = 1; i < 100; i++)
        {
            _virtualRegisterDict.Add(new Register($"r{i}"), true);
        }
    }

    // true == free
    private Dictionary<Register, bool> _virtualRegisterDict = new();
    //TODO: Register allocation strategy
    private Dictionary<Register, bool> _realRegisterDict = new()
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

    private Dictionary<Register, bool> _registerDict => _realRegisterDict;
    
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
    
    public Dictionary<string, Variable> Variables = [];
    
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
    
    public string GetTempVariableName()
    {
        return $"~temp{Variables.Count}";
    }

    public Variable SetVariable(Type type, string? name = null)
    {
        name ??= GetTempVariableName();
        
        if (Variables.TryGetValue(name, out var existingVar))
        {
            existingVar.Type = type;
            return existingVar;
        }
        else
        {
            var variable = new Variable
            {
                Name = name, 
                Type = type, 
                Address = GetNextStackAddress()
            };
            Variables[name] = variable;
            CurrentOffset -= OffsetSize.Bytes;
            return variable;
        }
    }

    public void AddVariable(string name, Type type, MemoryLocation address)
    {
        Variables.Add(name, new Variable
        {
            Name = name,
            Type = type,
            Address = address
        });
    }
    
    public Variable GetVariable(string name)
    {
        return Variables[name];
    }
    
    public Variable GetVariable(string listName, int index)
    {
        return Variables[GetListItemName(listName, index)];
    }

    public string GetListItemName(string listName, int index)
    {
        return $"{listName}{(index == 0 ? "" : "[" + index + "]")}";
    }
}