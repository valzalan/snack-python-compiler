namespace PythonCompiler.Ir;

public enum Operation
{
    Load,
    Store,
    Convert,
    Call,
    Add,
    Sub,
    Mult,
    Div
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

//TODO: Add operand class?
public abstract class IrInstruction
{
    protected IrInstruction()
    {
    }

    protected IrInstruction(List<VirtualRegister> registers)
    {
        Registers = registers;
    }

    //TODO Use operand lists instead?

    public virtual string[] GetSymbolNames()
    {
        return [];
    }

    public List<VirtualRegister> Registers = [];
    
    //TODO: Is this a good idea?
    public Type Type;
}

public class IrLabel : IrInstruction
{
    public IrLabel(string name)
    {
        Name = name;
    }

    public string Name;

    public override string ToString() => Name;
}

public class IrCompare : IrInstruction
{
    public IrCompare(VirtualRegister leftReg, VirtualRegister rightReg, Type type) : base([leftReg, rightReg])
    {
        LeftReg = leftReg;
        RightReg = rightReg;
        Type = type;
    }

    public IrCompare(VirtualRegister leftReg, int immediate) : base([leftReg])
    {
        LeftReg = leftReg;
        Immediate = immediate;
        Type = typeof(int);
    }

    public VirtualRegister LeftReg;
    public VirtualRegister? RightReg;
    public int Immediate;
    
    public override string ToString() => $"COMPARE {LeftReg}, {(RightReg == null ? Immediate : RightReg)}";
}

public class IrJump : IrInstruction
{
    public IrJump(IrLabel label)
    {
        Label = label;
    }

    public IrLabel Label;

    public override string ToString() => $"JUMP {Label}";
}

public class IrJumpIfNotEqual : IrInstruction
{
    public IrJumpIfNotEqual(IrLabel label)
    {
        Label = label;
    }

    public IrLabel Label;

    public override string ToString() => $"JNE {Label}";
}

public class IrJumpIfEqual : IrInstruction
{
    public IrJumpIfEqual(IrLabel label)
    {
        Label = label;
    }

    public IrLabel Label;

    public override string ToString() => $"JE {Label}";
}

public class IrJumpIfGreaterOrEqual : IrInstruction
{
    public IrJumpIfGreaterOrEqual(IrLabel label)
    {
        Label = label;
    }

    public IrLabel Label;

    public override string ToString() => $"JGE {Label}";
}

public class IrJumpIfGreater : IrInstruction
{
    public IrJumpIfGreater(IrLabel label)
    {
        Label = label;
    }

    public IrLabel Label;

    public override string ToString() => $"JG {Label}";
}

public class IrJumpIfLessOrEqual : IrInstruction
{
    public IrJumpIfLessOrEqual(IrLabel label)
    {
        Label = label;
    }

    public IrLabel Label;

    public override string ToString() => $"JLE {Label}";
}

public class IrJumpIfLess : IrInstruction
{
    public IrJumpIfLess(IrLabel label)
    {
        Label = label;
    }

    public IrLabel Label;

    public override string ToString() => $"JL {Label}";
}

public class IrConvert : IrInstruction
{
    public IrConvert(VirtualRegister destReg, VirtualRegister srcReg, Type destType, Type srcType) 
        : base([destReg, srcReg])
    {
        DestReg = destReg;
        SrcReg = srcReg;
        DestType = destType;
        SrcType = srcType;
    }

    public Type DestType;
    public Type SrcType;

    public VirtualRegister DestReg;
    public VirtualRegister SrcReg;

    public override string ToString() => $"CONVERT {DestReg}({DestType.Name}), {SrcReg}({SrcType.Name})";
}

public class IrLoad : IrInstruction
{
    public IrLoad(VirtualRegister destination, string name, Type type) : base([destination])
    {
        Destination = destination;
        Name = name;
        Type = type;
    }
    
    public IrLoad(VirtualRegister destination, object value, Type type) : base([destination])
    {
        Destination = destination;
        Value = value;
        Type = type;
    }

    public VirtualRegister Destination;
    public object? Value;
    public string? Name;
    public bool IsImmediate => Name == null;

    public override string[] GetSymbolNames()
    {
        return IsImmediate ? [] : [Name];
    }

    public override string ToString()
    {
        if (IsImmediate)
        {
            var immStr = Type == typeof(string) ? $"\"{Value}\"" : Value;
            return $"LOAD {Destination}, {immStr}({Type.Name})";
        }
        else
        {
            return $"LOAD {Destination}, {Name}({Type.Name})";
        }
    }
}

public class IrStore : IrInstruction
{
    public IrStore(string name, VirtualRegister source, Type type) : base([source])
    {
        Name = name;
        Source = source;
        Type = type;
    }

    public IrStore(string name, object value, Type type)
    {
        Name = name;
        Value = value;
        Type = type;
    }
    
    public IrStore(string name, object value, Type type, VirtualRegister tempReg) : base([tempReg])
    {
        Name = name;
        Value = value;
        Type = type;
        Temp = tempReg;
    }

    public string Name;
    public VirtualRegister? Source;
    public VirtualRegister? Temp;
    public object? Value;
    public bool IsImmediate => Source == null;

    public override string ToString() => $"STORE {Name}, {Value ?? Source} {(Temp != null ? $"<- {Temp}" : "")}({Type.Name})";
    
    public override string[] GetSymbolNames()
    {
        return [Name];
    }
}

public class IrCall : IrInstruction
{
    public IrCall(string functionName)
    {
        FunctionName = functionName;
    }
    
    public IrCall(string functionName, List<VirtualRegister> arguments) : base(arguments)
    {
        FunctionName = functionName;
        Arguments = arguments;
    }

    public string FunctionName;
    public List<VirtualRegister> Arguments = [];
    
    // TODO: Multiple argument types?
    public override string ToString() => $"CALL {FunctionName}({string.Concat(Arguments)})";
}

public abstract class IrDoubleOperandInstruction : IrInstruction
{
    public IrDoubleOperandInstruction(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type)
        : base([leftReg, rightReg, destReg])
    {
        LeftReg = leftReg;
        RightReg = rightReg;
        DestReg = destReg;
        Type = type;
    }

    public VirtualRegister LeftReg;
    public VirtualRegister RightReg;
    public VirtualRegister DestReg;
    
    public abstract string OpCode { get; }

    public override string ToString() => $"{OpCode} {LeftReg}, {RightReg} -> {DestReg}({Type.Name})";
}

public class IrAdd : IrDoubleOperandInstruction
{
    public IrAdd(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type) 
        : base(leftReg, rightReg, destReg, type)
    {
    }

    public override string OpCode => "ADD";
}

public class IrSub : IrDoubleOperandInstruction
{
    public IrSub(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type) 
        : base(leftReg, rightReg, destReg, type)
    {
    }

    public override string OpCode => "SUB";
}

public class IrMult : IrDoubleOperandInstruction
{
    public IrMult(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type) 
        : base(leftReg, rightReg, destReg, type)
    {
    }

    public override string OpCode => "MULT";
}

public class IrDiv : IrDoubleOperandInstruction
{
    public IrDiv(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type) 
        : base(leftReg, rightReg, destReg, type)
    {
    }

    public override string OpCode => "DIV";
}

public class IrMod : IrDoubleOperandInstruction
{
    public IrMod(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type) 
        : base(leftReg, rightReg, destReg, type)
    {
    }

    public override string OpCode => "MOD";
}

public class IrBitAnd : IrDoubleOperandInstruction
{
    public IrBitAnd(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg) 
        : base(leftReg, rightReg, destReg, typeof(int))
    {
    }

    public override string OpCode => "BIT_AND";
}

public class IrBitOr : IrDoubleOperandInstruction
{
    public IrBitOr(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg) 
        : base(leftReg, rightReg, destReg, typeof(int))
    {
    }

    public override string OpCode => "BIT_OR";
}

public class IrBitXor : IrDoubleOperandInstruction
{
    public IrBitXor(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg) 
        : base(leftReg, rightReg, destReg, typeof(int))
    {
    }

    public override string OpCode => "BIT_XOR";
}

public class IrLshift : IrDoubleOperandInstruction
{
    public IrLshift(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg) 
        : base(leftReg, rightReg, destReg, typeof(int))
    {
    }

    public override string OpCode => "LSHIFT";
}

public class IrRshift : IrDoubleOperandInstruction
{
    public IrRshift(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg) 
        : base(leftReg, rightReg, destReg, typeof(int))
    {
    }

    public override string OpCode => "RSHIFT";
}

public class IrAnd : IrDoubleOperandInstruction
{
    public IrAnd(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type) 
        : base(leftReg, rightReg, destReg, type)
    {
    }

    public override string OpCode => "AND";
}

public class IrOr : IrDoubleOperandInstruction
{
    public IrOr(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type) 
        : base(leftReg, rightReg, destReg, type)
    {
    }

    public override string OpCode => "OR";
}

public class IrNeg : IrInstruction
{
    public IrNeg(VirtualRegister register, VirtualRegister tempReg) : base([register, tempReg])
    {
        Register = register;
        TempReg = tempReg;
    }

    public VirtualRegister Register;
    public VirtualRegister TempReg;

    public override string ToString() => $"NEG {Register}";
}

public class IrNot : IrInstruction
{
    public IrNot(VirtualRegister register, VirtualRegister tempReg) : base([register, tempReg])
    {
        Register = register;
        TempReg = tempReg;
    }

    public VirtualRegister Register;
    public VirtualRegister TempReg;

    public override string ToString() => $"NOT {Register}";
}

public class IrInvert : IrInstruction
{
    public IrInvert(VirtualRegister register) : base([register])
    {
        Register = register;
    }

    public VirtualRegister Register;

    public override string ToString() => $"INVERT {Register}";
}