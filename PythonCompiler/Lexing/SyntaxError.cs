namespace PythonCompiler.Lexing;

public class SyntaxError : Exception
{
    public SyntaxError(string? message) : base(message)
    {
    }

    public override string ToString()
    {
        return "Syntax error: " + base.ToString();
    }
}