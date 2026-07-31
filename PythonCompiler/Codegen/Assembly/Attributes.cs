namespace PythonCompiler.Codegen.Assembly;

[AttributeUsage(AttributeTargets.Property)]
public class SizeConstraintAttribute : Attribute
{
    public SizeConstraintAttribute(Size size)
    {
        Value = size;
    }

    public Size Value { get; }
}

[AttributeUsage(AttributeTargets.Property)]
public class DefinesAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Property)]
public class UsesAttribute : Attribute
{
}