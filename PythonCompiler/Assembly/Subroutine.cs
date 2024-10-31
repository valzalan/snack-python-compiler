namespace PythonCompiler.Assembly;

public class Subroutine
{
    public Subroutine(string label, List<Instruction> instructions)
    {
        Label = label;
        Instructions = instructions;
    }

    public Subroutine(string label, List<Instruction> instructions, List<Subroutine> localSubroutines)
    {
        Label = label;
        Instructions = instructions;
        LocalSubroutines = localSubroutines;
    }

    public string Label;
    public List<Instruction> Instructions;
    public List<Subroutine> LocalSubroutines = [];

    //TODO: Nicer formatting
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