using PythonCompiler.Assembly;

namespace PythonCompiler.Codegen;

/// <summary>
/// Context used when generating assembly instructions from IR instructions. Tracks specific register usage and stack allocations.
/// </summary>

public class Context
{
    //TODO: Add StackFrame & StackSlot classes instead
    public int CurrentOffset { get; set; }
    public readonly int OffsetSize = (int) Size.Qword;

    public MemoryLocation AllocateOnStack()
    {
        CurrentOffset -= OffsetSize;
        return new MemoryLocation(Registers.RBP, CurrentOffset);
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
}