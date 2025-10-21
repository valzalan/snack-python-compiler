namespace PythonCompiler.Assembly;

public class Subroutine
{ 
    public Subroutine(Label label, List<string> lines)
    {
        Label = label;
        Lines = lines;
    }

    public Label Label;
    public List<string> Lines;

    public override string ToString()
    {
        var result = $"{Label}:\n";
        foreach (var line in Lines)
        {
            result += line;
        }
        return result;
    }
}