namespace PythonCompiler.Lexing;

public class Token
{
    public Token(TokenType type, string value, int line, int column)
    {
        Type = type;
        Value = value;
        Line = line;
        Column = column;
    }

    public TokenType Type { get; }
    public string Value { get; }
    public int Line { get; }
    public int Column { get; }
}