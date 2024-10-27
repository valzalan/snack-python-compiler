namespace PythonCompiler.Assembly;

//TODO: Check everything
//NOTE: 64bit

public abstract class Instruction
{
    public abstract string OpCode { get; }
    public virtual string Operand { get; set; }

    public override string ToString() => $"{OpCode} {Operand}\n";
}

//TODO: Name properly
public abstract class SrcDestInstruction : Instruction
{
    public SrcDestInstruction(Register destination, Register source)
    {
        Destination = destination;
        Source = source;
    }
        
    public SrcDestInstruction(Register destination, int immediateValue)
    {
        Destination = destination;
        ImmediateValue = immediateValue;
        OperandSize = Instructions.Size.DWord;
    }
    
    public Register Destination;
    public Register? Source;
    public int ImmediateValue;
    public Instructions.Size OperandSize;

    public override string Operand
    {
        get
        {
            if (Source == null)
            {
                var sizeStr = Enum.GetName(OperandSize).ToUpper() + " PTR";
                return $"{sizeStr} {Destination}, {ImmediateValue}";
            }
            else
            {
                return $"{Destination}, {Source}";
            }
        }
    }
}

public static class Instructions
{
    public enum Size
    {
        None,
        // 8
        Byte,
        // 16
        Word,
        // 32
        DWord,
        // 64
        QWord
    }
    
    public class Mov : SrcDestInstruction
    {
        public Mov(Register destination, Register source) : base(destination, source)
        {
        }

        public Mov(Register destination, int immediateValue) : base(destination, immediateValue)
        {
        }

        public override string OpCode => "mov";
    }

    public class Call : Instruction
    {
        public Call(string label)
        {
            Operand = label;
        }

        public override string OpCode => "call";
    }
    
    public class Push : Instruction
    {
        public Push(int immediateValue)
        {
            Operand = immediateValue.ToString();
        }
        
        public Push(Register register)
        {
            Operand = register.ToString();
        }

        public Push(MemoryLocation memoryLocation)
        {
            Operand = memoryLocation.ToString();
        }
        
        public override string OpCode => "push";
    }
    
    public class Pop : Instruction
    {
        public Pop(Register destination)
        {
            Operand = destination.ToString();
        }
        
        public Pop(MemoryLocation destination)
        {
            Operand = destination.ToString();
        }

        public override string OpCode => "pop";
    }
    
    public class Ret : Instruction
    {
        public override string OpCode => "ret";
    }

    #region Arithmetic

    public class Add : SrcDestInstruction
    {
        public Add(Register destination, Register source) : base(destination, source)
        {
        }

        public Add(Register destination, int immediateValue) : base(destination, immediateValue)
        {
        }
        
        public override string OpCode => "add";
    }
    
    public class Sub : SrcDestInstruction
    {
        public Sub(Register destination, Register source) : base(destination, source)
        {
        }

        public Sub(Register destination, int immediateValue) : base(destination, immediateValue)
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

    public static string Jump(string label) => $"jmp {label}\n";
    public static string Compare(string dest, string src) => $"cmp {dest} {src}\n";
            
    //TODO: Check
    // NOTE: Cmp flag is zero
    public static string JumpIfEqual(string label) => $"je {label}\n";
    // NOTE: Cmp flag is not zero
    public static string JumpIfNotEqual(string label) => $"jne {label}\n";
            
    // JA  - Will jump if the first thing is greater.
    public static string JumpIfGreater(string label) => $"ja {label}\n";
    // JB  - Will jump if the first thing is less.
    public static string JumpIfLess(string label) => $"jb {label}\n";

    #endregion
}