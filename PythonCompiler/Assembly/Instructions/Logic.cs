namespace PythonCompiler.Assembly;

public static partial class Instructions
{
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
    
    // AND r/m8,reg8                 ; 20 /r                [8086] 
    // AND r/m16,reg16               ; o16 21 /r            [8086] 
    // AND r/m32,reg32               ; o32 21 /r            [386]
    // AND reg8,r/m8                 ; 22 /r                [8086] 
    // AND reg16,r/m16               ; o16 23 /r            [8086] 
    // AND reg32,r/m32               ; o32 23 /r            [386]
    // AND r/m8,imm8                 ; 80 /4 ib             [8086] 
    // AND r/m16,imm16               ; o16 81 /4 iw         [8086] 
    // AND r/m32,imm32               ; o32 81 /4 id         [386]
    // AND r/m16,imm8                ; o16 83 /4 ib         [8086] 
    // AND r/m32,imm8                ; o32 83 /4 ib         [386]
    // AND AL,imm8                   ; 24 ib                [8086] 
    // AND AX,imm16                  ; o16 25 iw            [8086] 
    // AND EAX,imm32                 ; o32 25 id            [386]
    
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
    
    // OR r/m8,reg8                  ; 08 /r                [8086] 
    // OR r/m16,reg16                ; o16 09 /r            [8086] 
    // OR r/m32,reg32                ; o32 09 /r            [386]
    // OR reg8,r/m8                  ; 0A /r                [8086] 
    // OR reg16,r/m16                ; o16 0B /r            [8086] 
    // OR reg32,r/m32                ; o32 0B /r            [386]
    // OR r/m8,imm8                  ; 80 /1 ib             [8086] 
    // OR r/m16,imm16                ; o16 81 /1 iw         [8086] 
    // OR r/m32,imm32                ; o32 81 /1 id         [386]
    // OR r/m16,imm8                 ; o16 83 /1 ib         [8086] 
    // OR r/m32,imm8                 ; o32 83 /1 ib         [386]
    // OR AL,imm8                    ; 0C ib                [8086] 
    // OR AX,imm16                   ; o16 0D iw            [8086] 
    // OR EAX,imm32                  ; o32 0D id            [386]
    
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
    
    // XOR r/m8,reg8                 ; 30 /r                [8086] 
    // XOR r/m16,reg16               ; o16 31 /r            [8086] 
    // XOR r/m32,reg32               ; o32 31 /r            [386]
    // XOR reg8,r/m8                 ; 32 /r                [8086] 
    // XOR reg16,r/m16               ; o16 33 /r            [8086] 
    // XOR reg32,r/m32               ; o32 33 /r            [386]
    // XOR r/m8,imm8                 ; 80 /6 ib             [8086] 
    // XOR r/m16,imm16               ; o16 81 /6 iw         [8086] 
    // XOR r/m32,imm32               ; o32 81 /6 id         [386]
    // XOR r/m16,imm8                ; o16 83 /6 ib         [8086] 
    // XOR r/m32,imm8                ; o32 83 /6 ib         [386]
    // XOR AL,imm8                   ; 34 ib                [8086] 
    // XOR AX,imm16                  ; o16 35 iw            [8086] 
    // XOR EAX,imm32                 ; o32 35 id            [386]
    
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
    
    // Reference table:
    
    // PXOR             xmmreg,xmmrm             WILLAMETTE,SSE2,SO
    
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
    
    // NOT r/m8                      ; F6 /2                [8086] 
    // NOT r/m16                     ; o16 F7 /2            [8086] 
    // NOT r/m32                     ; o32 F7 /2            [386]
    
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
    
    // SAL r/m8,1                    ; D0 /4                [8086] 
    // SAL r/m8,CL                   ; D2 /4                [8086] 
    // SAL r/m8,imm8                 ; C0 /4 ib             [286] 
    // SAL r/m16,1                   ; o16 D1 /4            [8086] 
    // SAL r/m16,CL                  ; o16 D3 /4            [8086] 
    // SAL r/m16,imm8                ; o16 C1 /4 ib         [286] 
    // SAL r/m32,1                   ; o32 D1 /4            [386] 
    // SAL r/m32,CL                  ; o32 D3 /4            [386] 
    // SAL r/m32,imm8                ; o32 C1 /4 ib         [386]
    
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
    
    // SAR r/m8,1                    ; D0 /0                [8086] 
    // SAR r/m8,CL                   ; D2 /0                [8086] 
    // SAR r/m8,imm8                 ; C0 /0 ib             [286] 
    // SAR r/m16,1                   ; o16 D1 /0            [8086] 
    // SAR r/m16,CL                  ; o16 D3 /0            [8086] 
    // SAR r/m16,imm8                ; o16 C1 /0 ib         [286] 
    // SAR r/m32,1                   ; o32 D1 /0            [386] 
    // SAR r/m32,CL                  ; o32 D3 /0            [386] 
    // SAR r/m32,imm8                ; o32 C1 /0 ib         [386]
}