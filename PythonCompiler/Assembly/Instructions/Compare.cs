namespace PythonCompiler.Assembly;

public static partial class Instructions
{
    public class Compare : DoubleOperandInstruction
    {
        //TODO: Remove
        public Compare(Location destination, Operand source) : base(new LocationOperand(destination), source)
        {
            if (source is LabelOperand) throw new ArgumentException();
        }
        
        // Possible combinations:
        
        // Register - Register
        // Register - Memory
        // TODO: Not any register?
        // Register - Immediate
        // Memory - Register
        // Memory - Immediate

        public Compare(Register destination, Register source) : base(new RegisterOperand(destination), new RegisterOperand(source))
        {
        }

        public Compare(Register destination, MemoryLocation source) : base(new RegisterOperand(destination), new MemoryOperand(source))
        {
        }
        
        public Compare(Register destination, int value) : base(new RegisterOperand(destination), new ImmediateOperand(value))
        {
        }
        
        public Compare(MemoryLocation destination, Register source) : base(new MemoryOperand(destination), new RegisterOperand(source))
        {
        }
        
        public Compare(MemoryLocation destination, int value) : base(new MemoryOperand(destination), new ImmediateOperand(value))
        {
        }

        public override string OpCode => "cmp";
    }
}

// Reference table:
    
// CMP              mem,reg8                 8086 
// CMP              reg8,reg8                8086 
// CMP              mem,reg16                8086 
// CMP              reg16,reg16              8086 
// CMP              mem,reg32                386 
// CMP              reg32,reg32              386 
// CMP              mem,reg64                X86_64,LONG 
// CMP              reg64,reg64              X86_64,LONG 
// CMP              reg8,mem                 8086 
// CMP              reg8,reg8                8086 
// CMP              reg16,mem                8086 
// CMP              reg16,reg16              8086 
// CMP              reg32,mem                386 
// CMP              reg32,reg32              386 
// CMP              reg64,mem                X86_64,LONG 
// CMP              reg64,reg64              X86_64,LONG 
// CMP              rm16,imm8                8086 
// CMP              rm32,imm8                386 
// CMP              rm64,imm8                X86_64,LONG 
// CMP              reg_al,imm               8086 
// CMP              reg_ax,sbyteword         8086,ND 
// CMP              reg_ax,imm               8086 
// CMP              reg_eax,sbytedword       386,ND 
// CMP              reg_eax,imm              386 
// CMP              reg_rax,sbytedword       X86_64,LONG,ND 
// CMP              reg_rax,imm              X86_64,LONG 
// CMP              rm8,imm                  8086 
// CMP              rm16,sbyteword           8086,ND 
// CMP              rm16,imm                 8086 
// CMP              rm32,sbytedword          386,ND 
// CMP              rm32,imm                 386 
// CMP              rm64,sbytedword          X86_64,LONG,ND 
// CMP              rm64,imm                 X86_64,LONG 
// CMP              mem,imm8                 8086 
// CMP              mem,sbyteword16          8086,ND 
// CMP              mem,imm16                8086 
// CMP              mem,sbytedword32         386,ND 
// CMP              mem,imm32                386 
// CMP              rm8,imm                  8086,ND,NOLONG 