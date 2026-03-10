using System.Reflection;
using PythonCompiler.Ir;
using PythonCompiler.PythonAst;
using Attribute = System.Attribute;

namespace PythonCompiler.Assembly;

/// <summary>
/// Call representing an x86 instruction.
/// </summary>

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

// TODO: Check tests for sal and sar ops!
public class Instruction
{
    protected Instruction(AsmOp op)
    {
        Op = op;
    }
    
    protected Instruction(AsmOp op, IOperand operand)
    {
        Op = op;
        Operand1 = operand;
    }
    
    protected Instruction(AsmOp op, IOperand operand1, IOperand operand2)
    {
        Op = op;
        Operand1 = operand1;
        Operand2 = operand2;
    }

    protected Instruction(AsmOp op, IOperand operand1, int imm)
    {
        Op = op;
        Operand1 = operand1;
        Operand2 = new ImmOperand<int>(imm);
    }

    public Instruction(Label label)
    {
        Op = AsmOp.Label;
        Operand1 = label;
    }

    public AsmOp Op;

    private IOperand? _operand1;
    public virtual IOperand? Operand1
    {
        get => _operand1;
        set
        {
            var hasConstraint = HasAttribute<OperandConstraintAttribute>(nameof(Operand1));
            if (hasConstraint)
            {
                var attr = GetAttribute<OperandConstraintAttribute>(nameof(Operand1));
                if (value is VirtualRegister vreg) vreg.Size = (int) attr.SizeConstraint;
                if (value is Register reg) reg.SetAlias((int) attr.SizeConstraint);
            }

            _operand1 = value;
            UpdateDefsAndUses();
        }
    }

    private IOperand? _operand2;
    public virtual IOperand? Operand2
    {
        get => _operand2;
        set
        {
            var hasConstraint = HasAttribute<OperandConstraintAttribute>(nameof(Operand2));
            if (hasConstraint)
            {
                var attr = GetAttribute<OperandConstraintAttribute>(nameof(Operand2));
                if (value is VirtualRegister vreg) vreg.Size = (int) attr.SizeConstraint;
                if (value is Register reg) reg.SetAlias((int) attr.SizeConstraint);
            }

            _operand2 = value;
            UpdateDefsAndUses();
        }
    }

    private void UpdateDefsAndUses()
    {
        Defs.Clear();
        Uses.Clear();

        if (Operand1 is VirtualRegister vreg)
        {
            if (HasAttribute<DefinesAttribute>(nameof(Operand1)))
            {
                Defs.Add(vreg.Id);
            }

            if (HasAttribute<UsesAttribute>(nameof(Operand1)))
            {
                Uses.Add(vreg.Id);
            }
        }

        if (Operand2 is VirtualRegister vreg2)
        {
            if (HasAttribute<DefinesAttribute>(nameof(Operand2)))
            {
                Defs.Add(vreg2.Id);
            }

            if (HasAttribute<UsesAttribute>(nameof(Operand2)))
            {
                Uses.Add(vreg2.Id);
            }
        }
    }

    private bool HasAttribute<T>(string propertyName) where T : Attribute
    {
        return GetType().GetProperty(propertyName)!.IsDefined(typeof(T), true);
    }

    private T GetAttribute<T>(string propertyName) where T : Attribute
    {
        return GetType().GetProperty(propertyName)!.GetCustomAttribute<T>()!;
    }

    // Some instr. can have 3?
    // public IOperand Operand3;

    public HashSet<int> Defs = [];
    public HashSet<int> Uses = [];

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
                var size = Enum.GetName((Size) r1.Size)!.ToUpper();
                result += $" {size} {Operand1}, {Operand2}";
            }
            else if (Operand1 is MemoryLocation m && Operand2 is ImmOperand)
            {
                var size = Enum.GetName((Size) m.Size)!.ToUpper();
                result += $" {size} {Operand1}, {Operand2}";
            }
            else if (Operand1 is Register r2 && Operand2 is MemoryLocation)
            {
                var size = Enum.GetName((Size) r2.Size)!.ToUpper();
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
}

