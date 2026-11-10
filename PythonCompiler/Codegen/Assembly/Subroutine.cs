namespace PythonCompiler.Codegen.Assembly;

// TODO: Maybe rename to AsmFunction?
public class Subroutine
{
    public Subroutine(string name, List<Instruction> instructions, StackFrame stackFrame, bool isMain = false)
        : this(new Label(name), instructions, stackFrame, isMain)
    {
    }

    public Subroutine(Label label, List<Instruction> instructions, StackFrame stackFrame, bool isMain = false)
    {
        Label = label;
        _stackFrame = stackFrame;
        Instructions = instructions;
        IsMain = isMain;
    }
    
    public void BuildStackFrame()
    {
        _stackFrame.CalculateOffsets();

        var newInstructions = new List<Instruction>();
        newInstructions.AddRange(CreatePrologue());
        newInstructions.AddRange(Instructions);
        newInstructions.AddRange(CreateEpilogue());

        Instructions = newInstructions;
    }

    public Label Label;
    public List<Instruction> Instructions;
    public bool IsMain;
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