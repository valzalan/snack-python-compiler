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
public class VirtualRegister : IRegister
{
    //TODO: Okay for the time being, but maybe shouldn't be global, but function local?
    private static int _virtualRegisterCount;

    public VirtualRegister(bool isFloat = false)
    {
        Id = _virtualRegisterCount++;
        IsFloat = isFloat;
        Name = $"v{Id}";
    }

    public readonly int Id;
    //TODO: Use RegisterClass?
    public bool IsFloat;
    public string Name { get; }

    //TODO: Remove the toStrings!
    public override string ToString() => Name;
}