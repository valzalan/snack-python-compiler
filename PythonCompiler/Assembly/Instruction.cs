using System.Reflection;
using PythonCompiler.Ir;
using PythonCompiler.PythonAst;
using Attribute = System.Attribute;

namespace PythonCompiler.Assembly;

/// <summary>
/// Call representing an x86 instruction.
/// </summary>

public class OperandConstraintAttribute : Attribute
{
    public OperandConstraintAttribute(Size size)
    {
        SizeConstraint = size;
    }

    public Size SizeConstraint { get; }
}

// TODO: Check tests for sal and sar ops!
public class Instruction
{
    public Instruction(AsmOp op)
    {
        Op = op;
    }
    
    public Instruction(AsmOp op, IOperand operand)
    {
        Op = op;
        var size = GetOperand1Constraint();
        if (size != null) ApplySizeConstraint(operand, size.Value);
        Operand1 = operand;
    }
    
    public Instruction(AsmOp op, IOperand operand1, IOperand operand2)
    {
        Op = op;

        var size1 = GetOperand1Constraint();
        if(size1 != null) ApplySizeConstraint(operand1, size1.Value);
        Operand1 = operand1;

        var size2 = GetOperand2Constraint();
        if(size2 != null) ApplySizeConstraint(operand2, size2.Value);
        Operand2 = operand2;
    }

    public Instruction(AsmOp op, IOperand operand1, int imm)
    {
        Op = op;

        var size1 = GetOperand1Constraint();
        if(size1 != null) ApplySizeConstraint(operand1, size1.Value);
        Operand1 = operand1;

        Operand2 = new ImmOperand<int>(imm);
    }

    public AsmOp Op;
    public virtual IOperand? Operand1 { get; set; }
    public virtual IOperand? Operand2 { get; set; }

    // Some instr. can have 3?
    // public IOperand Operand3;

    public HashSet<int> Defs = [];
    public HashSet<int> Uses = [];

    private void ApplySizeConstraint(IOperand operand, Size size)
    {
        if (operand is Register reg)
        {
            reg.SetAlias(size);
        }

        if (operand is VirtualRegister vreg)
        {
            vreg.Size = size;
        }
    }

    public string ToLineString()
    {
        if (Op is AsmOp.Label)
        {
            var label = Operand1 as Label;
            return $"{label.Name}:";
        }

        var result = $"{Op.ToString().ToLower()}";
        if (Operand2 == null)
        {
            result += $" {Operand1}";
        }
        else
        {
            if (Operand1 is MemoryLocation && Operand2 is Register r1)
            {
                var size = r1.Size.ToString().ToUpper();
                result += $" {size} {Operand1}, {Operand2}";
            }
            else if (Operand1 is MemoryLocation m && Operand2 is ImmOperand)
            {
                var size = m.Size.ToString().ToUpper();
                result += $" {size} {Operand1}, {Operand2}";
            }
            else if (Operand1 is Register r2 && Operand2 is MemoryLocation)
            {
                var size = r2.Size.ToString().ToUpper();
                result += $" {Operand1}, {size} {Operand2}";
            }
            else
            {
                result += $" {Operand1}, {Operand2}";
            }
        }

        return result;
    }

    //TODO: Temporary helper method, remove later
    public List<VirtualRegister> GetVirtualRegisters()
    {
        var result = new List<VirtualRegister>();
        if(Operand1 is VirtualRegister v1) result.Add(v1);
        if(Operand2 is VirtualRegister v2) result.Add(v2);
        return result;
    }

    public Size? GetOperand1Constraint()
    {
        var attr = GetType().GetProperty(nameof(Operand1)).GetCustomAttribute<OperandConstraintAttribute>();
        return attr?.SizeConstraint;
    }

    public Size? GetOperand2Constraint()
    {
        var attr = GetType().GetProperty(nameof(Operand2)).GetCustomAttribute<OperandConstraintAttribute>();
        return attr?.SizeConstraint;
    }

    public void AddDef(IOperand op)
    {
        if (op is VirtualRegister v) Defs.Add(v.Id);
    }

    public void AddUse(IOperand op)
    {
        if (op is VirtualRegister v) Uses.Add(v.Id);
    }
}

// NOTE: Conditions are the same for every "cc" instruction (eg.: jmpcc, setcc, movcc, etc.)
// Always tied to the status flags
public enum Condition
{
    // (CF=0 and ZF=0)
    Above,
    // (CF=0)
    AboveOrEqual,
    // (CF=1)
    Below,
    // (CF=1 or ZF=1)
    BelowOrEqual,
    // (CF=1)
    Carry,
    // (ZF=1)
    Equal,
    // (ZF=0 and SF=OF)
    Greater,
    // (SF=OF)
    GreaterOrEqual,
    // (SF≠OF)
    Less,
    // (ZF=1 or SF≠OF)
    LessOrEqual,
    // (CF=1 or ZF=1)
    NotAbove,
    // (CF=1)
    NotAboveOrEqual,
    // (CF=0)
    NotBelow,
    // (CF=0 and ZF=0)
    NotBelowOrEqual,
    // (CF=0)
    NotCarry,
    // (ZF=0)
    NotEqual,
    // (ZF=1 or SF≠OF)
    NotGreater,
    // (SF≠OF)
    NotGreaterOrEqual,
    // (SF=OF)
    NotLess,
    // (ZF=0 and SF=OF)
    NotLessOrEqual,
    // (OF=0)
    NotOverflow,
    // (PF=0)
    NotParity,
    // (SF=0)
    NotSign,
    // (ZF=0)
    NotZero,
    // (OF=1)
    Overflow,
    // (PF=1)
    Parity,
    // (PF=1)
    ParityEven,
    // (PF=0)
    ParityOdd,
    // (SF=1)
    Sign,
    // (ZF=1)
    Zero
}

