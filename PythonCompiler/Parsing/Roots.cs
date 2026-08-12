namespace PythonCompiler.Parsing;

public class Node;

public class AstModule : Node
{
    public AstModule(string name, List<Node> body)
    {
        Name = name;
        Body = body;
    }

    public string Name;
    public List<Node> Body;
}