namespace PythonCompiler.Lexing;

public enum TokenType
{
    Identifier,
    Keyword,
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
}