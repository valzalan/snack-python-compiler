namespace PythonCompiler.Assembly;

//NOTE: NASM, 64bit 
public static partial class Instructions
{
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    
    public static class Sizes
    {
        public static Size Byte = new("BYTE", 1);
        public static Size Word = new("WORD", 2);
        public static Size DWord = new("DWORD", 4);
        public static Size QWord = new("QWORD", 8);
    }

    public class Size
    {
        public Size(string name, int bytes)
        {
            Name = name;
            Bytes = bytes;
        }

        public string Name;
        public int Bytes;

        public override string ToString() => Name;
    }

    public class Call : SingleOperandInstruction
    {
        public Call(Label label) : base(label)
        {
        }

        public Call(string label) : base(new Label(label))
        {
        }
        
        public override string OpCode => "call";
    }
    
    public class Push : SingleOperandInstruction
    {
        public Push(int immediateValue) : base(immediateValue)
        {
        }
        
        public Push(Register register) : base(register)
        {
        }

        public Push(MemoryLocation memoryLocation) : base(memoryLocation)
        {
        }
        
        public override string OpCode => "push";
    }
    
    public class Pop : SingleOperandInstruction
    {
        public Pop(Register register) : base(register)
        {
        }
        
        public Pop(MemoryLocation memoryLocation) : base(memoryLocation)
        {
        }

        public override string OpCode => "pop";
    }
    
    public class Leave : Instruction
    {
        public override string OpCode => "leave";
    }
    
    public class Ret : Instruction
    {
        public override string OpCode => "ret";
    }
    
    public class Lea : DoubleOperandInstruction
    {
        public Lea(Register destination, MemoryLocation source) : base(destination, source)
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
        public Neg(Register register) : base(register)
        {
        }

        public override string OpCode => "neg";
    }
    
    public class Cdq : Instruction
    {
        public override string OpCode => "cdq";
    }

    // Convert float to double
    public class Cvtss2sd : DoubleOperandInstruction
    {
        // Combinations:
        // XmmRegister - Memory
        // XmmRegister - XmmRegister
        
        public Cvtss2sd(Register destination, MemoryLocation source) : base(destination, source)
        {
        }

        public Cvtss2sd(Register destination, Register source) : base(destination, source)
        {
        }

        public override string OpCode => "cvtss2sd";
    }
    
    // Convert double to float
    public class Cvtsd2ss : DoubleOperandInstruction
    {
        // Combinations:
        // XmmRegister - Memory
        // XmmRegister - XmmRegister
        
        public Cvtsd2ss(Register destination, MemoryLocation source) : base(destination, source)
        {
        }

        public Cvtsd2ss(Register destination, Register source) : base(destination, source)
        {
        }

        public override string OpCode => "cvtsd2ss";
    }
    
    // Convert int to float
    public class Cvtsi2ss : DoubleOperandInstruction
    {
        // Combinations:
        // XmmRegister - Memory
        // XmmRegister - Register
        
        public Cvtsi2ss(Register destination, MemoryLocation source) : base(destination, source)
        {
        }

        public Cvtsi2ss(Register destination, Register source) : base(destination, source)
        {
        }

        public override string OpCode => "cvtsi2ss";
    }
    
    // Convert int to double
    public class Cvtsi2sd : DoubleOperandInstruction
    {
        // Combinations:
        // XmmRegister - Memory
        // XmmRegister - Register
        
        public Cvtsi2sd(Register destination, MemoryLocation source) : base(destination, source)
        {
        }
    
        public Cvtsi2sd(Register destination, Register source) : base(destination, source)
        {
        }
    
        public override string OpCode => "cvtsi2sd";
    }
    
    // Convert double to int
    public class Cvtsd2si : DoubleOperandInstruction
    {
        // Combinations:
        // Register - Memory
        // Register - XmmRegister
        
        public Cvtsd2si(Register destination, MemoryLocation source) : base(destination, source)
        {
        }
    
        public Cvtsd2si(Register destination, Register source) : base(destination, source)
        {
        }
    
        public override string OpCode => "cvtsd2si";
    }
    
    
    // Convert float to int with truncation
    public class Cvttss2si : DoubleOperandInstruction
    {
        // Combinations:
        // Register - Memory
        // Register - XmmRegister
        
        public Cvttss2si(Register destination, MemoryLocation source) : base(destination, source)
        {
        }

        public Cvttss2si(Register destination, Register source) : base(destination, source)
        {
        }

        public override string OpCode => "cvttss2si";
    }
}