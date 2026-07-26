namespace PythonCompiler.Parsing;

public class Node;

public class Module
{
    public Module(string name, List<Statement> body)
    {
        Name = name;
        Body = body;
    }

    public string Name;
    public List<Statement> Body;
}