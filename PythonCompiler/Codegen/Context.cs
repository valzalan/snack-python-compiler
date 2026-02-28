using PythonCompiler.Assembly;

namespace PythonCompiler.Codegen;

/// <summary>
/// Context used when generating assembly instructions from IR instructions. Tracks specific register usage and stack allocations.
/// </summary>

public class Context
{
    private int _generatedLocalLabelCounter;
    public string GetNewLocalLabelName()
    {
        return $".L{_generatedLocalLabelCounter++}";
    }

    public Label GetNewLocalLabel()
    {
        return new Label(GetNewLocalLabelName());
    }
}