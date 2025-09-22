using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

public class Variable : IIrOperand
{
    public string Name;
    public PyType Type { get; set; }
    
    public List<PyType> ItemTypes = [];

    public override string ToString()
    {
        var result = $"{Name} ({Enum.GetName(Type)})";
        
        if (Type == PyType.List)
        {
            var itemTypeStr = "[";
            for (var i = 1; i < ItemTypes.Count; i++)
            {
                var type = ItemTypes[i];
                itemTypeStr += $"{type}";
                if (i != ItemTypes.Count - 1) itemTypeStr += ", ";
            }
            itemTypeStr += "]";
            result += $", {itemTypeStr}";
        }

        return result;
    }
}

public class IrContext
{
    private int _virtualRegisterCount;
    
    public VirtualRegister GetNewVirtualRegister(bool isFloat)
    {
        return new VirtualRegister(RegisterType.General, _virtualRegisterCount++, isFloat);
    }

    private Dictionary<string, Variable> _variableTable = [];
    
    public int CurrentOffset { get; set; }
    
    //TODO: Remove?
    public readonly Size OffsetSize = Sizes.QWord;

    public Variable GetVariable(string name)
    {
        return _variableTable[name];
    }

    public Variable AddVariable(string name, PyType type)
    {
        if (!_variableTable.TryGetValue(name, out var existing))
        {
            var variable = new Variable { Name = name, Type = type };
            _variableTable.Add(name, variable);
            CurrentOffset -= OffsetSize.Bytes;
            return variable;
        }
        else
        {
            // TODO: AddVariable name is a bit confusing for this side effect
            // NOTE: Override type if variable with same name is present
            existing.Type = type;
            return existing;
        }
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
    
    // private int _tempVarCount;
    // public string GetNewTempVarName() => $"temp{_tempVarCount++}";
    
    
    public Label CurrentLoopEndLabel;
    public Label CurrentNextLoopLabel;

    public void PrintStatus()
    {
        Console.WriteLine("IRContext status:");
        foreach (var pair in _variableTable)
        {
            Console.WriteLine(pair.Value);
        }
        Console.WriteLine("----------");
    }
}