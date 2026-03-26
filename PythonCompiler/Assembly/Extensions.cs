namespace PythonCompiler.Assembly;

public static class Extensions
{
    public static Register AsAlias(this Register reg, Size size)
    {
        reg.SetAlias((int) size);
        return reg;
    }
}