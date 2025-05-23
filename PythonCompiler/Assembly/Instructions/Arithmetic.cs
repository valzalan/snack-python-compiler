namespace PythonCompiler.Assembly;

public static partial class Instructions
{
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    
    public class Add : DoubleOperandInstruction
    {
        // Possible combinations:
        // Register - Register
        // Register - Memory
        // Register - Immediate
        // Memory - Register
        // Memory - Immediate

        public Add(Register destination, Register source) : base(destination, source)
        {
        }
        
        public Add(Register destination, MemoryLocation address) : base(destination, address)
        {
        }
        
        public Add(Register destination, int value) : base(destination, value)
        {
        }
        
        public Add(MemoryLocation destination, Register source) : base(destination, source)
        {
        }
        
        public Add(MemoryLocation destination, int value) : base(destination, value)
        {
        }
        
        public override string OpCode => "add";
    }

    public class Addss : DoubleOperandInstruction
    {
        // Possible combinations:
        // XmmRegister - XmmRegister
        // XmmRegister - Memory

        public Addss(Register destination, Register source) : base(destination, source)
        {
        }
        
        public Addss(Register destination, MemoryLocation address) : base(destination, address)
        {
        }
        
        public override string OpCode => "addss";
    }
    
    public class Sub : DoubleOperandInstruction
    {
        // Possible combinations:
        
        // Register - Register
        // Register - Memory
        // Register - Immediate
        // Memory - Register
        // Memory - Immediate
        // ...
        
        public Sub(Register destination, Register source) : base(destination, source)
        {
        }

        public Sub(Register destination, MemoryLocation source) : base(destination, source)
        {
        }
        
        public Sub(Register destination, int source) : base(destination, source)
        {
        }
        
        public Sub(MemoryLocation destination, Register source) : base(destination, source)
        {
        }
        
        public Sub(MemoryLocation destination, int source) : base(destination, source)
        {
        }

        public override string OpCode => "sub";
    }
    
    public class Subss : DoubleOperandInstruction
    {
        // Possible combinations:
        // XmmRegister - XmmRegister
        // XmmRegister - Memory

        public Subss(Register destination, Register source) : base(destination, source)
        {
        }
        
        public Subss(Register destination, MemoryLocation address) : base(destination, address)
        {
        }
        
        public override string OpCode => "subss";
    }
    
    public class Imul : DoubleOperandInstruction
    {
        // Possible combinations:
        
        // Register - Register
        // Register - Memory
        // Register - Immediate
        // ...
        
        public Imul(Register destination, Register source) : base(destination, source)
        {
        }
        
        public Imul(Register destination, MemoryLocation source) : base(destination, source)
        {
        }
        
        public Imul(Register destination, int source) : base(destination, source)
        {
        }

        public override string OpCode => "imul";
    }
    
    public class Mulss : DoubleOperandInstruction
    {
        // Possible combinations:
        // XmmRegister - XmmRegister
        // XmmRegister - Memory

        public Mulss(Register destination, Register source) : base(destination, source)
        {
        }
        
        public Mulss(Register destination, MemoryLocation address) : base(destination, address)
        {
        }
        
        public override string OpCode => "mulss";
    }

    public class Idiv : SingleOperandInstruction
    {
        // NOTE:
        // Divides the (signed) value in the AX, DX:AX, or EDX:EAX (dividend) by the source operand (divisor)
        // and stores the result in the AX (AH:AL), DX:AX, or EDX:EAX registers.

        public Idiv(Register operand) : base(operand)
        {
        }

        public Idiv(MemoryLocation operand) : base(operand)
        {
        }

        public override string OpCode => "idiv";
    }
    
    public class Divss : DoubleOperandInstruction
    {
        // Possible combinations:
        // XmmRegister - XmmRegister
        // XmmRegister - Memory

        public Divss(Register destination, Register source) : base(destination, source)
        {
        }
        
        public Divss(Register destination, MemoryLocation address) : base(destination, address)
        {
        }
        
        public override string OpCode => "divss";
    }

    // https://www.felixcloutier.com/x86/fprem
    // Computes the remainder obtained from dividing the value in the ST(0) register (the dividend) by the value in
    // the ST(1) register (the divisor or modulus), and stores the result in ST(0).
    public class Fprem : Instruction
    {
        public override string OpCode => "fprem";
    }
}