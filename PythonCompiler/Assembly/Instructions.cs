namespace PythonCompiler.Assembly;

//NOTE: NASM, 64bit 
public abstract class Instruction
{
    public abstract string OpCode { get; }
    public override string ToString() => $"{OpCode}\n";
}

public class Operand
{
    public Operand(object value)
    {
        Value = value;
    }

    public object Value;

    public override string ToString()
    {
        return Value.ToString();
    }
}

public class ImmediateOperand : Operand
{
    public ImmediateOperand(int immediateValue) : base(immediateValue)
    {
        ImmediateValue = immediateValue;
    }

    public int ImmediateValue;
}

public class LabelOperand : Operand
{
    public LabelOperand(string value) : base(value)
    {
        LabelValue = value;
    }

    public string LabelValue;
}

public class LocationOperand : Operand
{
    public LocationOperand(Location locationValue) : base(locationValue)
    {
        LocationValue = locationValue;
    }

    public Location LocationValue;
}

public abstract class SingleOperandInstruction : Instruction
{
    protected SingleOperandInstruction(Operand operand)
    {
        Operand = operand;
    }
    
    public Operand Operand { get; set; }
    
    public override string ToString() => $"{OpCode} {Operand}\n";
}

public abstract class DoubleOperandInstruction : Instruction
{
    public DoubleOperandInstruction(Location destination, Operand source)
    {
        Destination = destination;
        Source = source;
    }

    public Location Destination;
    public Operand Source;
    
    //TODO:
    public Instructions.Size OperandSize = Instructions.Size.DWord;
    
    public override string ToString()
    {
        //TODO: Check definitive rules (again)
        if (Destination is MemoryLocation && Source is ImmediateOperand)
        {
            return $"{OpCode} {Enum.GetName(OperandSize).ToUpper()} {Destination}, {Source}\n";
        }
        return $"{OpCode} {Destination}, {Source}\n";
    }
}

public static class Instructions
{
    public enum Size
    {
        // 8
        Byte,
        // 16
        Word,
        // 32
        DWord,
        // 64
        QWord
    }
    
    public class Mov : DoubleOperandInstruction
    {
        public Mov(Location destination, Operand source) : base(destination, source)
        {
            if (source is LabelOperand) throw new ArgumentException();
        }

        public Mov(Location destination, Location source) : base(destination, new LocationOperand(source))
        {
        }

        public Mov(Location destination, int immediateValue) : base(destination, new ImmediateOperand(immediateValue))
        {
        }

        public override string OpCode => "mov";
    }

    public class Call : SingleOperandInstruction
    {
        public Call(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "call";
    }
    
    public class Push : SingleOperandInstruction
    {
        public Push(int immediateValue) : base(new ImmediateOperand(immediateValue))
        {
        }
        
        public Push(Register register) : base(new LocationOperand(register))
        {
        }

        public Push(MemoryLocation memoryLocation) : base(new LocationOperand(memoryLocation))
        {
        }
        
        public override string OpCode => "push";
    }
    
    public class Pop : SingleOperandInstruction
    {
        public Pop(Register register) : base(new LocationOperand(register))
        {
        }
        
        public Pop(MemoryLocation memoryLocation) : base(new LocationOperand(memoryLocation))
        {
        }

        public override string OpCode => "pop";
    }
    
    public class Ret : Instruction
    {
        public override string OpCode => "ret";
    }

    #region Arithmetic

    public class Add : DoubleOperandInstruction
    {
        public Add(Location destination, Operand source) : base(destination, source)
        {
            if (source is LabelOperand) throw new ArgumentException();
        }

        public Add(Location destination, Location source) : base(destination, new LocationOperand(source))
        {
        }

        public Add(Location destination, int immediateValue) : base(destination, new ImmediateOperand(immediateValue))
        {
        }
        
        public override string OpCode => "add";
    }
    
    public class Sub : DoubleOperandInstruction
    {
        public Sub(Location destination, Operand source) : base(destination, source)
        {
            if (source is LabelOperand) throw new ArgumentException();
        }

        public Sub(Location destination, Location source) : base(destination, new LocationOperand(source))
        {
        }

        public Sub(Location destination, int immediateValue) : base(destination, new ImmediateOperand(immediateValue))
        {
        }

        public override string OpCode => "sub";
    }
    
    public static string Inc(string dest) => $"inc {dest}\n";
    public static string Dec(string dest) => $"dec {dest}\n";
            
    //TODO:?
    // MUL: will multipy AX * BX and put the result in AX.
    public static string Imul(string dest, string src) => $"imul {dest} {src}\n";
    //TODO:?
    public static string Div(string dest) => $"div {dest}\n";
    
    #endregion
    
    #region Logic
    
    public static string And(string dest, string src) => $"and {dest} {src}\n";
    public static string Or(string dest, string src) => $"or {dest} {src}\n";
    public static string Not(string dest) => $"not {dest}\n";

    //TODO: check
    public class Xor : DoubleOperandInstruction
    {
        public Xor(Location destination, Location source) : base(destination, new LocationOperand(source))
        {
        }

        public override string OpCode => "xor";
    }
    
    #endregion

    #region Jumps

    public class Jump : SingleOperandInstruction
    {
        public Jump(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "jmp";
    }

    public class Compare : DoubleOperandInstruction
    {
        public Compare(Location destination, Operand source) : base(destination, source)
        {
            if (source is LabelOperand) throw new ArgumentException();
        }

        //TODO: Can we compare all type of locations?
        public Compare(Location destination, Location source) : base(destination, new LocationOperand(source))
        {
        }

        public Compare(Location destination, int immediateValue) : base(destination, new ImmediateOperand(immediateValue))
        {
        }

        public override string OpCode => "cmp";
    } 
    
    //TODO: Check later for actual opcodes
    // NOTE: Jump instr opcodes are copied from here:
    // https://math.hws.edu/eck/cs220/f22/registers.html#:~:text=Basic%20x86%2D64%20Instructions
    // je ⟨label⟩
    // jne ⟨label⟩
    // jg ⟨label⟩
    // jge ⟨label⟩
    // jl ⟨label⟩
    // jle ⟨label⟩
    
    // NOTE: Cmp flag is zero
    public class JumpIfEqual : SingleOperandInstruction
    {
        public JumpIfEqual(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfEqual(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "je";
    }
    
    // NOTE: Cmp flag is not zero
    public class JumpIfNotEqual : SingleOperandInstruction
    {
        public JumpIfNotEqual(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfNotEqual(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "jne";
    }

    public class JumpIfGreater : SingleOperandInstruction
    {
        public JumpIfGreater(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfGreater(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "jg";
    }
    
    public class JumpIfGreaterOrEqual : SingleOperandInstruction
    {
        public JumpIfGreaterOrEqual(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfGreaterOrEqual(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "jge";
    }

    public class JumpIfLess : SingleOperandInstruction
    {
        public JumpIfLess(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfLess(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "jl";
    }

    public class JumpIfLessOrEqual : SingleOperandInstruction
    {
        public JumpIfLessOrEqual(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfLessOrEqual(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "jle";
    }
    
    #endregion
    
    public class Lea : DoubleOperandInstruction
    {
        public Lea(Register destination, Location source) : base(destination, new LocationOperand(source))
        {
        }

        public override string OpCode => "lea";
    }

    public class SysCall : Instruction
    {
        public override string OpCode => "syscall";
    }
    
    public class Neg : SingleOperandInstruction
    {
        public Neg(Register register) : base(new LocationOperand(register))
        {
        }

        public override string OpCode => "neg";
    }
}