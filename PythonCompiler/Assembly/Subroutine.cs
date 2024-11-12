namespace PythonCompiler.Assembly;

public class Subroutine
{
    public Subroutine(string label, InstructionBuilder builder)
    {
        Label = label;
        Instructions = builder.Instructions;
        LabelIndexes = builder.LabelIndexes;
    }

    public string Label;
    public List<Instruction> Instructions;
    public Dictionary<int, List<string>> LabelIndexes;

    //TODO: Nicer formatting
    public override string ToString()
    {
        var result = $"{Label}:\n";
        for (var i = 0; i < Instructions.Count; i++)
        {
            if (LabelIndexes.TryGetValue(i, out var labelList))
            {
                foreach (var label in labelList)
                {
                    result += $"{label}:\n";
                }
            }
            result += Instructions[i].ToString();
        }
        return result;
    }
}