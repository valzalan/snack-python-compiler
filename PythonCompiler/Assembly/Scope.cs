using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public class Variable
{
    public Variable()
    {
    }
    
    public Variable(string name)
    {
        Name = name;
    }
    
    public Variable(string name, Type type)
    {
        Name = name;
        Type = type;
    }
    
    public Variable(string name, Type type, MemoryLocation address)
    {
        Name = name;
        Type = type;
        Address = address;
    }

    public string Name;
    public virtual MemoryLocation Address { get; set; }
    public Type Type;
}

// e.g. Type: string, List<int> .. etc.?
public class ListVariable : Variable
{
    public ListVariable(string name) : base(name, typeof(List))
    {
    }
    
    public ListVariable(string name, Type type) : base(name, type)
    {
    }
    
    public List<Variable> Items = [];
    
    //TODO: Problems when list items are not consecutive?
    public override MemoryLocation Address
    {
        get => Items[0].Address;
        set => Items[0].Address = value;
    }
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
        { Registers.R12, true },
        { Registers.R13, true },
        { Registers.R14, true },
        { Registers.R15, true },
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
    
    private Dictionary<string, Variable> _variables = [];
    
    private int _currentOffset = 0;
    private Instructions.Size _offsetSize = Instructions.Sizes.QWord;

    public MemoryLocation GetNextStackAddress()
    {
        var offset = CalculateNextOffset();
        return new MemoryLocation(Registers.FramePointer_RBP, offset);
    }
    
    public int CalculateNextOffset()
    {
        return _currentOffset - _offsetSize.Bytes;
    }
    
    public string GetTempVariableName()
    {
        return $"~temp{_variables.Count}";
    }
    
    public Variable AddNewVariable(Type type, string? name = null)
    {
        name ??= GetTempVariableName();
        var variable = new Variable(name, type, GetNextStackAddress());
        _variables[name] = variable;
        _currentOffset -= _offsetSize.Bytes;
        return variable;
    }

    public void AddVariable(Variable variable)
    {
        _variables.Add(variable.Name, variable);
    }
    
    public Variable GetVariable(string name)
    {
        return _variables[name];
    }
    
    public Variable GetVariable(MemoryLocation address)
    {
        foreach (var variable in _variables.Values)
        {
            if (variable is ListVariable listVar)
            {
                foreach (var item in listVar.Items)
                {
                    if (item.Address.Equals(address)) return item;
                }
            }
            else
            {
                if (variable.Address.Equals(address)) return variable;
            }
        }
        throw new ArgumentException();
    }

    public ListVariable AddNewList(List<Variable> items, string? name = null)
    {
        name ??= GetTempVariableName();
        var listVariable = new ListVariable(name);
        foreach (var item in items)
        {
            if (item.Type != typeof(string))
            {
                item.Address = GetNextStackAddress();
                _currentOffset -= _offsetSize.Bytes;
            }
        }
        listVariable.Items = items;
        _variables.Add(name, listVariable);
        return listVariable;
    }
    
    public Variable AddNewListItem(int index, Type type, string name)
    {
        if (_variables.TryGetValue(name, out var found) && found is ListVariable listVar)
        {
            //TODO: Problems when list items are not consecutive?
            if (listVar.Items.Count == index)
            {
                var newItem = new Variable
                {
                    Type = type,
                    Address = GetNextStackAddress()
                };
                listVar.Items.Add(newItem);
                _currentOffset -= _offsetSize.Bytes;
                return newItem;
            }
            else
            {
                var newItem = new Variable
                {
                    Type = type,
                    Address = listVar.Items[index].Address
                };
                listVar.Items[index] = newItem;
                return newItem;
            }
        }

        throw new NotImplementedException();
    }

    public Variable GetListItem(string name, int index)
    {
        if(_variables.TryGetValue(name, out var found) && found is ListVariable listVar)
        {
            return listVar.Items[index];
        }

        throw new NotImplementedException();
    }

    public bool VariableExists(string name)
    {
        return _variables.ContainsKey(name);
    }
}