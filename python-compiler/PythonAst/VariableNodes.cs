namespace python_compiler_dotnet;

public class Name : Node
{
}

public class Load : Node
{
}

public class Store : Node
{
}

public class Del : Node
{
}

public class Starred : Node
{
}

//TODO:
public class Variable
{
    public Variable(string name, object constant)
    {
        Name = name;
        Constant = constant;
    }
    
    public string Name { get; set; }
    public object Constant { get; set; }
}