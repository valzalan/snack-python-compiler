namespace PythonCompiler.Codegen.Assembly;

public static class Util
{
    public static AsmOp GetAsmOpForSetcc(Condition condition)
    {
        switch (condition)
        {
            case Condition.Above: return AsmOp.Seta;
            case Condition.AboveOrEqual: return AsmOp.Setae;
            case Condition.Below: return AsmOp.Setb;
            case Condition.BelowOrEqual: return AsmOp.Setbe;
            case Condition.Carry: return AsmOp.Setc;
            case Condition.Equal: return AsmOp.Sete;
            case Condition.Greater: return AsmOp.Setg;
            case Condition.GreaterOrEqual: return AsmOp.Setge;
            case Condition.Less: return AsmOp.Setl;
            case Condition.LessOrEqual: return AsmOp.Setle;
            case Condition.NotAbove: return AsmOp.Setna;
            case Condition.NotAboveOrEqual: return AsmOp.Setnae;
            case Condition.NotBelow: return AsmOp.Setnb;
            case Condition.NotBelowOrEqual: return AsmOp.Setnbe;
            case Condition.NotCarry: return AsmOp.Setnc;
            case Condition.NotEqual: return AsmOp.Setne;
            case Condition.NotGreater: return AsmOp.Setng;
            case Condition.NotGreaterOrEqual: return AsmOp.Setnge;
            case Condition.NotLess: return AsmOp.Setnl;
            case Condition.NotLessOrEqual: return AsmOp.Setnle;
            case Condition.NotOverflow: return AsmOp.Setno;
            case Condition.NotParity: return AsmOp.Setnp;
            case Condition.NotSign: return AsmOp.Setns;
            case Condition.NotZero: return AsmOp.Setnz;
            case Condition.Overflow: return AsmOp.Seto;
            case Condition.Parity: return AsmOp.Setp;
            case Condition.ParityEven: return AsmOp.Setpe;
            case Condition.ParityOdd: return AsmOp.Setpo;
            case Condition.Sign: return AsmOp.Sets;
            case Condition.Zero: return AsmOp.Setz;
            default:
                throw new ArgumentOutOfRangeException(nameof(condition), condition, null);
        }
    }

    public static AsmOp GetAsmOpForJmpcc(Condition condition)
    {
        switch (condition)
        {
            case Condition.Above: return AsmOp.Ja;
            case Condition.AboveOrEqual: return AsmOp.Jae;
            case Condition.Below: return AsmOp.Jb;
            case Condition.BelowOrEqual: return AsmOp.Jbe;
            // case Condition.Carry: return AsmOp.Jc;
            case Condition.Equal: return AsmOp.Je;
            case Condition.Greater: return AsmOp.Jg;
            case Condition.GreaterOrEqual: return AsmOp.Jge;
            case Condition.Less: return AsmOp.Jl;
            case Condition.LessOrEqual: return AsmOp.Jle;
            // case Condition.NotAbove: return AsmOp.Jna;
            // case Condition.NotAboveOrEqual: return AsmOp.Jnae;
            // case Condition.NotBelow: return AsmOp.Jnb;
            // case Condition.NotBelowOrEqual: return AsmOp.Jnbe;
            // case Condition.NotCarry: return AsmOp.Jnc;
            case Condition.NotEqual: return AsmOp.Jne;
            // case Condition.NotGreater: return AsmOp.Jng;
            // case Condition.NotGreaterOrEqual: return AsmOp.Jnge;
            // case Condition.NotLess: return AsmOp.Jnl;
            // case Condition.NotLessOrEqual: return AsmOp.Jnle;
            // case Condition.NotOverflow: return AsmOp.Jno;
            case Condition.NotParity: return AsmOp.Jnp;
            // case Condition.NotSign: return AsmOp.Jns;
            // case Condition.NotZero: return AsmOp.Jnz;
            // case Condition.Overflow: return AsmOp.Jo;
            case Condition.Parity: return AsmOp.Jp;
            // case Condition.ParityEven: return AsmOp.Jpe;
            // case Condition.ParityOdd: return AsmOp.Jpo;
            // case Condition.Sign: return AsmOp.Js;
            // case Condition.Zero: return AsmOp.Jz;
            default:
                throw new ArgumentOutOfRangeException(nameof(condition), condition, null);
        }
    }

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

    public static string GetName(this Register register)
    {
        return GetRegisterName(register.BaseReg, (Size) register.Size);
    }

    public static string GetRegisterName(GprRegisters baseReg, Size size)
    {
        switch (baseReg)
        {
            case GprRegisters.Rax:
                switch (size)
                {
                    case Size.Byte: return "al";
                    case Size.Word: return "ax";
                    case Size.Dword: return "eax";
                    case Size.Qword: return "rax";
                }
                break;
            case GprRegisters.Rcx:
                switch (size)
                {
                    case Size.Byte: return "cl";
                    case Size.Word: return "cx";
                    case Size.Dword: return "ecx";
                    case Size.Qword: return "rcx";
                }
                break;
            case GprRegisters.Rdx:
                switch (size)
                {
                    case Size.Byte: return "dl";
                    case Size.Word: return "dx";
                    case Size.Dword: return "edx";
                    case Size.Qword: return "rdx";
                }
                break;
            case GprRegisters.Rbx:
                switch (size)
                {
                    case Size.Byte: return "bl";
                    case Size.Word: return "bx";
                    case Size.Dword: return "ebx";
                    case Size.Qword: return "rbx";
                }
                break;
            case GprRegisters.Rsi:
                switch (size)
                {
                    case Size.Byte: return "sil";
                    case Size.Word: return "si";
                    case Size.Dword: return "esi";
                    case Size.Qword: return "rsi";
                }
                break;
            case GprRegisters.Rdi:
                switch (size)
                {
                    case Size.Byte: return "dil";
                    case Size.Word: return "di";
                    case Size.Dword: return "edi";
                    case Size.Qword: return "rdi";
                }
                break;
            case GprRegisters.Rsp:
                switch (size)
                {
                    case Size.Byte: return "spl";
                    case Size.Word: return "sp";
                    case Size.Dword: return "esp";
                    case Size.Qword: return "rsp";
                }
                break;
            case GprRegisters.Rbp:
                switch (size)
                {
                    case Size.Byte: return "bpl";
                    case Size.Word: return "bp";
                    case Size.Dword: return "ebp";
                    case Size.Qword: return "rbp";
                }
                break;
            case GprRegisters.R8:
                switch (size)
                {
                    case Size.Byte: return "r8b";
                    case Size.Word: return "r8w";
                    case Size.Dword: return "r8d";
                    case Size.Qword: return "r8";
                }
                break;
            case GprRegisters.R9:
                switch (size)
                {
                    case Size.Byte: return "r9b";
                    case Size.Word: return "r9w";
                    case Size.Dword: return "r9d";
                    case Size.Qword: return "r9";
                }
                break;
            case GprRegisters.R10:
                switch (size)
                {
                    case Size.Byte: return "r10b";
                    case Size.Word: return "r10w";
                    case Size.Dword: return "r10d";
                    case Size.Qword: return "r10";
                }
                break;
            case GprRegisters.R11:
                switch (size)
                {
                    case Size.Byte: return "r11b";
                    case Size.Word: return "r11w";
                    case Size.Dword: return "r11d";
                    case Size.Qword: return "r11";
                }
                break;
            case GprRegisters.R12:
                switch (size)
                {
                    case Size.Byte: return "r12b";
                    case Size.Word: return "r12w";
                    case Size.Dword: return "r12d";
                    case Size.Qword: return "r12";
                }
                break;
            case GprRegisters.R13:
                switch (size)
                {
                    case Size.Byte: return "r13b";
                    case Size.Word: return "r13w";
                    case Size.Dword: return "r13d";
                    case Size.Qword: return "r13";
                }
                break;
            case GprRegisters.R14:
                switch (size)
                {
                    case Size.Byte: return "r14b";
                    case Size.Word: return "r14w";
                    case Size.Dword: return "r14d";
                    case Size.Qword: return "r14";
                }
                break;
            case GprRegisters.R15:
                switch (size)
                {
                    case Size.Byte: return "r15b";
                    case Size.Word: return "r15w";
                    case Size.Dword: return "r15d";
                    case Size.Qword: return "r15";
                }
                break;
        }
        throw new ArgumentException();
    }
}