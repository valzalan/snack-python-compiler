using PythonCompiler.Assembly;
using PythonCompiler.PythonAst;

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

//TODO:
public class IrCall : IrInstruction
{
    public IrCall(string functionName) : base(Operation.Call)
    {
        FunctionName = functionName;
    }
    
    public IrCall(string functionName, List<VirtualRegister> arguments) : base(Operation.Call, arguments)
    {
        FunctionName = functionName;
        Arguments = arguments;
    }

    public string FunctionName;
    public List<VirtualRegister> Arguments = [];
    
    // TODO: Multiple argument types?
    public override string ToString() => $"CALL {FunctionName}({string.Concat(Arguments)})";
}

// public class IrCompare : IrInstruction
// {
//     public IrCompare(VirtualRegister leftReg, VirtualRegister rightReg, Type type) : base([leftReg, rightReg])
//     {
//         LeftReg = leftReg;
//         RightReg = rightReg;
//         Type = type;
//     }
//
//     public IrCompare(VirtualRegister leftReg, int immediate) : base([leftReg])
//     {
//         LeftReg = leftReg;
//         Immediate = immediate;
//         Type = typeof(int);
//     }
//
//     public VirtualRegister LeftReg;
//     public VirtualRegister? RightReg;
//     public int Immediate;
//     
//     public override string ToString() => $"COMPARE {LeftReg}, {(RightReg == null ? Immediate : RightReg)}";
// }
//
// public class IrConvert : IrInstruction
// {
//     public IrConvert(VirtualRegister destReg, VirtualRegister srcReg, Type destType, Type srcType) 
//         : base([destReg, srcReg])
//     {
//         DestReg = destReg;
//         SrcReg = srcReg;
//         DestType = destType;
//         SrcType = srcType;
//     }
//
//     public Type DestType;
//     public Type SrcType;
//
//     public VirtualRegister DestReg;
//     public VirtualRegister SrcReg;
//
//     public override string ToString() => $"CONVERT {DestReg}({DestType.Name}), {SrcReg}({SrcType.Name})";
// }
//
// public class IrLoad : IrInstruction
// {
//     public IrLoad(VirtualRegister destination, string name, Type type) : base([destination])
//     {
//         Destination = destination;
//         Name = name;
//         Type = type;
//     }
//     
//     public IrLoad(VirtualRegister destination, object value, Type type) : base([destination])
//     {
//         Destination = destination;
//         Value = value;
//         Type = type;
//     }
//
//     public VirtualRegister Destination;
//     public object? Value;
//     public string? Name;
//     public bool IsImmediate => Name == null;
//
//     public override string[] GetSymbolNames()
//     {
//         return IsImmediate ? [] : [Name];
//     }
//
//     public override string ToString()
//     {
//         if (IsImmediate)
//         {
//             var immStr = Type == typeof(string) ? $"\"{Value}\"" : Value;
//             return $"LOAD {Destination}, {immStr}({Type.Name})";
//         }
//         else
//         {
//             return $"LOAD {Destination}, {Name}({Type.Name})";
//         }
//     }
// }
//
// public class IrStore : IrInstruction
// {
//     public IrStore(string name, VirtualRegister source, Type type) : base([source])
//     {
//         Name = name;
//         Source = source;
//         Type = type;
//     }
//
//     public IrStore(string name, object value, Type type)
//     {
//         Name = name;
//         Value = value;
//         Type = type;
//     }
//     
//     public IrStore(string name, object value, Type type, VirtualRegister tempReg) : base([tempReg])
//     {
//         Name = name;
//         Value = value;
//         Type = type;
//         Temp = tempReg;
//     }
//
//     public string Name;
//     public VirtualRegister? Source;
//     public VirtualRegister? Temp;
//     public object? Value;
//     public bool IsImmediate => Source == null;
//
//     public override string ToString() => $"STORE {Name}, {Value ?? Source} {(Temp != null ? $"<- {Temp}" : "")}({Type.Name})";
//     
//     public override string[] GetSymbolNames()
//     {
//         return [Name];
//     }
// }
//
//
// public abstract class IrDoubleOperandInstruction : IrInstruction
// {
//     public IrDoubleOperandInstruction(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type)
//         : base([leftReg, rightReg, destReg])
//     {
//         LeftReg = leftReg;
//         RightReg = rightReg;
//         DestReg = destReg;
//         Type = type;
//     }
//
//     public VirtualRegister LeftReg;
//     public VirtualRegister RightReg;
//     public VirtualRegister DestReg;
//     
//     public abstract string OpCode { get; }
//
//     public override string ToString() => $"{OpCode} {LeftReg}, {RightReg} -> {DestReg}({Type.Name})";
// }