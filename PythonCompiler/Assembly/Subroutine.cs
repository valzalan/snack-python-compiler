namespace PythonCompiler.Assembly;

public class Subroutine
{
    public Subroutine(string label, List<Instruction> instructions)
    {
        Label = label;
        Instructions = instructions;
    }

    public string Label;
    public List<Instruction> Instructions;

    public override string ToString()
    {
        var result = $"{Label}:";
        foreach (var instr in Instructions)
        {
            result += $"    {instr}";
        }
        return result;
    }
}