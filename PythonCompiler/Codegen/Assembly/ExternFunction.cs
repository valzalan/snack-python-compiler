namespace PythonCompiler.Codegen.Assembly;

public class ExternFunction
{
    // NOTE: argCount EXCLUDES vararg count param
    // NOTE: vararg count param is ALWAYS last positional arg
    public ExternFunction(Label label, int argCount = 0, bool isVariadic = false)
    {
        Label = label;
        ArgCount = argCount;
        IsVariadic = isVariadic;
    }

    public ExternFunction(string name, int argCount = 0, bool isVariadic = false) : this(new Label(name), argCount, isVariadic)
    {
    }

    public Label Label;
    public int ArgCount;
    public bool IsVariadic;
}