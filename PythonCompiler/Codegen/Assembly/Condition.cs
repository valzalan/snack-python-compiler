namespace PythonCompiler.Codegen.Assembly;

// NOTE: Conditions are the same for every "cc" instruction (eg.: jmpcc, setcc, movcc, etc.)
// Always tied to the status flags
public enum Condition
{
    // (CF=0 and ZF=0)
    Above,
    // (CF=0)
    AboveOrEqual,
    // (CF=1)
    Below,
    // (CF=1 or ZF=1)
    BelowOrEqual,
    // (CF=1)
    Carry,
    // (ZF=1)
    Equal,
    // (ZF=0 and SF=OF)
    Greater,
    // (SF=OF)
    GreaterOrEqual,
    // (SF≠OF)
    Less,
    // (ZF=1 or SF≠OF)
    LessOrEqual,
    // (CF=1 or ZF=1)
    NotAbove,
    // (CF=1)
    NotAboveOrEqual,
    // (CF=0)
    NotBelow,
    // (CF=0 and ZF=0)
    NotBelowOrEqual,
    // (CF=0)
    NotCarry,
    // (ZF=0)
    NotEqual,
    // (ZF=1 or SF≠OF)
    NotGreater,
    // (SF≠OF)
    NotGreaterOrEqual,
    // (SF=OF)
    NotLess,
    // (ZF=0 and SF=OF)
    NotLessOrEqual,
    // (OF=0)
    NotOverflow,
    // (PF=0)
    NotParity,
    // (SF=0)
    NotSign,
    // (ZF=0)
    NotZero,
    // (OF=1)
    Overflow,
    // (PF=1)
    Parity,
    // (PF=1)
    ParityEven,
    // (PF=0)
    ParityOdd,
    // (SF=1)
    Sign,
    // (ZF=1)
    Zero
}