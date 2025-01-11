namespace PythonCompiler.Assembly;

public abstract class SourceLine
{
}

public class Label : SourceLine
{
    public Label(string name)
    {
        Name = name;
    }

    public string Name;
    // public List<string> LocalLabels = [];

    public override string ToString()
    {
        return $"{Name}:\n";
    }
}

public class LocalLabel : SourceLine
{
    public LocalLabel(string name)
    {
        Name = name.StartsWith('.') ? name : $".{name}";
    }

    public string Name;

    public override string ToString()
    {
        return $"{Name}:\n";
    }
}

public abstract class Instruction : SourceLine
{
    public abstract string OpCode { get; }
    public override string ToString() => $"    {OpCode}\n";
}

public abstract class SingleOperandInstruction : Instruction
{
    protected SingleOperandInstruction(Operand operand)
    {
        Operand = operand;
    }
    
    public Operand Operand { get; set; }
    
    public override string ToString() => $"    {OpCode} {Operand}\n";
}

public abstract class DoubleOperandInstruction : Instruction
{
    public DoubleOperandInstruction(LocationOperand destination, Operand source)
    {
        Destination = destination;
        Source = source;
    }

    public LocationOperand Destination;
    public Operand Source;
    
    //TODO:
    public Instructions.Size OperandSize = Instructions.Size.DWord;
    
    public override string ToString()
    {
        //TODO: Check definitive rules (again)
        if (Destination is MemoryOperand && Source is ImmediateOperand)
        {
            return $"    {OpCode} {Enum.GetName(OperandSize).ToUpper()} {Destination}, {Source}\n";
        }
        return $"    {OpCode} {Destination}, {Source}\n";
    }
}