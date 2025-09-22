namespace PythonCompiler.Assembly;

//NOTE: NASM, 64bit

//TODO:?
// For strings:
// MOVSB, MOVSW, MOVSD 

public enum AsmOp
{
    Call,
    Push,
    Pop,
    Leave,
    Ret,
    Lea,
    Syscall,
    Neg,
    Cdq,
    
    // Moves
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    
    // Memory - Register
    // Memory - Immediate
    // Register - Memory
    // Register - Immediate
    // Register - Register
    Mov,
    
    // NOTE: Move if not sign (SF=0).
    // Register - Register
    // Register - Memory
    Cmovns,
    
    // XmmRegister - XmmRegister
    // XmmRegister - Memory
    // Memory - XmmRegister
    Movss,
    
    // Push a value onto the FPU register stack
    Fld,
    
    // https://www.felixcloutier.com/x86/fst:fstp
    // Store single precision floating point value in memory, and pop FPU register stack
    Fstp,
    
    // Conversions
    
    // Convert float to double
    // XmmRegister - Memory
    // XmmRegister - XmmRegister
    Cvtss2sd,
    
    // Convert double to float
    // XmmRegister - Memory
    // XmmRegister - XmmRegister
    Cvtsd2ss,
    
    // Convert int to float
    // XmmRegister - Memory
    // XmmRegister - Register
    Cvtsi2ss,
    
    // Convert int to double
    // XmmRegister - Memory
    // XmmRegister - Register
    Cvtsi2sd,
    
    // Convert double to int
    // Register - Memory
    // Register - XmmRegister
    Cvtsd2si,
    
    // Convert float to int with truncation
    // Register - Memory
    // Register - XmmRegister
    Cvttss2si,
    
    // Arithmetic
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    
    // Register - Register
    // Register - Memory
    // Register - Immediate
    // Memory - Register
    // Memory - Immediate
    Add,
    
    // XmmRegister - XmmRegister
    // XmmRegister - Memory
    Addss,
    
    // Register - Register
    // Register - Memory
    // Register - Immediate
    // Memory - Register
    // Memory - Immediate
    // ...
    Sub,
    
    // XmmRegister - XmmRegister
    // XmmRegister - Memory
    Subss,
    
    // Register - Register
    // Register - Memory
    // Register - Immediate
    // ...
    Imul,
    
    // XmmRegister - XmmRegister
    // XmmRegister - Memory
    Mulss,
    
    // NOTE:
    // Divides the (signed) value in the AX, DX:AX, or EDX:EAX (dividend) by the source operand (divisor)
    // and stores the result in the AX (AH:AL), DX:AX, or EDX:EAX registers.
    Idiv,
    
    // XmmRegister - XmmRegister
    // XmmRegister - Memory
    Divss,
    
    // https://www.felixcloutier.com/x86/fprem
    // Computes the remainder obtained from dividing the value in the ST(0) register (the dividend) by the value in
    // the ST(1) register (the divisor or modulus), and stores the result in ST(0).
    Fprem,
    
    // Compare
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    
    // Register - Register
    // Register - Memory
    // Register - Immediate
    // Memory - Register
    // Memory - Immediate
    Cmp,
    
    // XmmRegister - XmmRegister
    // XmmRegister - Memory
    Comiss,
    
    // Jumps
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    // NOTE: There are some very similarly-named instructions like JB (Jump if Below) and JL (Jump if Less),
    // and the difference is that JB is used for unsigned AND FLOATING POINT? comparisons, and JL is used for signed comparisons.

    Jmp,
    Je,
    Jne,
    Jg,
    Jge,
    Jl,
    Jle,
    Jbe,
    Jb,
    Ja,
    Jnb,
    Jp,
    Jnp,
    
    // Logic
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    And,
    Or,
    Xor,
    Pxor,
    Xorps,
    Not,
    Sal,
    Sar,
}

//TODO: Rename
public static class Instructions
{
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    
    public static class Sizes
    {
        public static Size Byte = new("BYTE", 1);
        public static Size Word = new("WORD", 2);
        public static Size DWord = new("DWORD", 4);
        public static Size QWord = new("QWORD", 8);
    }

    public class Size
    {
        public Size(string name, int bytes)
        {
            Name = name;
            Bytes = bytes;
        }

        public string Name;
        public int Bytes;

        public override string ToString() => Name;
    }
}