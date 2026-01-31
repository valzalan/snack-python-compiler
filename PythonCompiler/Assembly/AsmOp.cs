namespace PythonCompiler.Assembly;

//NOTE: NASM, 64bit

/// <summary>
/// x86 Assembly operations
/// </summary>

//TODO:?
// For strings:
// MOVSB, MOVSW, MOVSD 

public enum AsmOp
{
    //TODO:?
    Label,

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
    Jae,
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

    // Conditional sets
    // Set byte if above (CF=0 and ZF=0).
    Seta,
    // Set byte if above or equal (CF=0).
    Setae,
    // Set byte if below (CF=1).
    Setb,
    // Set byte if below or equal (CF=1 or ZF=1).
    Setbe,
    // Set byte if carry (CF=1).
    Setc,
    // Set byte if equal (ZF=1).
    Sete,
    // Set byte if greater (ZF=0 and SF=OF).
    Setg,
    // Set byte if greater or equal (SF=OF).
    Setge,
    // Set byte if less (SF≠OF).
    Setl,
    // Set byte if less or equal (ZF=1 or SF≠OF).
    Setle,
    // Set byte if not above (CF=1 or ZF=1).
    Setna,
    // Set byte if not above or equal (CF=1).
    Setnae,
    // Set byte if not below (CF=0).
    Setnb,
    // Set byte if not below or equal (CF=0 and ZF=0).
    Setnbe,
    // Set byte if not carry (CF=0).
    Setnc,
    // Set byte if not equal (ZF=0).
    Setne,
    // Set byte if not greater (ZF=1 or SF≠OF)
    Setng,
    // Set byte if not greater or equal (SF≠OF).
    Setnge,
    // Set byte if not less (SF=OF).
    Setnl,
    // Set byte if not less or equal (ZF=0 and SF=OF).
    Setnle,
    // Set byte if not overflow (OF=0).
    Setno,
    // Set byte if not parity (PF=0).
    Setnp,
    // Set byte if not sign (SF=0).
    Setns,
    // Set byte if not zero (ZF=0).
    Setnz,
    // Set byte if overflow (OF=1)
    Seto,
    // Set byte if parity (PF=1).
    Setp,
    // Set byte if parity even (PF=1).
    Setpe,
    // Set byte if parity odd (PF=0).
    Setpo,
    // Set byte if sign (SF=1).
    Sets,
    // Set byte if zero (ZF=1).
    Setz,
}