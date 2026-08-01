namespace PythonCompiler.Parsing;

public class Node;

public class Module : Node
{
    public Module(string name, List<Node> body)
    {
        Name = name;
        Body = body;
    }

    public string Name;
    public List<Node> Body;
}