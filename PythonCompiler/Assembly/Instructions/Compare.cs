namespace PythonCompiler.Assembly;

public static partial class Instructions
{
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    
    public class Cmp : DoubleOperandInstruction
    {
        // Possible combinations:
        
        // Register - Register
        // Register - Memory
        // Register - Immediate
        // Memory - Register
        // Memory - Immediate
        
        public Cmp(Register destination, Register source) : base(destination, source)
        {
        }

        public Cmp(Register destination, MemoryLocation source) : base(destination, source)
        {
        }
        
        public Cmp(Register destination, int value) : base(destination, value)
        {
        }
        
        public Cmp(MemoryLocation destination, Register source) : base(destination, source)
        {
        }
        
        public Cmp(MemoryLocation destination, int value) : base(destination, value)
        {
        }

        public override string OpCode => "cmp";
    }
    
    public class Comiss : DoubleOperandInstruction
    {
        // Possible combinations:
        
        // XmmRegister - XmmRegister
        // XmmRegister - Memory
        
        public Comiss(Register destination, Register source) : base(destination, source)
        {
        }

        public Comiss(Register destination, MemoryLocation source) : base(destination, source)
        {
        }

        public override string OpCode => "comiss";
    }
}