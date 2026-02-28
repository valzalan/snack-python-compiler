using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

/// <summary>
/// Context used when generating IR instructions.
/// Holds a dictionary of variables and target blocks for break and continue statements.
/// </summary>

public class IrContext
{
    private Dictionary<string, Variable> _variables = [];

    public Variable GetVariable(string name)
    {
        return _variables[name];
    }

    public Variable AddVariable(string name, PyType type)
    {
        if (!_variables.TryGetValue(name, out var existing))
        {
            var variable = new Variable { Name = name, Type = type };
            _variables.Add(name, variable);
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

    public BasicBlock CurrentLoopEndBlock;
    public BasicBlock CurrentNextLoopBlock;

    public void PrintStatus()
    {
        Console.WriteLine("IRContext status:");
        foreach (var pair in _variables)
        {
            Console.WriteLine(pair.Value);
        }
        Console.WriteLine("----------");
    }
}