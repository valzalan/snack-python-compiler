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
    LoadClassAttr,
    Store,
    StoreCell,
    StoreGlobal,
    StoreClassAttr,
    Call,
    Box,
    Unbox,
    Address,
    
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
    
    Br,
    Brif,
    Cmp,
    Ret,
    Convert,
    Error,
}