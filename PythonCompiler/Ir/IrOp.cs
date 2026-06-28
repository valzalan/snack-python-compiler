namespace PythonCompiler.Ir;

/// <summary>
/// All possible IR operations
/// </summary>

// https://llvm.org/docs/LangRef.html

public enum IrOp
{
    Load,
    LoadCell,
    LoadGlobal,
    Store,
    StoreCell,
    StoreGlobal,
    Call,
    Box,
    Unbox,
    Cast,
    Address,

    //TODO: Maybe add type info and just have regular bin ops?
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
    //TODO: Unbox instead? but we do have to throw error if its not valid type
    RBitAnd,

    BitOr,
    RBitOr,

    BitXor,
    RBitXor,

    Lshift,
    RLshift,

    Rshift,
    RRshift,

    Neg,
    Fneg,
    Rneg,
    Not,
    RNot,
    Invert,
    RInvert,

    And,
    Rand,
    Or,
    Ror,

    Br,
    Brif,

    Cmp,
    Fcmp,
    Rcmp,

    Ret,
    Convert,
}