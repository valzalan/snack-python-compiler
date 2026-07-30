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

        var indents = new Stack<int>();
        indents.Push(0);
        var atLineStart = true;

        while (pos < code.Length)
        {
            if (atLineStart)
            {
                var scan = pos;
                var width = 0;
                while (scan < code.Length && (code[scan] == ' ' || code[scan] == '\t'))
                {
                    width += code[scan] == '\t' ? 8 - width % 8 : 1;
                    scan++;
                }
                
                var blank = scan >= code.Length || code[scan] == '\n' || code[scan] == '\r';
                if (!blank)
                {
                    if (width > indents.Peek())
                    {
                        indents.Push(width);
                        tokens.Add(new Token(TokenType.Indent, null, line, column));
                    }
                    else
                    {
                        while (width < indents.Peek())
                        {
                            indents.Pop();
                            tokens.Add(new Token(TokenType.Dedent, null, line, column));
                        }

                        if (width != indents.Peek())
                        {
                            throw new Exception($"Unindent does not match any outer indentation level at line: {line}.");
                        }
                    }
                }

                column += scan - pos;
                pos = scan;
                atLineStart = false;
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
                    matched = true;
                    if (pair.Key == TokenType.NewLine)
                    {
                        pos += match.Length;
                        column = 0;
                        line++;
                        atLineStart = true;
                    }
                    else
                    {
                        pos += match.Length;
                        column += match.Length;
                    }
                    break;
                }
            }

            if (!matched)
            {
                throw new Exception($"Unexpected character '{code[pos]}' at line: {line}, pos: {pos}, col: {column}.");
            }
        }
        
        while (indents.Peek() > 0)
        {
            indents.Pop();
            tokens.Add(new Token(TokenType.Dedent, null, line, column));
        }

        tokens.Add(new Token(TokenType.EndOfFile, null, line, column));

        return tokens;
    }
    
    private Dictionary<TokenType, Regex> _rules = new()
    {
        // {TokenType.Keyword, new Regex(@"\G\b(?:continue|nonlocal|finally|assert|except|global|import|lambda|return|False|async|await|break|class|raise|while|yield|None|True|elif|else|from|pass|with|and|def|del|for|not|try|as|if|in|is|or)\b")},
        {TokenType.Continue, new Regex(@"\Gcontinue")},
        {TokenType.Nonlocal, new Regex(@"\Gnonlocal")},
        {TokenType.Finally, new Regex(@"\Gfinally")},
        {TokenType.Assert, new Regex(@"\Gassert")},
        {TokenType.Except, new Regex(@"\Gexcept")},
        {TokenType.Global, new Regex(@"\Gglobal")},
        {TokenType.Import, new Regex(@"\Gimport")},
        {TokenType.Lambda, new Regex(@"\Glambda")},
        {TokenType.Return, new Regex(@"\Greturn")},
        {TokenType.False, new Regex(@"\GFalse")},
        {TokenType.Async, new Regex(@"\Gasync")},
        {TokenType.Await, new Regex(@"\Gawait")},
        {TokenType.Break, new Regex(@"\Gbreak")},
        {TokenType.Class, new Regex(@"\Gclass")},
        {TokenType.Raise, new Regex(@"\Graise")},
        {TokenType.While, new Regex(@"\Gwhile")},
        {TokenType.Yield, new Regex(@"\Gyield")},
        {TokenType.None, new Regex(@"\GNone")},
        {TokenType.True, new Regex(@"\GTrue")},
        {TokenType.Elif, new Regex(@"\Gelif")},
        {TokenType.Else, new Regex(@"\Gelse")},
        {TokenType.From, new Regex(@"\Gfrom")},
        {TokenType.Pass, new Regex(@"\Gpass")},
        {TokenType.With, new Regex(@"\Gwith")},
        {TokenType.And, new Regex(@"\Gand")},
        {TokenType.Def, new Regex(@"\Gdef")},
        {TokenType.Del, new Regex(@"\Gdel")},
        {TokenType.For, new Regex(@"\Gfor")},
        {TokenType.Not, new Regex(@"\Gnot")},
        {TokenType.Try, new Regex(@"\Gtry")},
        {TokenType.As, new Regex(@"\Gas")},
        {TokenType.If, new Regex(@"\Gif")},
        {TokenType.In, new Regex(@"\Gin")},
        {TokenType.Is, new Regex(@"\Gis")},
        {TokenType.Or, new Regex(@"\Gor")},
        
        {TokenType.Identifier, new Regex(@"\G[A-Za-z_][A-Za-z0-9_]*")},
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
        {TokenType.NewLine, new Regex(@"\G\r?\n")},
    };
}