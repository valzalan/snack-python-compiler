namespace PythonCompiler.Assembly;

public static partial class Instructions
{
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

// Reference table:

// MOV              mem,reg_sreg             8086,SW 
// MOV              reg16,reg_sreg           8086 
// MOV              reg32,reg_sreg           386 
// MOV              reg64,reg_sreg           X86_64,LONG,OPT,ND 
// MOV              rm64,reg_sreg            X86_64,LONG 
// MOV              reg_sreg,mem             8086,SW 
// MOV              reg_sreg,reg16           8086,OPT,ND 
// MOV              reg_sreg,reg32           386,OPT,ND 
// MOV              reg_sreg,reg64           X86_64,LONG,OPT,ND 
// MOV              reg_sreg,reg16           8086 
// MOV              reg_sreg,reg32           386 
// MOV              reg_sreg,rm64            X86_64,LONG 
// MOV              reg_al,mem_offs          8086 
// MOV              reg_ax,mem_offs          8086 
// MOV              reg_eax,mem_offs         386 
// MOV              reg_rax,mem_offs         X86_64,LONG 
// MOV              mem_offs,reg_al          8086,NOHLE 
// MOV              mem_offs,reg_ax          8086,NOHLE 
// MOV              mem_offs,reg_eax         386,NOHLE 
// MOV              mem_offs,reg_rax         X86_64,LONG,NOHLE 
// MOV              reg32,reg_creg           386,PRIV,NOLONG 
// MOV              reg64,reg_creg           X86_64,LONG,PRIV 
// MOV              reg_creg,reg32           386,PRIV,NOLONG 
// MOV              reg_creg,reg64           X86_64,LONG,PRIV 
// MOV              reg32,reg_dreg           386,PRIV,NOLONG 
// MOV              reg64,reg_dreg           X86_64,LONG,PRIV 
// MOV              reg_dreg,reg32           386,PRIV,NOLONG 
// MOV              reg_dreg,reg64           X86_64,LONG,PRIV 
// MOV              reg32,reg_treg           386,NOLONG,ND 
// MOV              reg_treg,reg32           386,NOLONG,ND 
// MOV              mem,reg8                 8086 
// MOV              reg8,reg8                8086 
// MOV              mem,reg16                8086 
// MOV              reg16,reg16              8086 
// MOV              mem,reg32                386 
// MOV              reg32,reg32              386 
// MOV              mem,reg64                X86_64,LONG 
// MOV              reg64,reg64              X86_64,LONG 
// MOV              reg8,mem                 8086 
// MOV              reg8,reg8                8086 
// MOV              reg16,mem                8086 
// MOV              reg16,reg16              8086 
// MOV              reg32,mem                386 
// MOV              reg32,reg32              386 
// MOV              reg64,mem                X86_64,LONG 
// MOV              reg64,reg64              X86_64,LONG 
// MOV              reg8,imm                 8086 
// MOV              reg16,imm                8086 
// MOV              reg32,imm                386 
// MOV              reg64,udword             X86_64,LONG,OPT,ND 
// MOV              reg64,sdword             X86_64,LONG,OPT,ND 
// MOV              reg64,imm                X86_64,LONG 
// MOV              rm8,imm                  8086 
// MOV              rm16,imm                 8086 
// MOV              rm32,imm                 386 
// MOV              rm64,imm                 X86_64,LONG 
// MOV              rm64,imm32               X86_64,LONG 
// MOV              mem,imm8                 8086 
// MOV              mem,imm16                8086 
// MOV              mem,imm32                386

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
    
    // Reference table:
    
    // MOVSS            xmmreg,xmmrm32           KATMAI,SSE 
    // MOVSS            mem32,xmmreg             KATMAI,SSE 
    // MOVSS            xmmreg,xmmreg            KATMAI,SSE
}