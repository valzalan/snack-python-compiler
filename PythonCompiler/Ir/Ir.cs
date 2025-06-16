namespace PythonCompiler.Ir;

public enum Operation
{
    Load,
    Store,
    
    //TODO: What if we delete this, and add type info to each operand? Insert conversion instrs based on them?
    Convert,
    
    Call,
    Add,
    Sub,
    Mult,
    Div,
    Mod,
    BitAnd,
    BitOr,
    BitXor,
    LShift,
    RShift,
    And,
    Or,
    Neg,
    Not,
    Invert,
    Compare,
    Jump,
    JumpIfNotEqual,
    JumpIfEqual,
    JumpIfGreaterOrEqual,
    JumpIfGreater,
    JumpIfLessOrEqual,
    JumpIfLess,
    
    // Label is not an operation
    Label,
}

public class VirtualRegister
{
    //TODO: Add register type as enums instead
    public VirtualRegister(int id, bool isFloat, bool isArg, bool isReturn)
    {
        Id = id;
        IsFloat = isFloat;
        IsArg = isArg;
        IsReturn = isReturn;
        Name = $"{(isFloat ? "f" : "r")}{(isArg ? "Arg" : "")}{(isReturn ? "Ret" : "")}{id}";
    }

    public readonly int Id;
    public readonly bool IsFloat;
    public readonly bool IsArg;
    public readonly bool IsReturn;
    
    public readonly string Name;

    public override string ToString() => Name;
}

public class IrVariable
{
    public string Name;
    public Type Type;

    public override string ToString() => $"{Name}, {Type.Name}";
}

public abstract class Operand
{
}

public class RegisterOperand : Operand
{
    public RegisterOperand(VirtualRegister register)
    {
        Register = register;
    }

    public VirtualRegister Register;

    public override string ToString() => Register.ToString();
}

public class NameOperand : Operand
{
    public NameOperand(string name)
    {
        Name = name;
    }

    public string Name;

    public override string ToString() => Name;
}

public class LabelOperand : Operand
{
    public LabelOperand(string label)
    {
        Label = label;
    }

    public string Label;

    public override string ToString() => Label;
}

public class ImmediateOperand<T> : ImmediateOperand
{
    public ImmediateOperand(T value)
    {
        Value = value;
    }

    public T Value;

    public override string ToString()
    {
        if (Value is string) return "\"{Value}\"";
        return Value.ToString();
    }
}


//TODO: Bool flag instead?
public class ImmediateOperand : Operand
{
}


//TODO: I dont think we should have type operands. Convert ir has registers as operands, add type info as properties?
public class TypeOperand : Operand
{
    public TypeOperand(Type type)
    {
        Type = type;
    }

    public Type Type;

    public override string ToString() => Type.Name;
}

// public enum OperandType
// {
//     Register,
//     Name,
//     Label,
//     Immediate,
// }

//TODO: Sketch out every ir instruction's structure

public class IrInstruction
{
    // protected IrInstruction()
    // {
    // }
    //
    // protected IrInstruction(List<VirtualRegister> registers)
    // {
    //     Registers = registers;
    // }

    public IrInstruction(Operation operation)
    {
        Operation = operation;
    }
    
    public IrInstruction(Operation operation, List<Operand> operands)
    {
        Operation = operation;
        Operands = operands;
    }
    
    public IrInstruction(Operation operation, List<VirtualRegister> vregs)
    {
        Operation = operation;
        var operands = new List<Operand>();
        foreach (var vreg in vregs)
        {
            operands.Add(new RegisterOperand(vreg));
        }
        Operands = operands;
    }
    
    //TODO: Is this a good idea?
    //TODO: I dont think an instruction should have a type. the operands should have them separately
    // public Type Type;

    public Operation Operation;

    //TODO: Explicit numbered operands instead of list? meh
    //TODO: def have to think about positions more for Codegen.
    public List<Operand> Operands;
    
    public List<VirtualRegister> GetRegisterOperands()
    {
        var result = new List<VirtualRegister>();
        foreach (var operand in Operands)
        {
            if(operand is RegisterOperand regOp) result.Add(regOp.Register);
        }
        return result;
    }
    
    // public Operand Operand1;
    // public Operand Operand2;
    // public Operand Operand3;
    // public Operand Operand4;
    
    //TODO: Meh
    public void AddRegister(VirtualRegister vreg)
    {
        Operands.Add(new RegisterOperand(vreg));
    }

    public void AddName(string name)
    {
        Operands.Add(new NameOperand(name));
    }

    public void AddLabel(string label)
    {
        Operands.Add(new LabelOperand(label));
    }

    public void AddImmediate<T>(T value)
    {
        Operands.Add(new ImmediateOperand<T>(value));
    }
    
    //TODO: Use absolute positions instead because this can get confusing?
    public string GetName(int pos = 0)
    {
        var i = 0;
        foreach (var operand in Operands)
        {
            if (operand is NameOperand n)
            {
                if (i == pos) return n.Name;
                i++;
            }
        }

        throw new Exception();
    }
    
    public VirtualRegister GetRegister(int pos = 0)
    {
        var i = 0;
        foreach (var operand in Operands)
        {
            if (operand is RegisterOperand r)
            {
                if (i == pos) return r.Register;
                i++;
            }
        }

        throw new Exception();
    }

    //TODO: is there an ir with multiple label operands?
    public string GetLabel()
    {
        foreach (var operand in Operands)
        {
            if (operand is LabelOperand l) return l.Label;
        }

        throw new Exception();
    }

    public Type GetTypeOperand(int pos = 0)
    {
        var i = 0;
        foreach (var operand in Operands)
        {
            if (operand is TypeOperand t)
            {
                if (i == pos) return t.Type;
                i++;
            }
        }

        throw new Exception();
    }

    public T GetImmediateAt<T>(int pos)
    {
        var i = 0;
        foreach (var operand in Operands)
        {
            if (operand is ImmediateOperand<T> imm)
            {
                if (i == pos) return imm.Value;
                i++;
            }
        }

        throw new Exception();
    }

    public bool IsRegisterAt(int pos)
    {
        return Operands[pos] is RegisterOperand;
    }

    public bool IsImmediateAt(int pos)
    {
        return Operands[pos] is ImmediateOperand;
    }

    public bool IsNameAt(int pos)
    {
        return Operands[pos] is NameOperand;
    }
    
    public override string ToString()
    {
        var result = Enum.GetName(Operation);
        for(var i = 0; i < Operands.Count; i++)
        {
            if (i != 0) result += ",";
            result += $" {Operands[i]}";
        }

        return result;
    }
}