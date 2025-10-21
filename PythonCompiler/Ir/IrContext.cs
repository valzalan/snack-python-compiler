using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

/// <summary>
/// Context used when generating IR instructions.
/// Holds a dictionary of variables, tracks stack offsets, labels used for break and continue statements,
/// virtual register and local label counts. (Although tracking offsets shouldn't be a responsibility here?)
/// </summary>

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