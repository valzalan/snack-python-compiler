using System.Globalization;
using System.Numerics;
using PythonCompiler.Lexing;

namespace PythonCompiler.Parsing;

// Formal grammar:
// https://docs.python.org/3/reference/grammar.html

public class Parser
{
    private List<Token> _tokens = [];
    private int _pos;

    public List<Node> Parse(List<Token> tokens)
    {
        _tokens = tokens;
        _pos = 0;

        var body = new List<Node>();
        while (Peek().Type != TokenType.EndOfFile)
        {
            // blank lines
            //TODO: There are no blank newLines? THERE ARE. But there shouldn't be? Check sometime
            if (Match(TokenType.NewLine)) continue;
            body.Add(ParseStatement());
        }

        return body;
    }
    
    private Token Peek() => _tokens[_pos];
    private Token Previous() => _tokens[_pos - 1];
    private bool Check(params TokenType[] types) => types.Any(type => Peek().Type == type);
    private Token Advance() => _tokens[_pos++];
    
    private bool Match(TokenType type)
    {
        if (Check(type))
        {
            Advance();
            return true;
        }
        return false;
    }

    private Token Expect(TokenType type, string message)
    {
        if (Check(type)) return Advance();
        throw new Exception("Parse error: " + message);
    }

    private bool IsTerminated()
    {
        return Check(TokenType.NewLine, TokenType.EndOfFile, TokenType.Semicolon);
    }
    
    private void ExpectLineEnd(string message)
    {
        if (Check(TokenType.EndOfFile)) return;
        Expect(TokenType.NewLine, message);
    }

    private List<Node> ParseBlock()
    {
        Expect(TokenType.Colon, "expected ':'");
        if (Match(TokenType.NewLine))
        {
            Expect(TokenType.Indent, "expected an indented block");
            var body = new List<Node>();
            while (!Check(TokenType.Dedent, TokenType.EndOfFile))
            {
                // skip blank lines
                if (Match(TokenType.NewLine)) continue;
                body.Add(ParseStatement());
            }
            Expect(TokenType.Dedent, "expected dedent");
            return body;
        }
        else
        {
            // single-line suite: one or more simple statements separated by ';'
            var body = new List<Node>();
            do
            {
                body.Add(ParseStatement());
            } while (Match(TokenType.Semicolon) && !IsTerminated());

            ExpectLineEnd("expected end of line after statement");
            return body;
        }
    }
    
    private Node ParseStatement()
    {
        switch (Peek().Type)
        {
            case TokenType.If: return ParseIf();
            case TokenType.While: return ParseWhile();
            case TokenType.For: return ParseFor();
            case TokenType.Def: return ParseFunctionDef();
            case TokenType.Class: return ParseClassDef();
            case TokenType.Return: return ParseReturn();
            case TokenType.Pass: return ParseKeywordStatement(new Pass());
            case TokenType.Break: return ParseKeywordStatement(new Break());
            case TokenType.Continue: return ParseKeywordStatement(new Continue());
            case TokenType.Nonlocal: return ParseNonlocal();
            case TokenType.Global: return ParseGlobal();
            case TokenType.Import: return ParseImport();
            default: return ParseExprStatement();
        }
    }
    
    private Node ParseKeywordStatement(Node statement)
    {
        Advance();
        return statement;
    }

    private Node ParseExprStatement()
    {
        var first = ParseExpressionList();
        
        if (Peek().IsAugAssign())
        {
            var op = Advance().ToBinaryOperator();
            if (first is TupleLiteral) throw new Exception("Parse error: illegal target for augmented assignment.");
            ValidateTarget(first);
            return new AugAssign(first, op, ParseExpressionList());
        }
        
        if (Check(TokenType.Equal))
        {
            var exprs = new List<Node> { first };
            while (Match(TokenType.Equal)) exprs.Add(ParseExpressionList());
        
            var targets = exprs[..^1];
            foreach (var target in targets) ValidateTarget(target);
            return new Assign(targets, exprs[^1]);
        }
        
        //TODO: AnnAssign
        if (Check(TokenType.Colon)) throw new NotImplementedException();

        return first;
    }
    
    private void ValidateTargets(List<Node> elements)
    {
        if (elements.Count(e => e is Starred) > 1)
        {
            throw new SyntaxError("multiple starred expressions in assignment");
        }

        foreach (var e in elements)
        {
            ValidateTarget(e is Starred s ? s.Value : e);
        }
    }

    private void ValidateTarget(Node target)
    {
        switch (target)
        {
            case Name:
            case Attribute:
            case Subscript:
                return;
            case TupleLiteral tuple:
                ValidateTargets(tuple.Elements);
                return;
            case ListLiteral list:
                ValidateTargets(list.Elements);
                return;
            default:
                throw new SyntaxError($"cannot assign to {target}");
        }
    }
    
    private Nonlocal ParseNonlocal()
    {
        Expect(TokenType.Nonlocal, "expected 'nonlocal'");
        return new Nonlocal(ParseNameList());
    }

    private Global ParseGlobal()
    {
        Expect(TokenType.Global, "expected 'global'");
        return new Global(ParseNameList());
    }
    
    private List<string> ParseNameList()
    {
        var names = new List<string>();
        do
        {
            names.Add(Expect(TokenType.Identifier, "expected a name").Value);
        }
        while (Match(TokenType.Comma));
        return names;
    }
    
    private Import ParseImport()
    {
        Expect(TokenType.Import, "expected 'import'");
        var names = new List<Alias>();
        do
        {
            var name = ParseDottedName();
            var asName = Match(TokenType.As)
                ? Expect(TokenType.Identifier, "expected a name after 'as'").Value
                : null;
            names.Add(new Alias(name, asName));
        }
        while (Match(TokenType.Comma));
        return new Import(names);
    }

    private string ParseDottedName()
    {
        var name = Expect(TokenType.Identifier, "expected a module name").Value;
        while (Match(TokenType.Dot))
        {
            name += "." + Expect(TokenType.Identifier, "expected a name after '.'").Value;
        }
        return name;
    }
    
    private While ParseWhile()
    {
        Advance();
        var test = ParseExpression();
        var body = ParseBlock();
        if (Match(TokenType.Else))
        {
            return new While(test, body, ParseBlock());
        }
        return new While(test, body, []);
    }

    private For ParseFor()
    {
        Advance();
        var target = ParseTargetList();
        ValidateTarget(target);
        Expect(TokenType.In, "expected 'in'");
        var iter = ParseExpressionList();
        var body = ParseBlock();
        if (Match(TokenType.Else))
        {
            return new For(target, iter, body, ParseBlock());
        }
        return new For(target, iter, body, []);
    }

    private ClassDef ParseClassDef()
    {
        Advance();
        var name = Expect(TokenType.Identifier, "expected class name").Value;

        var bases = new List<Node>();
        if (Match(TokenType.LParen))
        {
            if (!Check(TokenType.RParen))
            {
                do
                {
                    bases.Add(ParseExpression());
                } while (Match(TokenType.Comma) && !Check(TokenType.RParen));
            }
            Expect(TokenType.RParen, "expected ')'");
        }

        var body = ParseBlock();
        return new ClassDef(name, bases, body);
    }
    
    private Node ParseAtom()
    {
        if (Match(TokenType.Number)) return ParseNumberLiteral(Previous());
        if (Check(TokenType.String))
        {
            var sb = "";
            while (Match(TokenType.String))
            {
                sb += Unquote(Previous().Value);
            }
            return new StringLiteral(sb);
        }
        if (Match(TokenType.True)) return new BoolLiteral(true);
        if (Match(TokenType.False)) return new BoolLiteral(false);
        if (Match(TokenType.None)) return new NoneLiteral();
        if (Match(TokenType.Identifier)) return new Name(Previous().Value);
        if (Match(TokenType.LBracket)) return ParseList();
        if (Match(TokenType.LBrace))
        {
            // Empty braces are an empty dict; there is no empty-set literal.
            if (Match(TokenType.RBrace)) return new DictLiteral([], []);
            if (Match(TokenType.DoubleStar)) return ParseDict(null, ParseBinaryExpression(0));

            var first = ParseStarExpression();
            if (!Match(TokenType.Colon)) return ParseSet(first);
            if (first is Starred) throw new SyntaxError("cannot use a starred expression in a dictionary key");
            return ParseDict(first, ParseExpression());
        }
        
        if (Match(TokenType.LParen))
        {
            if (Match(TokenType.RParen)) return new TupleLiteral([]);
            
            var first = ParseStarExpression();
            // Simple grouping
            if (Match(TokenType.RParen)) return first;

            var elements = new List<Node> { first };
            while (Match(TokenType.Comma) && !Check(TokenType.RParen))
            {
                elements.Add(ParseStarExpression());
            }
            Expect(TokenType.RParen, "expected ')'");
            return new TupleLiteral(elements);
        }

        var token = Peek();
        throw new Exception($"Parse error: unexpected {token.Type} at line {token.Line}, col {token.Column}");
    }

    private string Unquote(string value)
    {
        return value.StartsWith("\"\"\"") || value.StartsWith("'''")
            ? value[3..^3]
            : value[1..^1];
    }
    
    //TODO: arbitrarily large literals
    private Node ParseNumberLiteral(Token token)
    {
        var body = token.Value.Replace("_", "");

        if (body.EndsWith('j') || body.EndsWith('J'))
        {
            throw new NotImplementedException($"Complex numbers are not supported yet (line {token.Line}, col {token.Column})");
        }
        
        var radix = 10;
        if (body.StartsWith("0x") || body.StartsWith("0X"))
        {
            radix = 16; body = body[2..];
        }
        else if (body.StartsWith("0o") || body.StartsWith("0O"))
        {
            radix = 8;  body = body[2..];
        }
        else if (body.StartsWith("0b") || body.StartsWith("0B"))
        {
            radix = 2;  body = body[2..];
        }

        if (radix == 10 && (body.Contains('.') || body.Contains('e') || body.Contains('E')))
        {
            return new FloatLiteral(double.Parse(body, CultureInfo.InvariantCulture));
        }

        if (radix == 10 && body.Length > 1 && body[0] == '0')
        {
            throw new SyntaxError("leading zeros in decimal integer literals are not permitted");
        }

        var value = radix == 10
            ? BigInteger.Parse(body, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture)
            : ParseInBase(body, radix);

        if (value > long.MaxValue)
        {
            throw new SyntaxError($"integer literal too large (line {token.Line}, col {token.Column})");
        }

        return new IntLiteral((long)value);
    }

    private BigInteger ParseInBase(string digits, int radix)
    {
        var value = BigInteger.Zero;
        foreach (var c in digits)
        {
            var d = c <= '9' ? c - '0' : char.ToLowerInvariant(c) - 'a' + 10;
            if (d < 0 || d >= radix)
            {
                throw new SyntaxError($"invalid digit '{c}' in base-{radix} literal");
            }
            value = value * radix + d;
        }
        return value;
    }
    
    private Node ParseList()
    {
        // Empty list
        if (Check(TokenType.RBracket))
        {
            Advance();
            return new ListLiteral([]);
        }

        var first = ParseStarExpression();

        // List comprehension
        if (Check(TokenType.For))
        {
            var generators = ParseComprehensions();
            Expect(TokenType.RBracket, "expected ']'");
            return new ListComprehension(first, generators);
        }

        // Plain list
        var elements = new List<Node> { first };
        while (Match(TokenType.Comma) && !Check(TokenType.RBracket))
        {
            elements.Add(ParseStarExpression());
        }
        Expect(TokenType.RBracket, "expected ']'");
        return new ListLiteral(elements);
    }

    private List<Comprehension> ParseComprehensions()
    {
        var result = new List<Comprehension>();
        while (Match(TokenType.For))
        {
            var target = ParseTargetList();
            ValidateTarget(target);
            
            Expect(TokenType.In, "expected 'in'");
            
            var iterable = ParseOr();

            var ifs = new List<Node>();
            while (Match(TokenType.If))
            {
                ifs.Add(ParseOr());
            }
            
            result.Add(new Comprehension(target, iterable, ifs));
        }
        return result;
    }
    
    private Node ParseSet(Node first)
    {
        // Set comprehension
        if (Check(TokenType.For))
        {
            var generators = ParseComprehensions();
            Expect(TokenType.RBrace, "expected '}'");
            return new SetComprehension(first, generators);
        }

        // Plain set
        var elements = new List<Node> { first };
        while (Match(TokenType.Comma) && !Check(TokenType.RBrace))
        {
            elements.Add(ParseStarExpression());
        }

        Expect(TokenType.RBrace, "expected '}'");
        return new SetLiteral(elements);
    }
    
    private Node ParseDict(Node? firstKey, Node firstValue)
    {
        // Dict comprehension
        if (Check(TokenType.For))
        {
            if (firstKey == null) throw new SyntaxError("dict unpacking cannot be used in dict comprehension");
            var generators = ParseComprehensions();
            Expect(TokenType.RBrace, "expected '}'");
            return new DictComprehension(firstKey, firstValue, generators);
        }

        // Plain dict
        var keys = new List<Node?> { firstKey };
        var values = new List<Node> { firstValue };
        while (Match(TokenType.Comma) && !Check(TokenType.RBrace))
        {
            if (Match(TokenType.DoubleStar))
            {
                keys.Add(null);
                values.Add(ParseBinaryExpression(0));
                continue;
            }
            keys.Add(ParseExpression());
            Expect(TokenType.Colon, "expected ':' in dict entry");
            values.Add(ParseExpression());
        }

        Expect(TokenType.RBrace, "expected '}'");
        return new DictLiteral(keys, values);
    }
    
    private Node ParseUnaryExpression()
    {
        if (Peek().IsUnaryOp())
        {
            var op = Advance().ToUnaryOp();
            return new UnaryExpr(op, ParseUnaryExpression());
        }
        return ParsePower();
    }
    
    // The power operator has different precedence levels for left and right
    private Node ParsePower()
    {
        var primary = ParsePrimary();
        if (Match(TokenType.DoubleStar))
        {
            return new BinaryExpr(BinaryOperator.Pow, primary, ParseUnaryExpression());
        }
        return primary;
    }

    private Node ParsePrimary()
    {
        var expr = ParseAtom();
        while (true)
        {
            // Attribute
            if (Match(TokenType.Dot))
            {
                var name = Expect(TokenType.Identifier, "expected attribute name after '.'").Value;
                expr = new Attribute(expr, name);
                continue;
            }
            // Call
            if (Match(TokenType.LParen))
            {
                expr = ParseCall(expr);
                continue;
            }
            // Subscript
            if (Match(TokenType.LBracket))
            {
                var index = ParseSubscriptItem();
                Expect(TokenType.RBracket, "expected ']'");
                expr = new Subscript(expr, index);
                continue;
            }
            break;
        }

        return expr;
    }
    
    private Node ParseSubscriptItem()
    {
        Node? lower = null;
        if (!Check(TokenType.Colon) && !Check(TokenType.RBracket))
        {
            lower = ParseExpression();
        }
        
        if (!Match(TokenType.Colon))
        {
            if (lower == null) throw new SyntaxError("expected an expression in subscript");
            // Simple index case
            return lower;
        }
        
        Node? upper = null;
        if (!Check(TokenType.Colon) && !Check(TokenType.RBracket))
        {
            upper = ParseExpression();
        }
        
        Node? step = null;
        if (Match(TokenType.Colon) && !Check(TokenType.RBracket))
        {
            step = ParseExpression();
        }

        return new Slice(lower ?? new NoneLiteral(), upper ?? new NoneLiteral(), step ?? new NoneLiteral());
    }

    private Call ParseCall(Node func)
    {
        var arguments = new List<Node>();
        var keywords = new List<Keyword>();

        var keywordSeen = false;
        var doubleStarSeen = false;
        
        if (!Check(TokenType.RParen))
        {
            do
            {
                if (Match(TokenType.DoubleStar))
                {
                    keywords.Add(new Keyword(null, ParseExpression()));
                    keywordSeen = true;
                    doubleStarSeen = true;
                    continue;
                }

                var arg = ParseStarExpression();
                if (Peek().Type == TokenType.Equal)
                {
                    if (arg is Name name)
                    {
                        Advance();
                        var keywordName = name.Id;
                        var keywordValue = ParseExpression();
                        keywords.Add(new Keyword(keywordName, keywordValue));
                        keywordSeen = true;
                    }
                    else
                    {
                        throw new Exception("Syntax error: Keyword argument name must be an identifier");
                    }
                }
                else if (arg is Starred)
                {
                    if (doubleStarSeen) throw new SyntaxError("iterable argument unpacking follows keyword argument unpacking");
                    arguments.Add(arg);
                }
                else if(keywordSeen)
                {
                    throw new Exception("Syntax error: positional argument follows keyword argument.");
                }
                else
                {
                    arguments.Add(arg);
                }
            } while (Match(TokenType.Comma) && !Check(TokenType.RParen));
        }
        Expect(TokenType.RParen, "expected ')'");
        return new Call(func, arguments, keywords);
    }
    
    private Node ParseTargetList()
    {
        var first = Match(TokenType.Star) ? new Starred(ParsePrimary()) : ParsePrimary();
        if (!Check(TokenType.Comma)) return first;

        var elements = new List<Node> { first };
        while (Match(TokenType.Comma) && Peek().CanStartExpression())
        {
            elements.Add(Match(TokenType.Star) ? new Starred(ParsePrimary()) : ParsePrimary());
        }
        return new TupleLiteral(elements);
    }
    
    private Node ParseExpressionList()
    {
        var first = ParseStarExpression();
        if (!Check(TokenType.Comma))
        {
            if (first is Starred) throw new SyntaxError("can't use starred expression here.");
            return first;
        }

        var elements = new List<Node> { first };
        while (Match(TokenType.Comma) && Peek().CanStartExpression())
        {
            elements.Add(ParseStarExpression());
        }
        return new TupleLiteral(elements);
    }
    
    private Node ParseExpression()
    {
        var body = ParseOr();

        if (!Match(TokenType.If)) return body;

        var test = ParseOr();
        Expect(TokenType.Else, "expected 'else' in conditional expression");
        return new IfExpression(test, body, ParseExpression());
    }
    
    private Node ParseStarExpression()
    {
        if (!Match(TokenType.Star)) return ParseExpression();
        return new Starred(ParseBinaryExpression(0));
    }

    private Node ParseOr()
    {
        var left = ParseAnd();
        while (Match(TokenType.Or))
        {
            var right = ParseAnd();
            left = new BooleanExpr(BooleanOperator.Or, left, right);
        }
        return left;
    }

    private Node ParseAnd()
    {
        var left = ParseNot();
        while (Match(TokenType.And))
        {
            var right = ParseNot();
            left = new BooleanExpr(BooleanOperator.And, left, right);
        }
        return left;
    }

    private Node ParseNot()
    {
        if (Match(TokenType.Not))
        {
            return new UnaryExpr(UnaryOperator.Not, ParseNot());
        }
        return ParseComparison();
    }
    
    private Node ParseBinaryExpression(int minPrecedence)
    {
        var left = ParseUnaryExpression();
        
        while (Peek().IsBinaryOp())
        {
            var precedence = Peek().Precedence();
            if (precedence < minPrecedence) break;

            var op = Advance().ToBinaryOperator();
            var right = ParseBinaryExpression(precedence + 1);
            left = new BinaryExpr(op, left, right);
        }

        return left;
    }

    private Node ParseComparison()
    {
        var left = ParseBinaryExpression(0);
        
        if (!Peek().IsComparisonOp()) return left;

        var operators = new List<ComparisonOperator>();
        var comparators = new List<Node>();
        while (Peek().IsComparisonOp())
        {
            operators.Add(ParseComparisonOperator());
            comparators.Add(ParseBinaryExpression(0));
        }
        return new Compare(left, operators, comparators);
    }
    
    private ComparisonOperator ParseComparisonOperator()
    {
        var type = Advance().Type;
        switch (type)
        {
            case TokenType.DoubleEqual:  return ComparisonOperator.Eq;
            case TokenType.NotEqual:     return ComparisonOperator.NotEq;
            case TokenType.Less:         return ComparisonOperator.Lt;
            case TokenType.LessEqual:    return ComparisonOperator.LtE;
            case TokenType.Greater:      return ComparisonOperator.Gt;
            case TokenType.GreaterEqual: return ComparisonOperator.GtE;
            case TokenType.In:           return ComparisonOperator.In;
            case TokenType.Is:
                return Match(TokenType.Not) ? ComparisonOperator.IsNot : ComparisonOperator.Is;
            case TokenType.Not:
                Expect(TokenType.In, "expected 'in' after 'not'");
                return ComparisonOperator.NotIn;
            default:
                throw new Exception($"Not a comparison operator: {Enum.GetName(type)}.");
        }
    }
    
    private FunctionDef ParseFunctionDef()
    {
        Advance();
        var name = Expect(TokenType.Identifier, "expected function name").Value;

        Expect(TokenType.LParen, "expected '(' after function name");
        var parameters = ParseParameterList();
        Expect(TokenType.RParen, "expected ')'");
        
        var body = ParseBlock();
        return new FunctionDef(name, body, parameters);
    }
    
    private List<Parameter> ParseParameterList()
    {
        var parameters = new List<Parameter>();
        if (Check(TokenType.RParen)) return parameters;

        // keyword-only section
        var afterStar = false;
        var seenStar = false;
        var seenSlash = false;
        var seenVarArg = false;
        var seenPositionalDefault = false;

        do
        {
            // **kwargs — must be last
            if (Match(TokenType.DoubleStar))
            {
                var kwName = Expect(TokenType.Identifier, "expected name after '**'").Value;
                parameters.Add(new Parameter(kwName, ParameterKind.KwArg));
                Match(TokenType.Comma);
                break;
            }

            // '*' — *args, or a bare '*' opening the keyword-only section
            if (Match(TokenType.Star))
            {
                if (seenStar) throw new Exception("Syntax error: multiple '*' in parameter list.");
                seenStar = true;
                afterStar = true;

                if (Check(TokenType.Identifier))
                {
                    var varArgName = Advance().Value;
                    parameters.Add(new Parameter(varArgName, ParameterKind.VarArg));
                    seenVarArg = true;
                }
                continue;
            }

            // '/' — everything before it becomes positional-only
            if (Match(TokenType.Slash))
            {
                if (seenSlash) throw new Exception("Syntax error: multiple '/' in parameter list.");
                if (seenStar)  throw new Exception("Syntax error: '/' must appear before '*'.");
                if (parameters.Count == 0) throw new Exception("Syntax error: '/' with no preceding parameters.");
                seenSlash = true;
                foreach (var p in parameters) p.Kind = ParameterKind.PositionalOnly;
                continue;
            }

            // a named parameter (positional or keyword-only)
            var name = Expect(TokenType.Identifier, "expected parameter name").Value;
            var defaultValue = Match(TokenType.Equal) ? ParseExpression() : null;

            if (afterStar)
            {
                parameters.Add(new Parameter(name, ParameterKind.KeywordOnly, defaultValue));
            }
            else
            {
                if (defaultValue != null)
                {
                    seenPositionalDefault = true;
                }
                else if (seenPositionalDefault)
                {
                    throw new Exception("Syntax error: non-default parameter follows default parameter.");
                }
                parameters.Add(new Parameter(name, ParameterKind.Normal, defaultValue));
            }
        }
        while (Match(TokenType.Comma) && !Check(TokenType.RParen));

        // bare '*' must be followed by at least one keyword-only parameter
        if (seenStar && !seenVarArg && parameters.All(p => p.Kind != ParameterKind.KeywordOnly))
        {
            throw new Exception("Syntax error: named arguments must follow bare '*'.");
        }

        return parameters;
    }

    private If ParseIf()
    {
        Advance();
        var test = ParseExpression();
        var body = ParseBlock();
        if (Check(TokenType.Elif))
        {
            return new If(test, body, [ParseIf()]);
        }
        if (Match(TokenType.Else))
        {
            return new If(test, body, ParseBlock());
        }
        return new If(test, body, []);
    }

    private Return ParseReturn()
    {
        Advance();
        return new Return(IsTerminated() ? null : ParseExpressionList());
    }
}