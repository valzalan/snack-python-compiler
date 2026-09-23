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
    Sub,
    Mult,
    Div,
    FloorDiv,
    Mod,
    Pow,
    BitAnd,
    BitOr,
    BitXor,
    Lshift,
    Rshift,
    Neg,
    Not,
    Invert,
    And,
    Or,
    
    Br,
    Brif,
    Cmp,
    Ret,
    Convert,
}