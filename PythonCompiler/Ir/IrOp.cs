namespace PythonCompiler.Ir;

public enum IrOp
{
    // [reg, reg / value / name, type]
    Load,
    // [name, reg / value, type, reg (opt)]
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
    // [reg, reg / value]
    Compare,
    // [label]
    Jump,
    // [label]
    
    //TODO: Should we introduce Jbe, Jb, Jp and family OR keep these somewhat abstract and switch in codegen?
    // If the ir's purpose is to abstract away the switching logic for floating point then we should keep these abstract as well.
    // CHECK if there's any difference between the pairs (or if they're even pairs?)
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
    // []
    Return,
    // [reg, (...) reg]
    Push,
    // [reg, (...) reg]
    Pop,
    // [reg, reg / value]
    Move,
    
    // Weird ones:
    //TODO: What if we delete this, and add type info to each operand? Insert conversion instrs based on them?
    
    // [reg, reg, type, type]
    Convert,
    
    // Label is not an operation
    // [label]
    Label,
}