namespace PythonCompiler.Assembly;

//TODO: Add XmmRegister as a separate class?

public static class Registers
{
    // Volatile (caller-saved) registers: rax, rcx, rdx, rsi, rdi, r8, r9, r10, r11, and rflags
    // Non-volatile (callee-saved) registers: rbx, rbp, rsp, r12, r13, r14, and r15

    #region SpecialPurpose
    
    // FramePointer: Points to the base of the current stack frame
    public static Register RBP = new("rbp");
    
    // StackPointer: Points to the top of the current stack frame
    public static Register RSP = new("rsp");
    
    // Return
    public static Register RAX = new("rax", isVolatile: true);
    public static Register EAX => new("eax", Sizes.DWord, isVolatile: true);
    public static Register AL => new("al", Sizes.Word, isVolatile: true);
    
    // First int arg
    public static Register RDI => new("rdi", isVolatile: true);
    public static Register EDI => new("edi", Sizes.DWord, isVolatile: true);
    
    // Second int arg
    public static Register RSI => new("rsi", isVolatile: true);
    public static Register ESI => new("esi", Sizes.DWord, isVolatile: true);
    
    // Third int arg
    public static Register RDX => new("rdx", isVolatile: true);
    public static Register EDX => new("edx", Sizes.DWord, isVolatile: true);

    // Fourth int arg, loop counter
    public static Register RCX => new("rcx", isVolatile: true);
    public static Register ECX = new("ecx", Sizes.DWord, isVolatile: true);
    public static Register CL => new("cl", Sizes.Byte, isVolatile: true);
    
    // Fifth int arg
    public static Register R8 => new("r8", isVolatile: true);
    public static Register R8d => new("r8d", Sizes.DWord, isVolatile: true);

    // Sixth int arg
    public static Register R9 => new("r9", isVolatile: true);
    public static Register R9d => new("r9d", Sizes.DWord, isVolatile: true);
    
    #endregion

    #region GeneralPurpose

    // NOTE: Volatile == Caller saved == call can clobber it up (which means that WE can clobber it up as well.)
    // We can use these everywhere freely, except if we want one of them to survive a call

    // eg. this would not work:
    // mov r10, 1
    // call func
    // add r10, 2

    public static Register R10 => new("r10", isVolatile: true);
    public static Register R10d => new("r10d", Sizes.DWord, isVolatile: true);
    public static Register R11 => new("r11", isVolatile: true);
    public static Register R11d => new("r11d", Sizes.DWord, isVolatile: true);
    public static Register RBX => new("rbx");
    public static Register R12 => new("r12");
    public static Register R12d => new("r12d", Sizes.DWord);
    public static Register R13 => new("r13");
    public static Register R13d => new("r13d", Sizes.DWord);
    public static Register R14 => new("r14");
    public static Register R14d => new("r14d", Sizes.DWord);
    public static Register R15 => new("r15");
    public static Register R15d => new("r15d", Sizes.DWord);

    #endregion

    #region FloatingPoint

    public static Register Xmm0 => new("xmm0", Sizes.DWord, true);
    public static Register Xmm1 => new("xmm1", Sizes.DWord, true);
    public static Register Xmm2 => new("xmm2", Sizes.DWord, true);
    public static Register Xmm3 => new("xmm3", Sizes.DWord, true);
    public static Register Xmm4 => new("xmm4", Sizes.DWord, true);
    public static Register Xmm5 => new("xmm5", Sizes.DWord, true);
    public static Register Xmm6 => new("xmm6", Sizes.DWord, true);
    public static Register Xmm7 => new("xmm7", Sizes.DWord, true);
    public static Register Xmm8 => new("xmm8", Sizes.DWord, true);
    public static Register Xmm9 => new("xmm9", Sizes.DWord, true);
    public static Register Xmm10 => new("xmm10", Sizes.DWord, true);
    public static Register Xmm11 => new("xmm11", Sizes.DWord, true);
    public static Register Xmm12 => new("xmm12", Sizes.DWord, true);
    public static Register Xmm13 => new("xmm13", Sizes.DWord, true);
    public static Register Xmm14 => new("xmm14", Sizes.DWord, true);
    public static Register Xmm15 => new("xmm15", Sizes.DWord, true);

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