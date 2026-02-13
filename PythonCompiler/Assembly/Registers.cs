namespace PythonCompiler.Assembly;

public enum RegisterClass
{
    Gpr,
    Xmm
}

public enum Registers64
{
    //TODO: This enum's order shouldn't matter, regalloc needs a way to get register colors properly
    R12,
    R13,
    R14,
    R15,

    Rax,
    Rcx,
    Rdx,
    Rbx,
    Rsi,
    Rdi,
    Rsp,
    Rbp,
    R8,
    R9,
    R10,
    R11,
}

public enum XmmRegisters
{
    //TODO: This enum's order shouldn't matter, regalloc needs a way to get register colors properly
    Xmm8,
    Xmm9,
    Xmm10,
    Xmm11,
    Xmm12,
    Xmm13,
    Xmm14,
    Xmm15,


    Xmm0,
    Xmm1,
    Xmm2,
    Xmm3,
    Xmm4,
    Xmm5,
    Xmm6,
    Xmm7,
}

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



    public enum Registers32
    {
        R8d,
        R9d,
        R10d,
        R11d,
        R12d,
        R13d,
        R14d,
        R15d
    }

    public enum Registers16
    {
        R8w,
        R9w,
        R10w,
        R11w,
        R12w,
        R13w,
        R14w,
        R15w
    }

    public enum Registers8
    {
        R8b,
        R9b,
        R10b,
        R11b,
        R12b,
        R13b,
        R14b,
        R15b
    }


    #region SpecialPurpose

    // FramePointer: Points to the base of the current stack frame
    // %rbp %ebp %bp %bpl
    // public static Register RBP = new("rbp", 8);
    // public static Register EBP = new("ebp", 4);
    // public static Register BP = new("bp", 2);
    // public static Register BPL = new("bpl", 1);

    // public static Register Rbp(Size alias = Size.Qword) => new Register(Registers64.Rbp, alias);

    // public static Register CreateReg(Registers64 baseReg, Size size, bool isVolatile = false) => new Register(baseReg, size, isVolatile);
    // public static XmmRegister CreateXmmReg(XmmRegisters xmmReg) => new XmmRegister(xmmReg);

    public static Register RBP => new Register(Registers64.Rbp, Size.Qword);
    // public static Register EBP => CreateReg(Registers64.Rbp, Size.Dword);

    // StackPointer: Points to the top of the current stack frame
    // %rsp %esp %sp %spl
    // public static Register RSP = new("rsp", 8);
    public static Register RSP = new Register(Registers64.Rsp, Size.Qword);

    // public static Register ESP = new("esp", 4);
    // public static Register SP = new("sp", 2);
    // public static Register SPL = new("spl", 1);

    // Return
    // %rax %eax %ax %al
    // public static Register RAX = new("rax", 8, isVolatile: true);
    public static Register RAX = new Register(Registers64.Rax, Size.Qword, true);

    // public static Register EAX => new("eax", 4, isVolatile: true);
    // public static Register AX => new("ax", 2, isVolatile: true);
    // public static Register AL => new("al", 1, isVolatile: true);
    
    // First int arg
    // %rdi %edi %di %dil
    // public static Register RDI => new("rdi", 8, isVolatile: true);
    public static Register RDI => new Register(Registers64.Rdi, Size.Qword, true);

    // public static Register EDI => new("edi", 4, isVolatile: true);
    // public static Register DI => new("di", 2, isVolatile: true);
    // public static Register DIL => new("dil", 1, isVolatile: true);

    // Second int arg
    // %rsi %esi %si %sil
    // public static Register RSI => new("rsi", 8, isVolatile: true);
    public static Register RSI => new Register(Registers64.Rsi, Size.Qword, true);

    // public static Register ESI => new("esi", 4, isVolatile: true);
    // public static Register SI => new("si", 2, isVolatile: true);
    // public static Register SIL => new("sil", 1, isVolatile: true);

    // Third int arg
    // %rdx %edx %dx %dl
    // public static Register RDX => new("rdx", 8, isVolatile: true);
    public static Register RDX => new Register(Registers64.Rdx, Size.Qword, true);

    // public static Register EDX => new("edx", 4, isVolatile: true);
    // public static Register DX => new("dx", 2, isVolatile: true);
    // public static Register DL => new("dl", 1, isVolatile: true);

    // Fourth int arg, loop counter
    // %rcx %ecx %cx %cl
    // public static Register RCX => new("rcx", 8, isVolatile: true);
    public static Register RCX => new Register(Registers64.Rcx, Size.Qword, true);

    // public static Register ECX = new("ecx", 4, isVolatile: true);
    // public static Register CX => new("cl", 2, isVolatile: true);
    public static Register CL => new Register(Registers64.Rcx, Size.Byte, true);

    // Fifth int arg
    // %r8 %r8d %r8w %r8b
    // public static Register R8 => new("r8", 8, isVolatile: true);
    public static Register R8 => new Register(Registers64.R8, Size.Qword, true);

    // public static Register R8d => new("r8d", 4, isVolatile: true);
    // public static Register R8w => new("r8w", 2, isVolatile: true);
    // public static Register R8b => new("r8b", 1, isVolatile: true);

    // Sixth int arg
    // %r9 %r9d %r9w %r9b
    // public static Register R9 => new("r9", 8, isVolatile: true);
    public static Register R9 => new Register(Registers64.R9, Size.Qword, true);

    // public static Register R9d => new("r9d", 4, isVolatile: true);
    // public static Register R9w => new("r9w", 2, isVolatile: true);
    // public static Register R9b => new("r9b", 1, isVolatile: true);

    #endregion

    #region GeneralPurpose

    // NOTE: Volatile == Caller saved == call can clobber it up (which means that WE can clobber it up as well.)
    // We can use these everywhere freely, except if we want one of them to survive a call

    // eg. this would not work:
    // mov r10, 1
    // call func
    // add r10, 2

    // %r10 %r10d %r10w %r10b
    // public static Register R10 => new("r10", 8, isVolatile: true);
    public static Register R10 => new Register(Registers64.R10, Size.Qword, true);

    // public static Register R10d => new("r10d", 4, isVolatile: true);
    // public static Register R10w => new("r10w", 2, isVolatile: true);
    // public static Register R10b => new("r10b", 1, isVolatile: true);

    // %r11 %r11d %r11w %r11b
    // public static Register R11 => new("r11", 8, isVolatile: true);
    public static Register R11 => new Register(Registers64.R11, Size.Qword, true);

    // public static Register R11d => new("r11d", 4, isVolatile: true);
    // public static Register R11w => new("r11w", 2, isVolatile: true);
    // public static Register R11b => new("r11b", 1, isVolatile: true);

    // %rbx %ebx %bx %bl
    // public static Register RBX => new("rbx", 8);
    public static Register RBX => new Register(Registers64.Rbx, Size.Qword);

    // public static Register EBX => new("ebx", 4);
    // public static Register BX => new("bx", 2);
    // public static Register BL => new("bl", 1);

    // public static Register R12 => new("r12", 8);
    public static Register R12 => new Register(Registers64.R12, Size.Qword);

    // public static Register R12d => new("r12d", 4);
    // public static Register R12w => new("r12w", 2);
    // public static Register R12b => new("r12b", 1);

    // public static Register R13 => new("r13", 8);
    public static Register R13 => new Register(Registers64.R13, Size.Qword);

    // public static Register R13d => new("r13d", 4);
    // public static Register R13w => new("r13w", 2);
    // public static Register R13b => new("r13b", 1);

    // public static Register R14 => new("r14", 8);
    public static Register R14 => new Register(Registers64.R14, Size.Qword);

    // public static Register R14d => new("r14d", 4);
    // public static Register R14w => new("r14w", 2);
    // public static Register R14b => new("r14b", 1);

    // public static Register R15 => new("r15", 8);
    public static Register R15 => new Register(Registers64.R15, Size.Qword);

    // public static Register R15d => new("r15d", 4);
    // public static Register R15w => new("r15w", 2);
    // public static Register R15b => new("r15b", 1);

    #endregion

    #region FloatingPoint

    //TODO: XMM registers are AT LEAST 16 bytes wide? Get source! We dont care for now.
    // public static Register Xmm0 => new("xmm0", 4, true);
    public static XmmRegister Xmm0 => new XmmRegister(XmmRegisters.Xmm0);

    // public static Register Xmm1 => new("xmm1", 4, true);
    public static XmmRegister Xmm1 => new XmmRegister(XmmRegisters.Xmm1);

    // public static Register Xmm2 => new("xmm2", 4, true);
    public static XmmRegister Xmm2 => new XmmRegister(XmmRegisters.Xmm2);

    // public static Register Xmm3 => new("xmm3", 4, true);
    public static XmmRegister Xmm3 => new XmmRegister(XmmRegisters.Xmm3);

    // public static Register Xmm4 => new("xmm4", 4, true);
    public static XmmRegister Xmm4 => new XmmRegister(XmmRegisters.Xmm4);

    // public static Register Xmm5 => new("xmm5", 4, true);
    public static XmmRegister Xmm5 => new XmmRegister(XmmRegisters.Xmm5);

    // public static Register Xmm6 => new("xmm6", 4, true);
    public static XmmRegister Xmm6 => new XmmRegister(XmmRegisters.Xmm6);

    // public static Register Xmm7 => new("xmm7", 4, true);
    public static XmmRegister Xmm7 => new XmmRegister(XmmRegisters.Xmm7);

    // public static Register Xmm8 => new("xmm8", 4, true);
    public static XmmRegister Xmm8 => new XmmRegister(XmmRegisters.Xmm8);

    // public static Register Xmm9 => new("xmm9", 4, true);
    public static XmmRegister Xmm9 => new XmmRegister(XmmRegisters.Xmm9);

    // public static Register Xmm10 => new("xmm10", 4, true);
    public static XmmRegister Xmm10 => new XmmRegister(XmmRegisters.Xmm10);

    // public static Register Xmm11 => new("xmm11", 4, true);
    public static XmmRegister Xmm11 => new XmmRegister(XmmRegisters.Xmm11);

    // public static Register Xmm12 => new("xmm12", 4, true);
    public static XmmRegister Xmm12 => new XmmRegister(XmmRegisters.Xmm12);

    // public static Register Xmm13 => new("xmm13", 4, true);
    public static XmmRegister Xmm13 => new XmmRegister(XmmRegisters.Xmm13);

    // public static Register Xmm14 => new("xmm14", 4, true);
    public static XmmRegister Xmm14 => new XmmRegister(XmmRegisters.Xmm14);

    // public static Register Xmm15 => new("xmm15", 4, true);
    public static XmmRegister Xmm15 => new XmmRegister(XmmRegisters.Xmm15);


    #endregion

    public static XmmRegister GetXmmRegister(XmmRegisters xmmReg)
    {
        switch (xmmReg)
        {
            case XmmRegisters.Xmm0:
                return Xmm0;
                break;
            case XmmRegisters.Xmm1:
                return Xmm1;
                break;
            case XmmRegisters.Xmm2:
                return Xmm2;
                break;
            case XmmRegisters.Xmm3:
                return Xmm3;
                break;
            case XmmRegisters.Xmm4:
                return Xmm4;
                break;
            case XmmRegisters.Xmm5:
                return Xmm5;
                break;
            case XmmRegisters.Xmm6:
                return Xmm6;
                break;
            case XmmRegisters.Xmm7:
                return Xmm7;
                break;
            case XmmRegisters.Xmm8:
                return Xmm8;
                break;
            case XmmRegisters.Xmm9:
                return Xmm9;
                break;
            case XmmRegisters.Xmm10:
                return Xmm10;
                break;
            case XmmRegisters.Xmm11:
                return Xmm11;
                break;
            case XmmRegisters.Xmm12:
                return Xmm12;
                break;
            case XmmRegisters.Xmm13:
                return Xmm13;
                break;
            case XmmRegisters.Xmm14:
                return Xmm14;
                break;
            case XmmRegisters.Xmm15:
                return Xmm15;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(xmmReg), xmmReg, null);
        }
    }
    public static Register GetRegister(Registers64 reg)
    {
        switch (reg)
        {
            case Registers64.Rax: return RAX;
            case Registers64.Rcx: return RCX;
            case Registers64.Rdx: return RDX;
            case Registers64.Rbx: return RBX;
            case Registers64.Rsi:
                return RSI;
                break;
            case Registers64.Rdi:
                return RDI;
                break;
            case Registers64.Rsp:
                return RSP;
                break;
            case Registers64.Rbp:
                return RBP;
                break;
            case Registers64.R8:
                return R8;
                break;
            case Registers64.R9:
                return R9;
                break;
            case Registers64.R10:
                return R10;
                break;
            case Registers64.R11:
                return R11;
                break;
            case Registers64.R12:
                return R12;
                break;
            case Registers64.R13:
                return R13;
                break;
            case Registers64.R14:
                return R14;
                break;
            case Registers64.R15:
                return R15;
                break;
        }

        throw new ArgumentException();
    }

    public static IRegister GetArgRegister(int pos, bool isFloat = false)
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

    public static IRegister GetRetRegister(bool isFloat)
    {
        return isFloat ? Xmm0 : RAX;
    }
}