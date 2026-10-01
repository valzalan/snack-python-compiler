using PythonCompiler.Lexing;

namespace PythonCompiler.Parsing;

public static class Extensions
{
    public static UnaryOperator ToUnaryOp(this Token token)
    {
        return token.Type switch
        {
            TokenType.Plus => UnaryOperator.UAdd,
            TokenType.Minus => UnaryOperator.USub,
            TokenType.Tilde => UnaryOperator.Invert,
            _ => throw new Exception($"Not a unary operator: {Enum.GetName(token.Type)}.")
        };
    }
    
    public static BinaryOperator ToBinaryOperator(this Token token)
    {
        return token.Type switch
        {
            TokenType.Plus or TokenType.PlusEqual => BinaryOperator.Add,
            TokenType.Minus or TokenType.MinusEqual => BinaryOperator.Sub,
            TokenType.Star or TokenType.StarEqual => BinaryOperator.Mult,
            TokenType.Slash or TokenType.SlashEqual => BinaryOperator.Div,
            TokenType.DoubleSlash or TokenType.DoubleSlashEqual => BinaryOperator.FloorDiv,
            TokenType.Percent or TokenType.PercentEqual => BinaryOperator.Mod,
            TokenType.DoubleStar or TokenType.DoubleStarEqual => BinaryOperator.Pow,
            TokenType.LShift or TokenType.LShiftEqual => BinaryOperator.LShift,
            TokenType.RShift or TokenType.RShiftEqual => BinaryOperator.RShift,
            TokenType.VBar or TokenType.VBarEqual => BinaryOperator.BitOr,
            TokenType.Caret or TokenType.CaretEqual => BinaryOperator.BitXor,
            TokenType.Amper or TokenType.AmperEqual => BinaryOperator.BitAnd,
            TokenType.At => BinaryOperator.MatMult,
            _ => throw new Exception($"Can't convert to binary operator: {Enum.GetName(token.Type)}.")
        };
    }
    
    public static bool IsComparisonOp(this Token token)
    {
        return token.Type
            is TokenType.DoubleEqual
            or TokenType.NotEqual
            or TokenType.Less
            or TokenType.LessEqual
            or TokenType.Greater
            or TokenType.GreaterEqual
            or TokenType.Is
            or TokenType.In
            or TokenType.Not;
    }

    public static bool IsAugAssign(this Token token)
    {
        return token.Type
            is TokenType.PlusEqual
            or TokenType.MinusEqual
            or TokenType.StarEqual
            or TokenType.SlashEqual
            or TokenType.DoubleSlashEqual
            or TokenType.PercentEqual
            or TokenType.DoubleStarEqual
            or TokenType.AmperEqual
            or TokenType.VBarEqual
            or TokenType.CaretEqual
            or TokenType.LShiftEqual
            or TokenType.RShiftEqual;
    }

    public static bool IsUnaryOp(this Token token) => token.Type is TokenType.Tilde or TokenType.Plus or TokenType.Minus;

    public static bool IsBinaryOp(this Token token)
    {
        return token.Type
            is TokenType.Plus
            or TokenType.Minus
            or TokenType.Star
            or TokenType.Slash
            or TokenType.DoubleSlash
            or TokenType.Percent
            // TokenType.DoubleStar
            or TokenType.LShift
            or TokenType.RShift
            or TokenType.Amper
            or TokenType.VBar
            or TokenType.Caret
            or TokenType.At;
    }

    public static int Precedence(this Token token)
    {
        return token.Type switch
        {
            TokenType.VBar or TokenType.Or => 1,
            TokenType.Caret or TokenType.And => 2,
            TokenType.Amper => 3,
            TokenType.LShift or TokenType.RShift => 4,
            TokenType.Plus or TokenType.Minus => 5,
            TokenType.Star or TokenType.Slash or TokenType.DoubleSlash or TokenType.Percent or TokenType.At => 6,
            _ => throw new Exception($"Not a binary operator: {Enum.GetName(token.Type)}.")
        };
    }

    public static bool IsBooleanOperator(this Token token) => token.Type is TokenType.And or TokenType.Or;

    public static BooleanOperator ToBooleanOperator(this Token token)
    {
        return token.Type switch
        {
            TokenType.And => BooleanOperator.And,
            TokenType.Or => BooleanOperator.Or,
            _ => throw new Exception("Not a boolean operator")
        };
    }

    public static bool CanStartExpression(this Token token)
    {
        return token.Type
            is TokenType.Number 
            or TokenType.String 
            or TokenType.True 
            or TokenType.False
            or TokenType.None 
            or TokenType.Identifier
            or TokenType.LParen 
            or TokenType.LBracket 
            or TokenType.LBrace
            or TokenType.Plus 
            or TokenType.Minus 
            or TokenType.Tilde 
            or TokenType.Not
            or TokenType.Star;
    }
}