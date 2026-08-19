using System.Text.RegularExpressions;

namespace PythonCompiler.Lexing;

public class Lexer
{
    private string _code;
    private List<Token> _tokens = [];
    private int _pos;
    private int _line;
    private int _column;
    
    public List<Token> Tokenize(string code)
    {
        _code = code;

        var indents = new Stack<int>();
        indents.Push(0);
        var atLineStart = true;
        
        var bracketDepth = 0;
        
        while (_pos < code.Length)
        {
            // Indent & dedent handling
            if (atLineStart)
            {
                var scan = _pos;
                var width = 0;
                while (scan < code.Length && (code[scan] == ' ' || code[scan] == '\t'))
                {
                    width += code[scan] == '\t' ? 8 - width % 8 : 1;
                    scan++;
                }
                
                var blank = scan >= code.Length || code[scan] == '\n' || code[scan] == '\r' || code[scan] == '#';
                if (blank)
                {
                    _pos = scan;
                    ConsumeUntil(true, '\n');
                    continue;
                }
                
                if (width > indents.Peek())
                {
                    indents.Push(width);
                    EmitToken(TokenType.Indent);
                }
                else
                {
                    while (width < indents.Peek())
                    {
                        indents.Pop();
                        EmitToken(TokenType.Dedent);
                    }

                    if (width != indents.Peek())
                    {
                        throw new Exception("IndentationError: unindent does not match any outer indentation level");
                    }
                }
                    
                _column += scan - _pos;
                _pos = scan;
                atLineStart = false;
                continue;
            }
            
            // Skip white spaces mid-line, after indents have been generated
            if (Match(' ', '\t')) continue;
            
            // Comments
            if (Match('#'))
            {
                ConsumeUntil(false, '\n');
                continue;
            }
            
            // Line continuation
            if (Match('\\'))
            {
                Match('\r');
                if (Match('\n')) continue;
                throw new SyntaxError("unexpected character after line continuation character");
            }

            var matched = false;
            foreach (var pair in _rules)
            {
                var match = pair.Value.Match(code, _pos);
                if (match.Success)
                {
                    matched = true;

                    if (IsOpeningBracket(pair.Key))
                    {
                        bracketDepth++;
                    }
                    else if (IsClosingBracket(pair.Key) && bracketDepth > 0)
                    {
                        bracketDepth--;
                    }
                    
                    if (pair.Key == TokenType.NewLine)
                    {
                        if (bracketDepth == 0)
                        {
                            EmitToken(pair.Key, match.Value);
                            atLineStart = true;
                        }
                        _line++;
                        _column = 0;
                    }
                    else
                    {
                        EmitToken(pair.Key, match.Value);
                        // String tokens can contain multiple newlines
                        var newLines = match.Value.Count(c => c == '\n');
                        if (newLines > 0)
                        {
                            _line += newLines;
                            _column = match.Length - (match.Value.LastIndexOf('\n') + 1);
                        }
                        else
                        {
                            _column += match.Length;
                        }
                    }
                    
                    _pos += match.Length;
                    break;
                }
            }

            if (!matched)
            {
                throw new SyntaxError($"Unexpected character '{code[_pos]}' at line: {_line}, pos: {_pos}, col: {_column}.");
            }
        }

        if (bracketDepth > 0)
        {
            throw new SyntaxError("Unexpected EOF: unclosed bracket.");
        }
        
        while (indents.Peek() > 0)
        {
            indents.Pop();
            EmitToken(TokenType.Dedent);
        }

        EmitToken(TokenType.EndOfFile);

        return _tokens;
    }

    private void ConsumeUntil(bool include, params char[] chars)
    {
        var charSet = new HashSet<char>(chars);
        while (_pos < _code.Length && !charSet.Contains(_code[_pos]))
        {
            Advance();
        }
        if (include && _pos < _code.Length)
        {
            Advance();
        }
    }

    private void Advance()
    {
        if (_code[_pos] == '\n')
        {
            _column = 0;
            _line++;
        }
        else
        {
            _column++;
        }
        _pos++;
    }
    
    private bool Match(params char[] chars)
    {
        foreach (var c in chars)
        {
            if (_pos < _code.Length && _code[_pos] == c)
            {
                Advance();
                return true;
            }
        }
        return false;
    }

    private void EmitToken(TokenType type, string value = null)
    {
        _tokens.Add(new Token(type, value, _line, _column));
    }
    
    private bool IsOpeningBracket(TokenType token) => token is TokenType.LParen or TokenType.LBracket or TokenType.LBrace;
    private bool IsClosingBracket(TokenType token) => token is TokenType.RParen or TokenType.RBracket or TokenType.RBrace;
    
    private Dictionary<TokenType, Regex> _rules = new()
    {
        // {TokenType.Keyword, new Regex(@"\G\b(?:continue|nonlocal|finally|assert|except|global|import|lambda|return|False|async|await|break|class|raise|while|yield|None|True|elif|else|from|pass|with|and|def|del|for|not|try|as|if|in|is|or)\b")},
        {TokenType.Continue, new Regex(@"\Gcontinue\b")},
        {TokenType.Nonlocal, new Regex(@"\Gnonlocal\b")},
        {TokenType.Finally, new Regex(@"\Gfinally\b")},
        {TokenType.Assert, new Regex(@"\Gassert\b")},
        {TokenType.Except, new Regex(@"\Gexcept\b")},
        {TokenType.Global, new Regex(@"\Gglobal\b")},
        {TokenType.Import, new Regex(@"\Gimport\b")},
        {TokenType.Lambda, new Regex(@"\Glambda\b")},
        {TokenType.Return, new Regex(@"\Greturn\b")},
        {TokenType.False, new Regex(@"\GFalse\b")},
        {TokenType.Async, new Regex(@"\Gasync\b")},
        {TokenType.Await, new Regex(@"\Gawait\b")},
        {TokenType.Break, new Regex(@"\Gbreak\b")},
        {TokenType.Class, new Regex(@"\Gclass\b")},
        {TokenType.Raise, new Regex(@"\Graise\b")},
        {TokenType.While, new Regex(@"\Gwhile\b")},
        {TokenType.Yield, new Regex(@"\Gyield\b")},
        {TokenType.None, new Regex(@"\GNone\b")},
        {TokenType.True, new Regex(@"\GTrue\b")},
        {TokenType.Elif, new Regex(@"\Gelif\b")},
        {TokenType.Else, new Regex(@"\Gelse\b")},
        {TokenType.From, new Regex(@"\Gfrom\b")},
        {TokenType.Pass, new Regex(@"\Gpass\b")},
        {TokenType.With, new Regex(@"\Gwith\b")},
        {TokenType.And, new Regex(@"\Gand\b")},
        {TokenType.Def, new Regex(@"\Gdef\b")},
        {TokenType.Del, new Regex(@"\Gdel\b")},
        {TokenType.For, new Regex(@"\Gfor\b")},
        {TokenType.Not, new Regex(@"\Gnot\b")},
        {TokenType.Try, new Regex(@"\Gtry\b")},
        {TokenType.As, new Regex(@"\Gas\b")},
        {TokenType.If, new Regex(@"\Gif\b")},
        {TokenType.In, new Regex(@"\Gin\b")},
        {TokenType.Is, new Regex(@"\Gis\b")},
        {TokenType.Or, new Regex(@"\Gor\b")},
        
        {TokenType.Identifier, new Regex(@"\G[A-Za-z_][A-Za-z0-9_]*")},
        
        {TokenType.Number, new Regex(@"\G(?:
            0[xX] (?:_?[0-9a-fA-F])+             # hex:     0xFF
            | 0[oO] (?:_?[0-7])+                 # octal:   0o17
            | 0[bB] (?:_?[01])+                  # binary:  0b1010
            | (?:[0-9](?:_?[0-9])*               # integer part (1, 1_000)
              (?: \. (?:[0-9](?:_?[0-9])*)? )?   # optional fraction (5., 5.25)
            | \. [0-9](?:_?[0-9])*)              # leading-dot float (.5)
            (?: [eE][+-]? [0-9](?:_?[0-9])* )?   # optional exponent (e10, e-3)
            [jJ]?                                # optional imaginary suffix (3j)
        )", RegexOptions.IgnorePatternWhitespace)},
        
        // \x22: double-quote
        {TokenType.String, new Regex(@"\G(?:
            \x22\x22\x22(?:\\[\s\S]|[^\\])*?\x22\x22\x22      # triple quoted double quote
            |'''(?:\\[\s\S]|[^\\])*?'''                       # triple quoted single quote
            |\x22(?:\\[^\n]|[^\x22\\\n])*\x22                 # double quotes
            |'(?:\\[^\n]|[^'\\\n])*'                          # single quotes
        )", RegexOptions.IgnorePatternWhitespace)},
        
        //TODO: Do these also need the \b?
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