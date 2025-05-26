using PythonCompiler.Assembly;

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
    public VirtualRegister(int id, bool isFloat)
    {
        Id = id;
        IsFloat = isFloat;
    }

    public int Id;
    public bool IsFloat;

    public override string ToString() => $"{(IsFloat ? "f" : "r")}{Id}";

    public override bool Equals(object? obj)
    {
        return obj is VirtualRegister vreg && vreg.Id == Id;
    }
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
    //TODO Use operand lists instead?
    //TODO: Def store registers in a list and add them as necessary
    public virtual List<VirtualRegister> GetVirtualRegisters()
    {
        return [];
    }

    public virtual string[] GetNames()
    {
        return [];
    }
    
    //TODO: Is this a good idea?
    public Type Type;
}

public class IrConvert : IrInstruction
{
    public IrConvert(VirtualRegister destReg, VirtualRegister srcReg)
    {
        DestReg = destReg;
        SrcReg = srcReg;
    }

    public VirtualRegister DestReg;
    public VirtualRegister SrcReg;

    public override List<VirtualRegister> GetVirtualRegisters() => [DestReg, SrcReg];

    public override string ToString() => $"CONVERT {DestReg}, {SrcReg}";
}

public class IrLoad : IrInstruction
{
    public IrLoad(VirtualRegister destination, string name, Type type)
    {
        //TODO: Remove later
        if (destination.IsFloat && type != typeof(float)) throw new ArgumentException();
        Destination = destination;
        Name = name;
        Type = type;
    }
    
    public IrLoad(VirtualRegister destination, object value, Type type)
    {
        if (destination.IsFloat && type != typeof(float)) throw new ArgumentException();
        Destination = destination;
        Value = value;
        Type = type;
    }

    public VirtualRegister Destination;
    public object? Value;
    public string? Name;
    public bool IsImmediate => Name == null;

    public override string[] GetNames()
    {
        return IsImmediate ? [] : [Name];
    }

    public override string ToString() => $"LOAD {Destination} {(IsImmediate ? Value : Name)}({Type.Name})";

    public override List<VirtualRegister> GetVirtualRegisters()
    {
        return [Destination];
    }
}

public class IrStore : IrInstruction
{
    public IrStore(string name, VirtualRegister source, Type type)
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
    
    public IrStore(string name, object value, Type type, VirtualRegister tempReg)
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

    public override List<VirtualRegister> GetVirtualRegisters()
    {
        var result = new List<VirtualRegister>();
        if(Source != null) result.Add(Source);
        if(Temp != null) result.Add(Temp);
        return result;
    }
    
    public override string[] GetNames()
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
    
    public IrCall(string functionName, List<VirtualRegister> arguments)
    {
        FunctionName = functionName;
        Arguments = arguments;
    }

    public string FunctionName;
    public List<VirtualRegister> Arguments = [];
    
    // TODO: Multiple argument types?
    public override string ToString() => $"CALL {FunctionName}({string.Concat(Arguments)})";

    public override List<VirtualRegister> GetVirtualRegisters() => Arguments;
}

public abstract class IrDoubleOperandInstruction : IrInstruction
{
    public IrDoubleOperandInstruction(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type)
    {
        LeftReg = leftReg;
        RightReg = rightReg;
        DestReg = destReg;
        Type = type;
    }

    public VirtualRegister LeftReg;
    public VirtualRegister RightReg;
    public VirtualRegister DestReg;

    public override List<VirtualRegister> GetVirtualRegisters()
    {
        return [LeftReg, RightReg, DestReg];
    }

    public abstract string OpCode { get; }

    public override string ToString() => $"{OpCode} {LeftReg}, {RightReg} -> {DestReg}({Type.Name})";
}

public class IrAdd : IrDoubleOperandInstruction
{
    public IrAdd(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type) : base(leftReg, rightReg, destReg, type)
    {
    }

    public override string OpCode => "ADD";
}

public class IrSub : IrDoubleOperandInstruction
{
    public IrSub(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type) : base(leftReg, rightReg, destReg, type)
    {
    }

    public override string OpCode => "SUB";
}

public class IrMult : IrDoubleOperandInstruction
{
    public IrMult(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type) : base(leftReg, rightReg, destReg, type)
    {
    }

    public override string OpCode => "MULT";
}

public class IrDiv : IrDoubleOperandInstruction
{
    public IrDiv(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type) : base(leftReg, rightReg, destReg, type)
    {
    }

    public override string OpCode => "DIV";
}

public class IrMod : IrDoubleOperandInstruction
{
    public IrMod(VirtualRegister leftReg, VirtualRegister rightReg, VirtualRegister destReg, Type type) : base(leftReg, rightReg, destReg, type)
    {
    }

    public override string OpCode => "MOD";
}

public class IrNeg : IrInstruction
{
    public IrNeg(VirtualRegister register)
    {
        Register = register;
    }

    public VirtualRegister Register;
    public VirtualRegister TempReg;

    public override List<VirtualRegister> GetVirtualRegisters()
    {
        return [Register, TempReg];
    }

    public override string ToString() => $"NEG {Register}";
}

public class IrNot : IrInstruction
{
    public IrNot(VirtualRegister register)
    {
        Register = register;
    }

    public VirtualRegister Register;
    public VirtualRegister TempReg;

    public override List<VirtualRegister> GetVirtualRegisters()
    {
        return [Register, TempReg];
    }

    public override string ToString() => $"NOT {Register}";
}

public class IrInvert : IrInstruction
{
    public IrInvert(VirtualRegister register)
    {
        Register = register;
    }

    public VirtualRegister Register;

    public override List<VirtualRegister> GetVirtualRegisters()
    {
        return [Register];
    }

    public override string ToString() => $"INVERT {Register}";
}