namespace PythonCompiler.Lexing;

//TODO: Maybe convert into a Flags enum?
public enum TokenType
{
    Identifier,
    Continue,
    Nonlocal,
    Finally,
    Assert,
    Except,
    Global,
    Import,
    Lambda,
    Return,
    False,
    Async,
    Await,
    Break,
    Class,
    Raise,
    While,
    Yield,
    None,
    True,
    Elif,
    Else,
    From,
    Pass,
    With,
    And,
    Def,
    Del,
    For,
    Not,
    Try,
    As,
    If,
    In,
    Is,
    Or,
   
    Number,
    String,
    // "("
    LParen,
    // ")"
    RParen,
    // "["
    LBracket,
    // "]"
    RBracket,
    // ":"
    Colon,
    // ","
    Comma,
    // ";"
    Semicolon,
    // "+"
    Plus,
    // "-"
    Minus,
    // "*"
    Star,
    // "/"
    Slash,
    // "|"
    VBar,
    // "&"
    Amper,
    // "<"
    Less,
    // ">"
    Greater,
    // "="
    Equal,
    // "."
    Dot,
    // "%"
    Percent,
    // "{"
    LBrace,
    // "}"
    RBrace,
    // "=="
    DoubleEqual,
    // "!="
    NotEqual,
    // "<=",
    LessEqual,
    // ">="
    GreaterEqual,
    // "~"
    Tilde,
    // "^"
    Caret,
    // "<<"
    LShift,
    // ">>"
    RShift,
    // "**"
    DoubleStar,
    // "+="
    PlusEqual,
    // "-="
    MinusEqual,
    // "*="
    StarEqual,
    // "/="
    SlashEqual,
    // "%="
    PercentEqual,
    // "&="
    AmperEqual,
    // "|="
    VBarEqual,
    // "^="
    CaretEqual,
    // "<<="
    LShiftEqual,
    // ">>="
    RShiftEqual,
    // "**="
    DoubleStarEqual,
    // "//"
    DoubleSlash,
    // "//="
    DoubleSlashEqual,
    // "@"
    At,
    // "@="
    AtEqual,
    // "->"
    Arrow,
    // "..."
    Ellipsis,
    // ":="
    ColonEqual,
    // "!"
    Exclamation,
    
    NewLine,
    Indent,
    Dedent,
    EndOfFile,
}

