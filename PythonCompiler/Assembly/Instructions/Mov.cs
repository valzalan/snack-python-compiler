namespace PythonCompiler.Assembly;

public static partial class Instructions
{
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    
    //TODO:?
    // For strings:
    // MOVSB, MOVSW, MOVSD 
    public class Mov : DoubleOperandInstruction
    {
        // Possible combinations:

        // Memory - Register
        // Memory - Immediate
        // Register - Memory
        // Register - Immediate
        // Register - Register

        public Mov(MemoryLocation destination, Register source) : base(destination, source)
        {
        }

        public Mov(MemoryLocation destination, int immediateValue) : base(destination, immediateValue)
        {
        }

        public Mov(Register destination, MemoryLocation source) : base(destination, source)
        {
        }

        public Mov(Register destination, int immediateValue) : base(destination, immediateValue)
        {
        }

        public Mov(Register destination, Register source) : base(destination, source)
        {
        }

        public override string OpCode => "mov";
    }

    // NOTE: Move if not sign (SF=0).
    public class Cmovns : DoubleOperandInstruction
    {
        // Possible combinations:
        // Register - Register
        // Register - Memory

        public Cmovns(Register destination, Register source) : base(destination, source)
        {
        }

        public Cmovns(Register destination, MemoryLocation source) : base(destination, source)
        {
        }

        public override string OpCode => "cmovns";
    }

    //TODO: Add separate class for XmmRegisters?
    public class Movss : DoubleOperandInstruction
    {
        // Possible combinations:
        // XmmRegister - Register
        // XmmRegister - Memory
        // Memory - XmmRegister
        // XmmRegister - XmmRegister
        
        public Movss(Register destination, Register source) : base(destination, source)
        {
        }
        
        public Movss(Register destination, MemoryLocation source) : base(destination, source)
        {
        }
        
        public Movss(MemoryLocation destination, Register source) : base(destination, source)
        {
        }

        public override string OpCode => "movss";
    }
    
    // Push a value onto the FPU register stack
    public class Fld : SingleOperandInstruction
    {
        public Fld(MemoryLocation memoryLocation) : base(memoryLocation)
        {
        }

        public override string OpCode => "fld";
    }

    // https://www.felixcloutier.com/x86/fst:fstp
    // Store single precision floating point value in memory, and pop FPU register stack
    public class Fstp : SingleOperandInstruction
    {
        public Fstp(MemoryLocation address) : base(address)
        {
        }

        public override string OpCode => "fstp";
    }
    
}