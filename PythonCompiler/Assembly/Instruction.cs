namespace PythonCompiler.Assembly;

// TODO: Check tests for sal and sar ops!
public class Instruction
{
    public AsmOp Op;
    public IOperand? Operand1;
    public IOperand? Operand2;
    // Some instr. can have 3?
    // public IOperand Operand3;
    
    public Instruction(AsmOp op)
    {
        Op = op;
    }
    
    public Instruction(AsmOp op, IOperand operand)
    {
        Op = op;
        Operand1 = operand;
    }
    
    public Instruction(AsmOp op, IOperand operand1, IOperand operand2)
    {
        Op = op;
        Operand1 = operand1;
        Operand2 = operand2;
    }

    //TODO: In case of too much foot shooting, use this template and make constructors private, Enum based emit would still be possible with a switch in emit method
    // public static Instruction Mov(Register reg1, Register reg2) => new(AsmOp.Mov, reg1, reg2);

    //TODO: dont use tostring?
    public override string ToString()
    {
        var result = $"    {Enum.GetName(Op).ToLower()}";
        if (Operand2 == null)
        {
            result += $" {Operand1}";
        }
        else
        {
            if (Operand1 is MemoryLocation && Operand2 is Register r1)
            {
                result += $" {r1.Size} {Operand1}, {Operand2}";
            }
            else if (Operand1 is MemoryLocation m && Operand2 is ImmOperand)
            {
                result += $" {m.Size} {Operand1}, {Operand2}";
            }
            else if (Operand1 is Register r2 && Operand2 is MemoryLocation)
            {
                result += $" {Operand1}, {r2.Size} {Operand2}";
            }
            else
            {
                result += $" {Operand1}, {Operand2}";
            }
        }
        
        result += "\n";
        return result;
    }
}

// Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
public class Size
{
    public Size(string name, int bytes)
    {
        Name = name;
        Bytes = bytes;
    }

    public string Name;
    public int Bytes;

    public override string ToString() => Name;
}

public static class Sizes
{
    public static Size Byte = new("BYTE", 1);
    public static Size Word = new("WORD", 2);
    public static Size DWord = new("DWORD", 4);
    public static Size QWord = new("QWORD", 8);
}