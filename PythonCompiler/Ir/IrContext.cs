namespace PythonCompiler.Ir;

public class IrContext
{
    private int _virtualRegisterCount;

    public VirtualRegister GetNewVirtualRegister(bool isFloat)
    {
        return new VirtualRegister(_virtualRegisterCount++, isFloat);
    }

    private Dictionary<string, IrVariable> _variableTable = [];

    public IrVariable GetVariable(string name)
    {
        return _variableTable[name];
    }

    public void AddVariable(string name, Type type)
    {
        if (!_variableTable.ContainsKey(name))
        {
            _variableTable.Add(name, new IrVariable{ Name = name, Type = type });
        }
        else
        {
            // NOTE: Override type if variable with same name is present
            _variableTable[name].Type = type;
        }
    }

    // private int _tempVarCount;
    // public string GetNewTempVarName() => $"temp{_tempVarCount++}";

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