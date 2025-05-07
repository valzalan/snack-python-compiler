namespace PythonCompiler.Assembly;

public static partial class Instructions
{
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    
    public class Compare : DoubleOperandInstruction
    {
        // Possible combinations:
        
        // Register - Register
        // Register - Memory
        // Register - Immediate
        // Memory - Register
        // Memory - Immediate
        
        public Compare(Register destination, Register source) : base(destination, source)
        {
        }

        public Compare(Register destination, MemoryLocation source) : base(destination, source)
        {
        }
        
        public Compare(Register destination, int value) : base(destination, value)
        {
        }
        
        public Compare(MemoryLocation destination, Register source) : base(destination, source)
        {
        }
        
        public Compare(MemoryLocation destination, int value) : base(destination, value)
        {
        }

        public override string OpCode => "cmp";
    }
}