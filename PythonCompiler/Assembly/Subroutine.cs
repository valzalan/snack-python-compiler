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