namespace python_compiler_dotnet;

public class Module : Node
{
    public List<Expr> Expressions { get; set; } = [];
}