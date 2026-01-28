namespace PythonCompiler.Assembly;

//TODO: Add XmmRegister as a separate class?

public static class Registers
{
    // Volatile (caller-saved) registers: rax, rcx, rdx, rsi, rdi, r8, r9, r10, r11, and rflags
    // Non-volatile (callee-saved) registers: rbx, rbp, rsp, r12, r13, r14, and r15

    /*
     * %rax %eax %ax %al
       %rcx %ecx %cx %cl
       %rdx %edx %dx %dl
       %rbx %ebx %bx %bl
       %rsi %esi %si %sil
       %rdi %edi %di %dil
       %rsp %esp %sp %spl
       %rbp %ebp %bp %bpl
       %r8 %r8d %r8w %r8b
       %r9 %r9d %r9w %r9b
       %r10 %r10d %r10w %r10b
       %r11 %r11d %r11w %r11b
       %r12 %r12d %r12w %r12b
       %r13 %r13d %r13w %r13b
       %r14 %r14d %r14w %r14b
       %r15 %r15d %r15w %r15b
     */

    #region SpecialPurpose
    
    // FramePointer: Points to the base of the current stack frame
    // %rbp %ebp %bp %bpl
    public static Register RBP = new("rbp", 8);
    public static Register EBP = new("ebp", 4);
    public static Register BP = new("bp", 2);
    public static Register BPL = new("bpl", 1);

    // StackPointer: Points to the top of the current stack frame
    // %rsp %esp %sp %spl
    public static Register RSP = new("rsp", 8);
    public static Register ESP = new("esp", 4);
    public static Register SP = new("sp", 2);
    public static Register SPL = new("spl", 1);

    // Return
    // %rax %eax %ax %al
    public static Register RAX = new("rax", 8, isVolatile: true);
    public static Register EAX => new("eax", 4, isVolatile: true);
    public static Register AX => new("ax", 2, isVolatile: true);
    public static Register AL => new("al", 1, isVolatile: true);
    
    // First int arg
    // %rdi %edi %di %dil
    public static Register RDI => new("rdi", 8, isVolatile: true);
    public static Register EDI => new("edi", 4, isVolatile: true);
    public static Register DI => new("di", 2, isVolatile: true);
    public static Register DIL => new("dil", 1, isVolatile: true);

    // Second int arg
    // %rsi %esi %si %sil
    public static Register RSI => new("rsi", 8, isVolatile: true);
    public static Register ESI => new("esi", 4, isVolatile: true);
    public static Register SI => new("si", 2, isVolatile: true);
    public static Register SIL => new("sil", 1, isVolatile: true);

    // Third int arg
    // %rdx %edx %dx %dl
    public static Register RDX => new("rdx", 8, isVolatile: true);
    public static Register EDX => new("edx", 4, isVolatile: true);
    public static Register DX => new("dx", 2, isVolatile: true);
    public static Register DL => new("dl", 1, isVolatile: true);

    // Fourth int arg, loop counter
    // %rcx %ecx %cx %cl
    public static Register RCX => new("rcx", 8, isVolatile: true);
    public static Register ECX = new("ecx", 4, isVolatile: true);
    public static Register CX => new("cl", 2, isVolatile: true);
    public static Register CL => new("cl", 1, isVolatile: true);

    // Fifth int arg
    // %r8 %r8d %r8w %r8b
    public static Register R8 => new("r8", 8, isVolatile: true);
    public static Register R8d => new("r8d", 4, isVolatile: true);
    public static Register R8w => new("r8w", 2, isVolatile: true);
    public static Register R8b => new("r8b", 1, isVolatile: true);

    // Sixth int arg
    // %r9 %r9d %r9w %r9b
    public static Register R9 => new("r9", 8, isVolatile: true);
    public static Register R9d => new("r9d", 4, isVolatile: true);
    public static Register R9w => new("r9w", 2, isVolatile: true);
    public static Register R9b => new("r9b", 1, isVolatile: true);

    #endregion

    #region GeneralPurpose

    // NOTE: Volatile == Caller saved == call can clobber it up (which means that WE can clobber it up as well.)
    // We can use these everywhere freely, except if we want one of them to survive a call

    // eg. this would not work:
    // mov r10, 1
    // call func
    // add r10, 2

    // %r10 %r10d %r10w %r10b
    public static Register R10 => new("r10", 8, isVolatile: true);
    public static Register R10d => new("r10d", 4, isVolatile: true);
    public static Register R10w => new("r10w", 2, isVolatile: true);
    public static Register R10b => new("r10b", 1, isVolatile: true);

    // %r11 %r11d %r11w %r11b
    public static Register R11 => new("r11", 8, isVolatile: true);
    public static Register R11d => new("r11d", 4, isVolatile: true);
    public static Register R11w => new("r11w", 2, isVolatile: true);
    public static Register R11b => new("r11b", 1, isVolatile: true);

    // %rbx %ebx %bx %bl
    public static Register RBX => new("rbx", 8);
    public static Register EBX => new("ebx", 4);
    public static Register BX => new("bx", 2);
    public static Register BL => new("bl", 1);

    public static Register R12 => new("r12", 8);
    public static Register R12d => new("r12d", 4);
    public static Register R12w => new("r12w", 2);
    public static Register R12b => new("r12b", 1);

    public static Register R13 => new("r13", 8);
    public static Register R13d => new("r13d", 4);
    public static Register R13w => new("r13w", 2);
    public static Register R13b => new("r13b", 1);

    public static Register R14 => new("r14", 8);
    public static Register R14d => new("r14d", 4);
    public static Register R14w => new("r14w", 2);
    public static Register R14b => new("r14b", 1);

    public static Register R15 => new("r15", 8);
    public static Register R15d => new("r15d", 4);
    public static Register R15w => new("r15w", 2);
    public static Register R15b => new("r15b", 1);

    #endregion

    #region FloatingPoint

    //TODO: XMM registers are AT LEAST 16 bytes wide? Get source! We dont care for now.
    public static Register Xmm0 => new("xmm0", 4, true);
    public static Register Xmm1 => new("xmm1", 4, true);
    public static Register Xmm2 => new("xmm2", 4, true);
    public static Register Xmm3 => new("xmm3", 4, true);
    public static Register Xmm4 => new("xmm4", 4, true);
    public static Register Xmm5 => new("xmm5", 4, true);
    public static Register Xmm6 => new("xmm6", 4, true);
    public static Register Xmm7 => new("xmm7", 4, true);
    public static Register Xmm8 => new("xmm8", 4, true);
    public static Register Xmm9 => new("xmm9", 4, true);
    public static Register Xmm10 => new("xmm10", 4, true);
    public static Register Xmm11 => new("xmm11", 4, true);
    public static Register Xmm12 => new("xmm12", 4, true);
    public static Register Xmm13 => new("xmm13", 4, true);
    public static Register Xmm14 => new("xmm14", 4, true);
    public static Register Xmm15 => new("xmm15", 4, true);

    #endregion

    public static Register GetArgRegister(int pos, bool isFloat = false)
    {
        if (isFloat)
        {
            if (pos == 0) return Xmm0;
            if (pos == 1) return Xmm1;
            if (pos == 2) return Xmm2;
            if (pos == 3) return Xmm3;
            if (pos == 4) return Xmm4;
            if (pos == 5) return Xmm5;
            if (pos == 6) return Xmm6;
            if (pos == 7) return Xmm7;
        }
        else
        {
            if (pos == 0) return RDI;
            if (pos == 1) return RSI;
            if (pos == 2) return RDX;
            if (pos == 3) return RCX;
            if (pos == 4) return R8;
            if (pos == 5) return R9;
        }
        
        throw new ArgumentException();
    }

    public static Register GetRetRegister(bool isFloat)
    {
        return isFloat ? Xmm0 : RAX;
    }
}