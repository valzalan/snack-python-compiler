using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

/// <summary>
/// Class representing a Virtual Register. Also used as an operand in IR instructions.
/// </summary>

// public enum RegisterType
// {
//     General,
//     Argument,
//     Return,
//     // RBP
//     FramePointer,
//     // RSP
//     StackPointer
// }

//TODO: Maybe virtual registers should not have a distinction between float and int?
// I mean they kinda must have in some way, unless type info is in ir, then we can use that
public class VirtualRegister : IOperand
{
    public VirtualRegister(int id, bool isFloat)
    {
        IsFloat = isFloat;
        Id = id;
        Name = isFloat ? $"fv{id}" : $"v{id}";
    }

    public readonly int Id;
    public bool IsFloat;
    public readonly string Name;

    //TODO: Remove the toStrings!
    public override string ToString() => Name;
}