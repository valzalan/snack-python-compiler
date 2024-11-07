namespace PythonCompiler.Assembly;

public static partial class Instructions
{
    public class Add : DoubleOperandInstruction
    {
        //TODO: Remove
        public Add(Location destination, Operand source) : base(new LocationOperand(destination), source)
        {
            if (source is LabelOperand) throw new ArgumentException();
        }
        
        // Possible combinations:
        
        // Register - Register
        // Register - Memory
        // Register - Immediate
        // Memory - Register
        // Memory - Immediate

        public Add(Register destination, Register source) : base(new RegisterOperand(destination), new RegisterOperand(source))
        {
        }
        
        public Add(Register destination, MemoryLocation address) : base(new RegisterOperand(destination), new MemoryOperand(address))
        {
        }
        
        public Add(Register destination, int value) : base(new RegisterOperand(destination), new ImmediateOperand(value))
        {
        }
        
        public Add(MemoryLocation destination, Register source) : base(new MemoryOperand(destination), new RegisterOperand(source))
        {
        }
        
        public Add(MemoryLocation destination, int value) : base(new MemoryOperand(destination), new ImmediateOperand(value))
        {
        }
        
        public override string OpCode => "add";
    }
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