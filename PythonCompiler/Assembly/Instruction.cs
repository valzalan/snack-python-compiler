namespace PythonCompiler.Assembly;

/// <summary>
/// Call representing an x86 instruction.
/// </summary>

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

    public Instruction(AsmOp op, IOperand operand1, int imm)
    {
        Op = op;
        Operand1 = operand1;
        Operand2 = new ImmOperand<int>(imm);
    }

    //TODO: In case of too much foot shooting, use this template and make constructors private, Enum based emit would still be possible with a switch in emit method
    // public static Instruction Mov(Register reg1, Register reg2) => new(AsmOp.Mov, reg1, reg2);

    public string ToLineString()
    {
        if (Op is AsmOp.Label)
        {
            var label = Operand1 as Label;
            return $"{label.Name}:";
        }

        var result = $"{Enum.GetName(Op).ToLower()}";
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

        return result;
    }
}