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
    Sub,
    Fsub,
    Mult,
    Fmult,
    Div,
    Fdiv,
    Mod,
    Fmod,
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
    Return,

    //TODO: Shouldn't be an ir op
    Push,
    Pop,
    Move,

    Convert,
}