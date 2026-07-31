using PythonCompiler.Lexing;

namespace PythonCompiler.Parsing;

public static class Extensions
{
    public static BinaryOperator ToBinaryOperator(this Token token)
    {
        switch (token.Type)
        {
            case TokenType.Plus: 
            case TokenType.PlusEqual:
                return BinaryOperator.Add;
            case TokenType.Minus: 
            case TokenType.MinusEqual:
                return BinaryOperator.Sub;
            case TokenType.Star:
            case TokenType.StarEqual:
                return BinaryOperator.Mult;
            case TokenType.Slash:
            case TokenType.SlashEqual:
                return BinaryOperator.Div;
            case TokenType.DoubleSlash:
            case TokenType.DoubleSlashEqual:
                return BinaryOperator.FloorDiv;
            case TokenType.Percent:
            case TokenType.PercentEqual:
                return BinaryOperator.Mod;
            case TokenType.DoubleStar:
            case TokenType.DoubleStarEqual:
                return BinaryOperator.Pow;
            case TokenType.LShift:
            case TokenType.LShiftEqual:
                return BinaryOperator.LShift;
            case TokenType.RShift:
            case TokenType.RShiftEqual:
                return BinaryOperator.RShift;
            case TokenType.VBar:
            case TokenType.VBarEqual:
                return BinaryOperator.BitOr;
            case TokenType.Caret:
            case TokenType.CaretEqual:
                return BinaryOperator.BitXor;
            case TokenType.Amper:
            case TokenType.AmperEqual:
                return BinaryOperator.BitAnd;
            case TokenType.At: return BinaryOperator.MatMult;
            default: throw new Exception();
        }
    }
    
    private static HashSet<TokenType> _comparisonOps =
    [
        TokenType.DoubleEqual,
        TokenType.NotEqual,
        TokenType.Less,
        TokenType.LessEqual,
        TokenType.Greater,
        TokenType.GreaterEqual,
        TokenType.Is,
        TokenType.In,
        TokenType.Not,
    ];
    public static bool IsComparisonOp(this Token token) => _comparisonOps.Contains(token.Type);
    
    private static HashSet<TokenType> _augAssigns =
    [
        TokenType.PlusEqual,
        TokenType.MinusEqual,
        TokenType.StarEqual,
        TokenType.SlashEqual,
        TokenType.DoubleSlashEqual,
        TokenType.PercentEqual,
        TokenType.DoubleStarEqual,
        TokenType.AmperEqual,
        TokenType.VBarEqual,
        TokenType.CaretEqual,
        TokenType.LShiftEqual,
        TokenType.RShiftEqual,
    ];
    public static bool IsAugAssign(this Token token) => _augAssigns.Contains(token.Type);
    
    private static HashSet<TokenType> _unaryOps = [TokenType.Tilde,/* TokenType.Not,*/ TokenType.Plus, TokenType.Minus];
    public static bool IsUnaryOp(this Token token) => _unaryOps.Contains(token.Type);

    private static HashSet<TokenType> _binaryOps =
    [
        TokenType.Plus,
        TokenType.Minus,
        TokenType.Star,
        TokenType.Slash,
        TokenType.DoubleSlash,
        TokenType.Percent,
        // TokenType.DoubleStar,
        TokenType.LShift,
        TokenType.RShift,
        TokenType.Amper,
        TokenType.VBar,
        TokenType.Caret,
        TokenType.At,
    ];
    public static bool IsBinaryOp(this Token token) => _binaryOps.Contains(token.Type);
    
    public static int Precedence(this Token token)
    {
        switch (token.Type)
        {
            case TokenType.VBar: return 1;
            case TokenType.Caret: return 2;
            case TokenType.Amper: return 3;
            case TokenType.LShift:
            case TokenType.RShift:
                return 4;
            case TokenType.Plus:
            case TokenType.Minus:
                return 5;
            case TokenType.Star:
            case TokenType.Slash:
            case TokenType.DoubleSlash:
            case TokenType.Percent:
            case TokenType.At:
                return 6;
            default:
                throw new Exception($"Not a binary operator: {Enum.GetName(token.Type)}.");
        }
    }
}