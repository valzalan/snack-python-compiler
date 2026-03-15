using PythonCompiler.Codegen;

namespace PythonCompiler.Assembly;

public class Subroutine
{
    public Subroutine(string name, List<Instruction> instructions, StackFrame stackFrame)
    {
        Label = new Label(name);
        _stackFrame = stackFrame;

        _stackFrame.CalculateOffsets();

        Instructions.AddRange(CreatePrologue());
        Instructions.AddRange(instructions);
        Instructions.AddRange(CreateEpilogue());
    }

    public Label Label;
    public List<Instruction> Instructions = [];
    private StackFrame _stackFrame;

    //TODO: This should be done in codegen instead?
    private List<Instruction> CreatePrologue()
    {
        var result = new List<Instruction>();
        result.Add(new Push(Registers.RBP));
        result.Add(new Mov(Registers.RBP, Registers.RSP));

        foreach (var reg in _stackFrame.GetUsedCalleeSaveRegisters())
        {
            result.Add(new Push(reg));
        }

        result.Add(new Sub(Registers.RSP, _stackFrame.GetFrameSize()));
        return result;
    }

    private List<Instruction> CreateEpilogue()
    {
        var result = new List<Instruction>();
        if (_stackFrame.HasUsedCalleeSaveRegisters())
        {
            result.Add(new Add(Registers.RSP, _stackFrame.GetFrameSize()));
        }
        else
        {
            result.Add(new Mov(Registers.RSP, Registers.RBP));
        }

        var regs = _stackFrame.GetUsedCalleeSaveRegisters();
        for (var i = regs.Count - 1; i >= 0; i--)
        {
            var reg = regs[i];
            result.Add(new Pop(reg));
        }

        result.Add(new Pop(Registers.RBP));
        result.Add(new Ret());
        return result;
    }

    //TODO: Rename ToOutputString, Serialize?
    public string ToAsmString()
    {
        var result = $"{Label}:\n";
        foreach (var instr in Instructions)
        {
            if (instr.Op is AsmOp.Label)
            {
                result += $"{instr.ToLineString()}\n";
            }
            else
            {
                result += $"    {instr.ToLineString()}\n";
            }
        }
        return result;
    }
}