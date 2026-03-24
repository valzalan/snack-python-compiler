using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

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

    //TODO: Maybe virtual registers should have AsmType on them instead?
    public VirtualRegister(PyType type)
    {
        Id = _virtualRegisterCount++;
        Type = type;
        if (Type == PyType.Float)
        {
            RegisterClass = RegisterClass.Xmm;
        }
        else
        {
            RegisterClass = RegisterClass.Gpr;
        }
        Name = $"v{Id}";
    }

    public readonly int Id;

    public PyType Type;
    public RegisterClass RegisterClass;
    public string Name { get; }
    public int Size { get; set; } = 8;
    // public Size Size { get; set; } = Size.Qword;

    //TODO: ??
    public bool IsSpillTemporary { get; set; }

    //TODO: Remove the toStrings!
    public override string ToString() => Name;

    public override int GetHashCode()
    {
        return Id;
    }
}