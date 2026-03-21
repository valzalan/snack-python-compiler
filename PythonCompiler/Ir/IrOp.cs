namespace PythonCompiler.Ir;

/// <summary>
/// All possible IR operations
/// </summary>

// https://llvm.org/docs/LangRef.html

public enum IrOp
{
    Load,
    Store,
    Call,
    Box,

    Add,
    Fadd,
    // TODO: Find a better name?
    // Runtime add
    Radd,

    Sub,
    Fsub,
    Rsub,

    Mult,
    Fmult,
    Rmult,

    Div,
    Fdiv,
    Rdiv,
    FloorDiv,

    Mod,
    Fmod,
    Rmod,

    Pow,

    BitAnd,
    BitOr,
    BitXor,
    Lshift,
    Rshift,
    And,
    Or,
    Neg,
    Fneg,
    Not,
    Invert,

    Br,
    Brif,

    Cmp,
    Fcmp,
    Ucmp,

    Ret,
    Convert,
}