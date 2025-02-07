namespace PythonCompiler.Assembly;

public class Label
{
    public Label(string name)
    {
        Name = name;
    }

    public string Name;

    public override string ToString()
    {
        return $"{Name}:\n";
    }
}

public abstract class Instruction
{
    protected Instruction()
    {
        Line = $"    {OpCode}\n";
    }

    public abstract string OpCode { get; }
    public string Line { get; set; }

    public override string ToString() => Line;
}

public abstract class SingleOperandInstruction : Instruction
{
    protected SingleOperandInstruction(Label operand)
    {
        Line = $"    {OpCode} {operand.Name}\n";
    }
    
    protected SingleOperandInstruction(Register operand)
    {
        Line = $"    {OpCode} {operand}\n";
    }
    
    protected SingleOperandInstruction(int imm)
    {
        Line = $"    {OpCode} {imm}\n";
    }

    protected SingleOperandInstruction(MemoryLocation address)
    {
        Line = $"    {OpCode} {address}\n";
    }
}

public abstract class DoubleOperandInstruction : Instruction
{
    public DoubleOperandInstruction(MemoryLocation destination, Register source)
    {
        var sizeStr = Instructions.Sizes.QWord;
        Line = $"    {OpCode} {sizeStr} {destination}, {source}\n";
    }
    
    public DoubleOperandInstruction(MemoryLocation destination, int imm)
    {
        var sizeStr = Instructions.Sizes.QWord;
        Line = $"    {OpCode} {sizeStr} {destination}, {imm}\n";
    }
    
    public DoubleOperandInstruction(Register destination, MemoryLocation source)
    {
        var sizeStr = destination.Size;
        Line = $"    {OpCode} {destination}, {sizeStr} {source}\n";
    }
    
    public DoubleOperandInstruction(Register destination, Register source)
    {
        Line = $"    {OpCode} {destination}, {source}\n";
    }
    
    public DoubleOperandInstruction(Register destination, int imm)
    {
        Line = $"    {OpCode} {destination}, {imm}\n";
    }
}