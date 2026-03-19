namespace PythonCompiler.Assembly;

[AttributeUsage(AttributeTargets.Property)]
public class OperandConstraintAttribute : Attribute
{
    public OperandConstraintAttribute(Size size)
    {
        SizeConstraint = size;
    }

    public Size SizeConstraint { get; }
}

[AttributeUsage(AttributeTargets.Property)]
public class DefinesAttribute : Attribute
{
}

[AttributeUsage(AttributeTargets.Property)]
public class UsesAttribute : Attribute
{
}