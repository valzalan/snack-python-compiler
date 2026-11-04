using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Ir;

/// <summary>
/// Context used when generating IR instructions.
/// Holds target blocks for break and continue statements.
/// </summary>

public class IrContext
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

    public BasicBlock LoopEndBlock;
    public BasicBlock NextLoopBlock;

    public IRegister CurrentClass;
}