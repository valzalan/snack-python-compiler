using System.Text.RegularExpressions;

namespace PythonCompiler.Lexing;

public class Lexer
{
    public List<Token> Tokenize(string code)
    {
        var tokens = new List<Token>();
        var pos = 0;
        var line = 0;
        var column = 0;

        while (pos < code.Length)
        {
            if (code[pos] == '\n')
            {
                line++;
                pos++;
                column = 0;
                continue;
            }

            if (code[pos] == ' ')
            {
                pos++;
                column++;
                continue;
            }
            
            var matched = false;
            foreach (var pair in _rules)
            {
                var match = pair.Value.Match(code, pos);
                if (match.Success)
                {
                    tokens.Add(new Token(pair.Key, match.Value, line, column));
                    pos += match.Length;
                    column += match.Length;
                    matched = true;
                    break;
                }
            }

            if (!matched)
            {
                throw new Exception($"Unexpected character '{code[pos]}' at line: {line}, pos: {pos}, col: {column}.");
            }
        }
        return tokens;
    }
    
    private Dictionary<TokenType, Regex> _rules = new()
    {
        {TokenType.Identifier, new Regex(@"\G[A-Za-z_][A-Za-z0-9_]*")},
        {TokenType.Keyword, new Regex(@"\G\b(?:continue|nonlocal|finally|assert|except|global|import|lambda|return|False|async|await|break|class|raise|while|yield|None|True|elif|else|from|pass|with|and|def|del|for|not|try|as|if|in|is|or)\b")},
        {TokenType.Number, new Regex(@"\G\d+(\.\d+)?")},
        {TokenType.String, new Regex(@"\G""[^""\n]*""")},
        
        {TokenType.LessEqual, new Regex(@"\G<=")},
        {TokenType.LShiftEqual, new Regex(@"\G<<=")},
        {TokenType.LShift, new Regex(@"\G<<")},
        {TokenType.Less, new Regex(@"\G<")},
        
        {TokenType.GreaterEqual, new Regex(@"\G>=")},
        {TokenType.RShiftEqual, new Regex(@"\G>>=")},
        {TokenType.RShift, new Regex(@"\G>>")},
        {TokenType.Greater, new Regex(@"\G>")},
        
        {TokenType.ColonEqual, new Regex(@"\G:=")},
        {TokenType.Colon, new Regex(@"\G:")},
        
        {TokenType.Arrow, new Regex(@"\G->")},
        {TokenType.MinusEqual, new Regex(@"\G-=")},
        {TokenType.Minus, new Regex(@"\G-")},
        
        {TokenType.PlusEqual, new Regex(@"\G\+=")},
        {TokenType.Plus, new Regex(@"\G\+")},
        
        {TokenType.StarEqual, new Regex(@"\G\*=")},
        {TokenType.DoubleStarEqual, new Regex(@"\G\*\*=")},
        {TokenType.DoubleStar, new Regex(@"\G\*\*")},
        {TokenType.Star, new Regex(@"\G\*")},
        
        {TokenType.DoubleEqual, new Regex(@"\G==")},
        {TokenType.Equal, new Regex(@"\G=")},
        
        {TokenType.NotEqual, new Regex(@"\G!=")},
        {TokenType.Exclamation, new Regex(@"\G!")},
        
        {TokenType.DoubleSlashEqual, new Regex(@"\G//=")},
        {TokenType.DoubleSlash, new Regex(@"\G//")},
        {TokenType.SlashEqual, new Regex(@"\G/=")},
        {TokenType.Slash, new Regex(@"\G/")},
        
        {TokenType.PercentEqual, new Regex(@"\G%=")},
        {TokenType.Percent, new Regex(@"\G%")},

        {TokenType.AmperEqual, new Regex(@"\G&=")},
        {TokenType.Amper, new Regex(@"\G&")},

        {TokenType.VBarEqual, new Regex(@"\G\|=")},
        {TokenType.VBar, new Regex(@"\G\|")},

        {TokenType.CaretEqual, new Regex(@"\G\^=")},
        {TokenType.Caret, new Regex(@"\G\^")},

        {TokenType.AtEqual, new Regex(@"\G@=")},
        {TokenType.At, new Regex(@"\G@")},
        
        {TokenType.Ellipsis, new Regex(@"\G\.\.\.")},
        {TokenType.Dot, new Regex(@"\G\.")},
        
        {TokenType.LParen, new Regex(@"\G\(")},
        {TokenType.RParen, new Regex(@"\G\)")},
        {TokenType.LBracket, new Regex(@"\G\[")},
        {TokenType.RBracket, new Regex(@"\G]")},
        {TokenType.Comma, new Regex(@"\G,")},
        {TokenType.Semicolon, new Regex(@"\G;")},
        {TokenType.LBrace, new Regex(@"\G{")},
        {TokenType.RBrace, new Regex(@"\G}")},
        {TokenType.Tilde, new Regex(@"\G~")},
        
    };
    
    private static Dictionary<string, Keyword> _keywords = new()
    {
        {"False", Keyword.False},
        {"await", Keyword.Await},
        {"else", Keyword.Else},
        {"import", Keyword.Import},
        {"pass", Keyword.Pass},
        {"None", Keyword.None},
        {"break", Keyword.Break},
        {"except", Keyword.Except},
        {"in", Keyword.In},
        {"True", Keyword.True},
        {"class", Keyword.Class},
        {"finally", Keyword.Finally},
        {"is", Keyword.Is},
        {"return", Keyword.Return},
        {"and", Keyword.And},
        {"continue", Keyword.Continue},
        {"for", Keyword.For},
        {"lambda", Keyword.Lambda},
        {"try", Keyword.Try},
        {"as", Keyword.As},
        {"def", Keyword.Def},
        {"from", Keyword.From},
        {"while", Keyword.While},
        {"assert", Keyword.Assert},
        {"del", Keyword.Del},
        {"global", Keyword.Global},
        {"not", Keyword.Not},
        {"with", Keyword.With},
        {"async", Keyword.Async},
        {"elif", Keyword.Elif},
        {"if", Keyword.If},
        {"or", Keyword.Or},
        {"yield", Keyword.Yield},
        {"raise", Keyword.Raise},
        {"nonlocal", Keyword.Nonlocal},
    };
}