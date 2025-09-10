using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

public class IrContext
{
    private int _virtualRegisterCount;
    
    public VirtualRegister GetNewVirtualRegister(bool isFloat)
    {
        return new VirtualRegister(RegisterType.General, _virtualRegisterCount++, isFloat);
    }

    private Dictionary<string, IrVariable> _variableTable = [];
    
    public int CurrentOffset { get; set; }
    
    //TODO: Remove?
    public readonly Instructions.Size OffsetSize = Instructions.Sizes.QWord;

    public IrVariable GetVariable(string name)
    {
        return _variableTable[name];
    }

    public IrVariable AddVariable(string name, PyType type)
    {
        if (!_variableTable.TryGetValue(name, out var existing))
        {
            var variable = new IrVariable { Name = name, Type = type };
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

    public LabelOperand GetNewLocalLabel()
    {
        return new LabelOperand(GetNewLocalLabelName());
    }
    
    // private int _tempVarCount;
    // public string GetNewTempVarName() => $"temp{_tempVarCount++}";
    
    
    public LabelOperand CurrentLoopEndLabel;
    public LabelOperand CurrentNextLoopLabel;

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