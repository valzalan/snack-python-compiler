namespace PythonCompiler.Assembly;

public static partial class Instructions
{
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    
    public class And : DoubleOperandInstruction
    {
        public And(Register destination, Register source) : base(destination, source)
        {
        }
        
        public And(Register destination, MemoryLocation source) : base(destination, source)
        {
        }

        public And(Register register, int value) : base(register, value)
        {
        }
        
        public And(MemoryLocation destination, Register source) : base(destination, source)
        {
        }
        
        public And(MemoryLocation address, int value) : base(address, value)
        {
        }
        
        public override string OpCode => "and";
    }
    
    public class Or : DoubleOperandInstruction
    {
        public Or(Register destination, Register source) : base(destination, source)
        {
        }
        
        public Or(Register destination, MemoryLocation source) : base(destination, source)
        {
        }
        
        public Or(Register register, int value) : base(register, value)
        {
        }
        
        public Or(MemoryLocation destination, Register source) : base(destination, source)
        {
        }
        
        public Or(MemoryLocation address, int value) : base(address, value)
        {
        }

        public override string OpCode => "or";
    }
    
    public class Xor : DoubleOperandInstruction
    {
        public Xor(Register destination, Register source) : base(destination, source)
        {
        }
        
        public Xor(Register destination, MemoryLocation source) : base(destination, source)
        {
        }
        
        public Xor(Register register, int value) : base(register, value)
        {
        }
        
        public Xor(MemoryLocation destination, Register source) : base(destination, source)
        {
        }
        
        public Xor(MemoryLocation address, int value) : base(address, value)
        {
        }
        
        public override string OpCode => "xor";
    }
    
    public class Pxor : DoubleOperandInstruction
    {
        public Pxor(Register destination, Register source) : base(destination, source)
        {
        }
        
        public Pxor(Register destination, MemoryLocation source) : base(destination, source)
        {
        }
        
        public override string OpCode => "pxor";
    }
    
    public class Xorps : DoubleOperandInstruction
    {
        public Xorps(Register destination, Register source) : base(destination, source)
        {
        }
        
        public Xorps(Register destination, MemoryLocation source) : base(destination, source)
        {
        }
        
        public override string OpCode => "xorps";
    }
    
    public class Not : SingleOperandInstruction
    {
        public Not(Register register) : base(register)
        {
        }

        public Not(MemoryLocation address) : base(address)
        {
        }
        
        public override string OpCode => "not";
    }
    
    public class Sal : DoubleOperandInstruction
    {
        public Sal(Register register) : base(register, Registers.CL)
        {
        }
        
        public Sal(Register register, int value) : base(register, value)
        {
        }
        
        public Sal(MemoryLocation address) : base(address, Registers.CL)
        {
        }
        
        public Sal(MemoryLocation address, int value) : base(address, value)
        {
        }
        
        public override string OpCode => "sal";
    }
    
    public class Sar : DoubleOperandInstruction
    {
        public Sar(Register register) : base(register, Registers.CL)
        {
        }
        
        public Sar(Register register, int value) : base(register, value)
        {
        }
        
        public Sar(MemoryLocation address) : base(address, Registers.CL)
        {
        }
        
        public Sar(MemoryLocation address, int value) : base(address, value)
        {
        }
        
        public override string OpCode => "sar";
    }
}