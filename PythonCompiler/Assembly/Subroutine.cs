namespace PythonCompiler.Assembly;

public class Subroutine
{
    public Subroutine(Label label, List<Instruction> instructions)
    {
        Label = label;
        Instructions = instructions;
    }

    public Subroutine(string name, List<Instruction> instructions)
    {
        Label = new Label(name);
        Instructions = instructions;
    }

    public Label Label;
    public List<Instruction> Instructions;

    public void SetupStackFrame(int frameSize)
    {
        // On x86-64 system V the stack is aligned to 8 bytes on every function entry.
        var alignment = 8;

        // Prologue
        Instructions.Insert(0, new Instruction(AsmOp.Push, Registers.RBP));
        alignment += 8;
        Instructions.Insert(1, new Instruction(AsmOp.Mov, Registers.RBP, Registers.RSP));
        alignment += frameSize;
        // Align to 16 byte boundary
        if (alignment % 16 == 8) frameSize += 8;
        Instructions.Insert(2, new Instruction(AsmOp.Sub, Registers.RSP, frameSize));

        // Epilogue
        var index = Instructions.Count - 1;
        Instructions.Insert(index, new Instruction(AsmOp.Mov, Registers.RSP, Registers.RBP));
        // Emit(AsmOp.Mov, Registers.RSP, Registers.RBP);
        Instructions.Insert(index + 1, new Instruction(AsmOp.Pop, Registers.RBP));
        // Emit(AsmOp.Pop, Registers.RBP);
        // TODO: Ret shouldn't be added here?
        // Emit(AsmOp.Ret);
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