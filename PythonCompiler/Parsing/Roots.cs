namespace PythonCompiler.Parsing;

public class Node;

//TODO: We might not even need this actually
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