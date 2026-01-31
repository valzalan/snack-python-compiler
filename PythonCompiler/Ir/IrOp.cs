namespace PythonCompiler.Ir;

/// <summary>
/// All possible IR operations
/// </summary>

//TODO: Remove ccjumps, add "br" instructions with BBs as operands!
// https://llvm.org/docs/LangRef.html#terminator-instructions
// Label won't be needed as well?

public enum IrOp
{
    //TODO: Add named constructors.
    // [reg, reg / value / name, type]
    Load,
    // [name, reg / value, type]
    Store,
    // [label]
    Call,
    // [reg, reg / value, reg]
    Add,
    // [reg, reg / value, reg]
    Sub,
    //TODO: Can value be here at 2.?
    // [reg, reg / value?, reg]
    Mult,
    //TODO: Can value be here at 2.?
    // [reg, reg / value?, reg]
    Div,
    // [reg, reg, reg]
    Mod,
    // [reg, reg, reg]
    BitAnd,
    // [reg, reg, reg]
    BitOr,
    // [reg, reg, reg]
    BitXor,
    // [reg, reg, reg]
    LShift,
    // [reg, reg, reg]
    RShift,
    // [reg, reg, reg]
    And,
    // [reg, reg, reg]
    Or,
    // [reg, reg]
    Neg,
    // [reg, reg]
    Not,
    // [reg]
    Invert,

    // [label]
    Jump,

    Br,
    // [label]
    Brif,
    // [reg, reg / value]
    Compare,
    //TODO?
    Fcmp,


    JmpNotEq,
    // [label]
    JmpEq,
    // [label]
    JmpGreaterEq,
    // [label]
    JmpGreater,
    // [label]
    JmpLessEq,
    // [label]
    JmpLess,
    // [label]
    JmpAbove,
    // [label]
    JmpAboveEq,
    // [label]
    JmpBelow,
    // [label]
    JmpBelowEq,



    // []
    Return,
    // [reg, (...) reg]
    Push,
    // [reg, (...) reg]
    Pop,
    // [reg, reg / value / mem]
    Move,
    
    // Weird ones:
    //TODO: What if we delete this, and add type info to each operand? Insert conversion instrs based on them?
    
    // [reg, reg, type, type]
    Convert,
    
    // Label is not an operation
    // [label]
    Label,
}