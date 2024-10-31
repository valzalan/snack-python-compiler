namespace PythonCompiler.Assembly;

//NOTE: NASM, 64bit 
public abstract class Instruction
{
    public abstract string OpCode { get; }
    public override string ToString() => $"{OpCode}\n";
}

public abstract class SingleOperandInstruction : Instruction
{
    protected SingleOperandInstruction(string operand)
    {
        Operand = operand;
    }

    public string Operand { get; set; }
    
    public override string ToString() => $"{OpCode} {Operand}\n";
}

public abstract class DoubleOperandInstruction : SingleOperandInstruction
{
    public DoubleOperandInstruction(Location destination, Location source) 
        : base($"{destination}, {source}")
    {
        Destination = destination;
        Source = source;
    }
        
    public DoubleOperandInstruction(Location destination, int immediateValue) 
        : base($"{destination}, {immediateValue}")
    {
        Destination = destination;
        ImmediateValue = immediateValue;
    }
    
    public Location Destination;
    public Location? Source;
    public int ImmediateValue;
    
    // TODO: Might not be needed for generating nasm?
    // public Instructions.Size OperandSize;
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
        public Mov(Location destination, Location source) : base(destination, source)
        {
        }

        public Mov(Location destination, int immediateValue) : base(destination, immediateValue)
        {
        }

        public override string OpCode => "mov";
    }

    public class Call : SingleOperandInstruction
    {
        public Call(string label) : base(label)
        {
        }

        public override string OpCode => "call";
    }
    
    public class Push : SingleOperandInstruction
    {
        public Push(int immediateValue) : base(immediateValue.ToString())
        {
        }
        
        public Push(Register register) : base(register.ToString())
        {
        }

        public Push(MemoryLocation memoryLocation) : base(memoryLocation.ToString())
        {
        }
        
        public override string OpCode => "push";
    }
    
    public class Pop : SingleOperandInstruction
    {
        public Pop(Register register) : base(register.ToString())
        {
        }
        
        public Pop(MemoryLocation memoryLocation) : base(memoryLocation.ToString())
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
        public Add(Location destination, Location source) : base(destination, source)
        {
        }

        public Add(Location destination, int immediateValue) : base(destination, immediateValue)
        {
        }
        
        public override string OpCode => "add";
    }
    
    public class Sub : DoubleOperandInstruction
    {
        public Sub(Location destination, Location source) : base(destination, source)
        {
        }

        public Sub(Location destination, int immediateValue) : base(destination, immediateValue)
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
    public static string Xor(string dest, string src) => $"xor {dest} {src}\n";
    
    #endregion

    #region Jumps

    public class Jump : SingleOperandInstruction
    {
        public Jump(string label) : base(label)
        {
        }

        public override string OpCode => "jmp";
    }

    public class Compare : DoubleOperandInstruction
    {
        public Compare(Location destination, Location source) : base(destination, source)
        {
        }

        public Compare(Location destination, int immediateValue) : base(destination, immediateValue)
        {
        }

        public override string OpCode => "cmp";
    } 
    
    // NOTE: Cmp flag is zero
    public class JumpIfEqual : SingleOperandInstruction
    {
        public JumpIfEqual(string label) : base(label)
        {
        }

        public override string OpCode => "je";
    }
    
    // NOTE: Cmp flag is not zero
    public class JumpIfNotEqual : SingleOperandInstruction
    {
        public JumpIfNotEqual(string label) : base(label)
        {
        }

        public override string OpCode => "jne";
    }
    
    // JA  - Will jump if the first thing is greater.
    public static string JumpIfGreater(string label) => $"ja {label}\n";
    // JB  - Will jump if the first thing is less.
    public static string JumpIfLess(string label) => $"jb {label}\n";

    #endregion
}