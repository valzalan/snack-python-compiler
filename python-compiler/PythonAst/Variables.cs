using Python.Runtime;

namespace python_compiler_dotnet;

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