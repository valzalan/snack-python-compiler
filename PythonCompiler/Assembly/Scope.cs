namespace PythonCompiler.Assembly;

public class Scope
{
    private Dictionary<string, IntVariable> _localVariables = [];

    private int _tempVariableCount;
    
    public MemoryLocation SetVariable(string name, int value)
    {
        if (_localVariables.ContainsKey(name))
        {
            _localVariables[name].Value = value;
            return _localVariables[name].Location;
        }

        if (name == NextTempVariableName)
        {
            _tempVariableCount++;
        }
        
        var offset = CalculateNextOffset();
        var address = new MemoryLocation(Registers.FramePointer_RBP, offset);
        var variable = new IntVariable(name, value, address);
        _localVariables.Add(variable.Name, variable);
        return address;
    }

    public string NextTempVariableName => $"~temp{_tempVariableCount}";
    
    public IntVariable GetVariable(string name)
    {
        return _localVariables[name];
    }

    public int CalculateNextOffset()
    {
        var int32Size = 4;
        return (_localVariables.Count + 1) * int32Size * -1;
    }
}

public class IntVariable
{
    public IntVariable(string name, int value, MemoryLocation location)
    {
        Name = name;
        Value = value;
        Location = location;
    }

    public string Name;
    public int Value;
    public MemoryLocation Location;
}