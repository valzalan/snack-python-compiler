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
    private Dictionary<string, List<MemoryLocation>> _lists = [];

    private int _tempVariableCount;

    //TODO: Better solution?
    //TODO: Handle case when more needed
    // true == free
    private Dictionary<Register, bool> _virtualRegisterDict = new();
    private Dictionary<Register, bool> _realRegisterDict = new()
    {
        { Registers.R12d, true },
        { Registers.R13d, true },
        { Registers.R14d, true },
        { Registers.R15d, true },
    };

    private Dictionary<Register, bool> _registerDict => _realRegisterDict;

    //TODO:
    public MemoryLocation AddListItemToStack(string name, int index)
    {
        if (_lists.ContainsKey(name) && _lists[name].Count > index)
        {
            return _lists[name][index];
        }
        else if (_lists.ContainsKey(name) && index == _lists[name].Count)
        {
            var addr = GetNextStackAddress();
            _currentOffset++;
            _lists[name].Add(addr);
            return addr;
        }
        else
        {
            var addr = GetNextStackAddress();
            _currentOffset++;
            _lists.Add(name, [addr]);
            return addr;
        }
    }
    
    //TODO: Rename
    public MemoryLocation PushToStack(string name)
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
        _currentOffset++;
        return address;
    }

    public string NextTempVariableName => $"~temp{_tempVariableCount}";
    
    public MemoryLocation GetVariableAddress(string name)
    {
        return _localVariables[name];
    }

    public MemoryLocation GetListItemAddress(string name, int index)
    {
        return _lists[name][index];
    }

    private int _currentOffset = 0;

    public int CalculateNextOffset()
    {
        var int32Size = 4;
        return (_currentOffset + 1) * int32Size * -1;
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
}