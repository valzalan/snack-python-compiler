namespace PythonCompiler.Assembly;

public class Subroutine
{
    public Subroutine(string label, List<Instruction>? instructions = null, List<Subroutine>? localSubroutines = null)
    {
        Label = label;
        Instructions = instructions ?? [];
        LocalSubroutines = localSubroutines ?? [];
    }

    public string Label;
    public List<Instruction> Instructions;
    public List<Subroutine> LocalSubroutines;

    //TODO: Nicer formatting
    public override string ToString()
    {
        var result = $"{Label}:\n";
        foreach (var instr in Instructions)
        {
            result += $"{instr}";
        }
        foreach (var subroutine in LocalSubroutines)
        {
            result += subroutine.ToString();
        }
        return result;
    }
}