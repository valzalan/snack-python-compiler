namespace PythonCompiler.Codegen.Assembly;

public static class Util
{
    public static AsmOp GetAsmOpForCmovcc(Condition condition) => Enum.Parse<AsmOp>($"Cmov{GetSuffixForCC(condition)}");
    
    public static AsmOp GetAsmOpForSetcc(Condition condition) => Enum.Parse<AsmOp>($"Set{GetSuffixForCC(condition)}");

    public static AsmOp GetAsmOpForJmpcc(Condition condition) => Enum.Parse<AsmOp>($"J{GetSuffixForCC(condition)}");

    public static string GetSuffixForCC(Condition condition)
    {
        return condition switch
        {
            Condition.Above => "a",
            Condition.AboveOrEqual => "ae",
            Condition.Below => "b",
            Condition.BelowOrEqual => "be",
            Condition.Carry => "c",
            Condition.Equal => "e",
            Condition.Greater => "g",
            Condition.GreaterOrEqual => "ge",
            Condition.Less => "l",
            Condition.LessOrEqual => "le",
            Condition.NotAbove => "na",
            Condition.NotAboveOrEqual => "nae",
            Condition.NotBelow => "nb",
            Condition.NotBelowOrEqual => "nbe",
            Condition.NotCarry => "nc",
            Condition.NotEqual => "ne",
            Condition.NotGreater => "ng",
            Condition.NotGreaterOrEqual => "nge",
            Condition.NotLess => "nl",
            Condition.NotLessOrEqual => "nle",
            Condition.NotOverflow => "no",
            Condition.NotParity => "np",
            Condition.NotSign => "ns",
            Condition.NotZero => "nz",
            Condition.Overflow => "o",
            Condition.Parity => "p",
            Condition.ParityEven => "pe",
            Condition.ParityOdd => "po",
            Condition.Sign => "s",
            Condition.Zero => "z",
            _ => throw new ArgumentOutOfRangeException(nameof(condition), condition, null)
        };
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