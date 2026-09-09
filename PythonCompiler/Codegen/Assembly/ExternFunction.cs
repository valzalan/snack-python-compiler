namespace PythonCompiler.Codegen.Assembly;

public class ExternFunction
{
    // NOTE: argCount EXCLUDES vararg count param
    // NOTE: vararg count param is ALWAYS last positional arg
    public ExternFunction(string name, int argCount = 0, bool isVariadic = false)
    {
        Name = name;
        ArgCount = argCount;
        IsVariadic = isVariadic;
    }
    
    public string Name;
    public int ArgCount;
    public bool IsVariadic;
}