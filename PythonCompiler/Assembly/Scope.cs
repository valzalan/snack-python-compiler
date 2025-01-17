using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public class Variable
{
    public Variable(string name)
    {
        Name = name;
    }
    
    public Variable(string name, Type type)
    {
        Name = name;
        Type = type;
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
    //TODO: Handle cases when more needed
    private Dictionary<Register, bool> _realRegisterDict = new()
    {
        { Registers.R12d, true },
        { Registers.R13d, true },
        { Registers.R14d, true },
        { Registers.R15d, true },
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

    public MemoryLocation GetNextStackAddress()
    {
        var offset = CalculateNextOffset();
        return new MemoryLocation(Registers.FramePointer_RBP, offset);
    }
    
    public int CalculateNextOffset()
    {
        var int32Size = 4;
        return (_currentOffset + 1) * int32Size * -1;
    }
    
    public string GetTempVariableName()
    {
        return $"~temp{_variables.Count}";
    }
    
    public Variable AddNewVariable(Type type, string? name = null)
    {
        name ??= GetTempVariableName();
        
        var variable = new Variable(name, type)
        {
            Address = GetNextStackAddress(),
        };

        _variables[name] = variable;
        _currentOffset++;
        return variable;
    }
    
    public Variable GetVariable(string name)
    {
        return _variables[name];
    }
   
    //TODO: Overwrites?
    public Variable AddNewListItem(int index, Type type, string? name = null)
    {
        if (_variables.TryGetValue(name, out var found) && found is ListVariable listVar)
        {
            //TODO: Problems when list items are not consecutive?
            if (listVar.Items.Count == index)
            {
                var newItem = new Variable(name)
                {
                    Address = GetNextStackAddress(),
                    Type = type
                };
        
                listVar.Items.Add(newItem);
                _currentOffset++;
                return newItem;
            }
            else
            {
                throw new ArgumentException();
            }
        }
        else if(index == 0)
        {
            var listVariable = new ListVariable(name);
            var firstItem = new Variable(name, type)
            {
                Address = GetNextStackAddress(),
            };
        
            listVariable.Items.Add(firstItem);
            _variables.Add(name, listVariable);
            _currentOffset++;
            return firstItem;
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

    //TODO: ?
    public bool ListItemExists(string name, int index)
    {
        if (_variables.TryGetValue(name, out var found) && found is ListVariable listVar)
        {
            return listVar.Items.Count > index;
        }
        return false;
    }

    //TODO: ?
    public bool VariableExists(string name)
    {
        return _variables.ContainsKey(name);
    }
}