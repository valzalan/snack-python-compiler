namespace PythonCompiler.Assembly;

public static partial class Instructions
{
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
    
// Reference table:

// ADD              mem,reg8                 8086,LOCK 
// ADD              reg8,reg8                8086 
// ADD              mem,reg16                8086,LOCK 
// ADD              reg16,reg16              8086 
// ADD              mem,reg32                386,LOCK 
// ADD              reg32,reg32              386 
// ADD              mem,reg64                X86_64,LONG,LOCK 
// ADD              reg64,reg64              X86_64,LONG 
// ADD              reg8,mem                 8086 
// ADD              reg8,reg8                8086 
// ADD              reg16,mem                8086 
// ADD              reg16,reg16              8086 
// ADD              reg32,mem                386 
// ADD              reg32,reg32              386 
// ADD              reg64,mem                X86_64,LONG 
// ADD              reg64,reg64              X86_64,LONG 
// ADD              rm16,imm8                8086,LOCK 
// ADD              rm32,imm8                386,LOCK 
// ADD              rm64,imm8                X86_64,LONG,LOCK 
// ADD              reg_al,imm               8086 
// ADD              reg_ax,sbyteword         8086,ND 
// ADD              reg_ax,imm               8086 
// ADD              reg_eax,sbytedword       386,ND 
// ADD              reg_eax,imm              386 
// ADD              reg_rax,sbytedword       X86_64,LONG,ND 
// ADD              reg_rax,imm              X86_64,LONG 
// ADD              rm8,imm                  8086,LOCK 
// ADD              rm16,sbyteword           8086,LOCK,ND 
// ADD              rm16,imm                 8086,LOCK 
// ADD              rm32,sbytedword          386,LOCK,ND 
// ADD              rm32,imm                 386,LOCK 
// ADD              rm64,sbytedword          X86_64,LONG,LOCK,ND 
// ADD              rm64,imm                 X86_64,LONG,LOCK 
// ADD              mem,imm8                 8086,LOCK 
// ADD              mem,sbyteword16          8086,LOCK,ND 
// ADD              mem,imm16                8086,LOCK 
// ADD              mem,sbytedword32         386,LOCK,ND 
// ADD              mem,imm32                386,LOCK 
// ADD              rm8,imm                  8086,LOCK,ND,NOLONG
    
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
    
// Reference table:
    
// SUB              mem,reg8                 8086,LOCK 
// SUB              reg8,reg8                8086 
// SUB              mem,reg16                8086,LOCK 
// SUB              reg16,reg16              8086 
// SUB              mem,reg32                386,LOCK 
// SUB              reg32,reg32              386 
// SUB              mem,reg64                X86_64,LONG,LOCK 
// SUB              reg64,reg64              X86_64,LONG 
// SUB              reg8,mem                 8086 
// SUB              reg8,reg8                8086 
// SUB              reg16,mem                8086 
// SUB              reg16,reg16              8086 
// SUB              reg32,mem                386 
// SUB              reg32,reg32              386 
// SUB              reg64,mem                X86_64,LONG 
// SUB              reg64,reg64              X86_64,LONG 
// SUB              rm16,imm8                8086,LOCK 
// SUB              rm32,imm8                386,LOCK 
// SUB              rm64,imm8                X86_64,LONG,LOCK 
// SUB              reg_al,imm               8086 
// SUB              reg_ax,sbyteword         8086,ND 
// SUB              reg_ax,imm               8086 
// SUB              reg_eax,sbytedword       386,ND 
// SUB              reg_eax,imm              386 
// SUB              reg_rax,sbytedword       X86_64,LONG,ND 
// SUB              reg_rax,imm              X86_64,LONG 
// SUB              rm8,imm                  8086,LOCK 
// SUB              rm16,sbyteword           8086,LOCK,ND 
// SUB              rm16,imm                 8086,LOCK 
// SUB              rm32,sbytedword          386,LOCK,ND 
// SUB              rm32,imm                 386,LOCK 
// SUB              rm64,sbytedword          X86_64,LONG,LOCK,ND 
// SUB              rm64,imm                 X86_64,LONG,LOCK 
// SUB              mem,imm8                 8086,LOCK 
// SUB              mem,sbyteword16          8086,LOCK,ND 
// SUB              mem,imm16                8086,LOCK 
// SUB              mem,sbytedword32         386,LOCK,ND 
// SUB              mem,imm32                386,LOCK 
// SUB              rm8,imm                  8086,LOCK,ND,NOLONG 
    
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
    
// Reference table:

// IMUL             rm8                      8086 
// IMUL             rm16                     8086 
// IMUL             rm32                     386 
// IMUL             rm64                     X86_64,LONG 
// IMUL             reg16,mem                386 
// IMUL             reg16,reg16              386 
// IMUL             reg32,mem                386 
// IMUL             reg32,reg32              386 
// IMUL             reg64,mem                X86_64,LONG 
// IMUL             reg64,reg64              X86_64,LONG 
// IMUL             reg16,mem,imm8           186 
// IMUL             reg16,mem,sbyteword      186,ND 
// IMUL             reg16,mem,imm16          186 
// IMUL             reg16,mem,imm            186,ND 
// IMUL             reg16,reg16,imm8         186 
// IMUL             reg16,reg16,sbyteword    186,ND 
// IMUL             reg16,reg16,imm16        186 
// IMUL             reg16,reg16,imm          186,ND 
// IMUL             reg32,mem,imm8           386 
// IMUL             reg32,mem,sbytedword     386,ND 
// IMUL             reg32,mem,imm32          386 
// IMUL             reg32,mem,imm            386,ND 
// IMUL             reg32,reg32,imm8         386 
// IMUL             reg32,reg32,sbytedword   386,ND 
// IMUL             reg32,reg32,imm32        386 
// IMUL             reg32,reg32,imm          386,ND 
// IMUL             reg64,mem,imm8           X86_64,LONG 
// IMUL             reg64,mem,sbytedword     X86_64,LONG,ND 
// IMUL             reg64,mem,imm32          X86_64,LONG 
// IMUL             reg64,mem,imm            X86_64,LONG,ND 
// IMUL             reg64,reg64,imm8         X86_64,LONG 
// IMUL             reg64,reg64,sbytedword   X86_64,LONG,ND 
// IMUL             reg64,reg64,imm32        X86_64,LONG 
// IMUL             reg64,reg64,imm          X86_64,LONG,ND 
// IMUL             reg16,imm8               186 
// IMUL             reg16,sbyteword          186,ND 
// IMUL             reg16,imm16              186 
// IMUL             reg16,imm                186,ND 
// IMUL             reg32,imm8               386 
// IMUL             reg32,sbytedword         386,ND 
// IMUL             reg32,imm32              386 
// IMUL             reg32,imm                386,ND 
// IMUL             reg64,imm8               X86_64,LONG 
// IMUL             reg64,sbytedword         X86_64,LONG,ND 
// IMUL             reg64,imm32              X86_64,LONG 
// IMUL             reg64,imm                X86_64,LONG,ND 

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
    
// Reference table:

// IDIV             rm8                      8086 
// IDIV             rm16                     8086 
// IDIV             rm32                     386 
// IDIV             rm64                     X86_64,LONG

}