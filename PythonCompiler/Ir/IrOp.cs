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
    Umult,

    Div,
    Fdiv,
    Udiv,

    Mod,
    Fmod,
    Umod,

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