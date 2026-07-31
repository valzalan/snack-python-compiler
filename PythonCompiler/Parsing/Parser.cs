using System.Globalization;
using PythonCompiler.Lexing;

namespace PythonCompiler.Parsing;

// Formal grammar:
// https://docs.python.org/3/reference/grammar.html

public class Parser
{
    private List<Token> _tokens = [];
    private int _pos;

    public Module Parse(List<Token> tokens)
    {
        _tokens = tokens;
        _pos = 0;

        var body = new List<Statement>();
        while (Peek().Type != TokenType.EndOfFile)
        {
            // blank lines
            //TODO: There are no blank newLines?
            if (Match(TokenType.NewLine)) continue;
            body.Add(ParseStatement());
        }

        return new Module("main", body);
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

    private List<Statement> ParseBlock()
    {
        Expect(TokenType.Colon, "expected ':'");
        if (Match(TokenType.NewLine))
        {
            Expect(TokenType.Indent, "expected an indented block");
            var body = new List<Statement>();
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
            var body = new List<Statement>();
            do
            {
                body.Add(ParseStatement());
            } while (Match(TokenType.Semicolon) && !IsTerminated());

            ExpectLineEnd("expected end of line after statement");
            return body;
        }
    }
    
    private Statement ParseStatement()
    {
        switch (Peek().Type)
        {
            case TokenType.If: return ParseIf();
            case TokenType.While: return ParseWhile();
            case TokenType.For: return ParseFor();
            case TokenType.Def: return ParseFunctionDef();
            case TokenType.Class: return ParseClassDef();
            case TokenType.Return: return ParseReturn();
            case TokenType.Pass: return ParseKeywordStatement(new PassStatement());
            case TokenType.Break: return ParseKeywordStatement(new BreakStatement());
            case TokenType.Continue: return ParseKeywordStatement(new ContinueStatement());
            case TokenType.Nonlocal: return ParseNonlocal();
            case TokenType.Global: return ParseGlobal();
            default: return ParseExprStatement();
        }
    }
    
    private Statement ParseKeywordStatement(Statement statement)
    {
        Advance();
        return statement;
    }

    private Statement ParseExprStatement()
    {
        var first = ParseExpressionList();
        
        if (Peek().IsAugAssign())
        {
            var op = Advance().ToBinaryOperator();
            if (first is TupleLiteral) throw new Exception("Parse error: illegal target for augmented assignment.");
            ValidateTarget(first);
            return new AugAssignStatement(first, op, ParseExpressionList());
        }
        
        if (Check(TokenType.Equal))
        {
            var exprs = new List<Expression> { first };
            while (Match(TokenType.Equal)) exprs.Add(ParseExpressionList());
        
            var targets = exprs[..^1];
            foreach (var target in targets) ValidateTarget(target);
            return new AssignStatement(targets, exprs[^1]);
        }
        
        //TODO: AnnAssign
        if (Check(TokenType.Colon)) throw new NotImplementedException();
        
        return new ExpressionStatement(first);
    }

    private void ValidateTarget(Expression target)
    {
        if (target is NameExpression) return;
        if (target is AttributeExpression) return;
        if (target is SubscriptExpression) return;
        if (target is TupleLiteral tuple)
        {
            foreach (var element in tuple.Elements) ValidateTarget(element);
            return;
        }
        throw new Exception("Parse error: cannot assign to this expression.");
    }
    
    private Statement ParseNonlocal()
    {
        Expect(TokenType.Nonlocal, "expected 'nonlocal'");
        return new NonlocalStatement(ParseNameList());
    }

    private Statement ParseGlobal()
    {
        Expect(TokenType.Global, "expected 'global'");
        return new GlobalStatement(ParseNameList());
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
    
    private Statement ParseWhile()
    {
        Advance();
        var test = ParseExpression();
        var body = ParseBlock();
        if (Match(TokenType.Else))
        {
            return new WhileStatement(test, body, ParseBlock());
        }
        return new WhileStatement(test, body, []);
    }

    private Statement ParseFor()
    {
        Advance();
        var target = ParseExpressionList();
        ValidateTarget(target);
        Expect(TokenType.In, "expected 'in'");
        var iter = ParseExpressionList();
        var body = ParseBlock();
        if (Match(TokenType.Else))
        {
            return new ForStatement(target, iter, body, ParseBlock());
        }
        return new ForStatement(target, iter, body, []);
    }

    private Statement ParseClassDef()
    {
        Advance();
        var name = Expect(TokenType.Identifier, "expected class name").Value;

        var bases = new List<Expression>();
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
    
    private Expression ParseAtom()
    {
        if (Match(TokenType.Number))     return ParseNumberLiteral(Previous());
        if (Match(TokenType.String))     return new StringLiteral(Unquote(Previous().Value));
        if (Match(TokenType.True))       return new BoolLiteral(true);
        if (Match(TokenType.False))      return new BoolLiteral(false);
        if (Match(TokenType.None))       return new NoneLiteral();
        if (Match(TokenType.Identifier)) return new NameExpression(Previous().Value);
        if (Match(TokenType.LBracket))   return ParseList();
        if (Match(TokenType.LBrace))
        {
            // Empty braces are an empty dict; there is no empty-set literal.
            if (Match(TokenType.RBrace)) return new DictLiteral([], []);
            var first = ParseExpression();
            return Check(TokenType.Colon) ? ParseDict(first) : ParseSet(first);
        }
        
        if (Match(TokenType.LParen))
        {
            if (Match(TokenType.RParen)) return new TupleLiteral([]);
            
            var first = ParseExpression();
            // Simple grouping
            if (Match(TokenType.RParen)) return first;

            var elements = new List<Expression> { first };
            while (Match(TokenType.Comma) && !Check(TokenType.RParen))
            {
                elements.Add(ParseExpression());
            }
            Expect(TokenType.RParen, "expected ')'");
            return new TupleLiteral(elements);
        }

        var token = Peek();
        throw new Exception($"Parse error: unexpected {token.Type} at line {token.Line}, col {token.Column}");
    }

    private string Unquote(string value) => value[1..^1];
    
    private Expression ParseNumberLiteral(Token token)
    {
        if (token.Value.Contains('.'))
        {
            return new FloatLiteral(double.Parse(token.Value, CultureInfo.InvariantCulture));
        }
        return new IntLiteral(int.Parse(token.Value, CultureInfo.InvariantCulture));
    }
    
    private Expression ParseList()
    {
        var elements = new List<Expression>();
        if (!Check(TokenType.RBracket))
        {
            do
            {
                elements.Add(ParseExpression());
            } while (Match(TokenType.Comma) && !Check(TokenType.RBracket));
        }
        Expect(TokenType.RBracket, "expected ']'");
        return new ListLiteral(elements);
    }
    
    private Expression ParseSet(Expression first)
    {
        var elements = new List<Expression> { first };

        while (Match(TokenType.Comma) && !Check(TokenType.RBrace))
        {
            elements.Add(ParseExpression());
        }

        Expect(TokenType.RBrace, "expected '}'");
        return new SetLiteral(elements);
    }
    
    private Expression ParseDict(Expression firstKey)
    {
        var keys = new List<Expression> { firstKey };
        var values = new List<Expression>();

        Expect(TokenType.Colon, "expected ':' in dict entry");
        values.Add(ParseExpression());

        while (Match(TokenType.Comma) && !Check(TokenType.RBrace))
        {
            keys.Add(ParseExpression());
            Expect(TokenType.Colon, "expected ':' in dict entry");
            values.Add(ParseExpression());
        }

        Expect(TokenType.RBrace, "expected '}'");
        return new DictLiteral(keys, values);
    }
    
    private Expression ParseUnaryExpression()
    {
        if (Peek().IsUnaryOp())
        {
            var op = Advance().ToUnaryOp();
            return new UnaryExpression(op, ParseUnaryExpression());
        }
        return ParsePower();
    }
    
    // The power operator has different precedence levels for left and right
    private Expression ParsePower()
    {
        var primary = ParsePrimary();
        if (Match(TokenType.DoubleStar))
        {
            return new BinaryExpression(BinaryOperator.Pow, primary, ParseUnaryExpression());
        }
        return primary;
    }

    private Expression ParsePrimary()
    {
        var expr = ParseAtom();
        while (true)
        {
            // Attribute
            if (Match(TokenType.Dot))
            {
                var name = Expect(TokenType.Identifier, "expected attribute name after '.'").Value;
                expr = new AttributeExpression(expr, name);
                continue;
            }
            // Call
            if (Match(TokenType.LParen))
            {
                var arguments = new List<Expression>();
                if (!Check(TokenType.RParen))
                {
                    do
                    {
                        arguments.Add(ParseExpression());
                    } while (Match(TokenType.Comma) && !Check(TokenType.RParen));
                }
                Expect(TokenType.RParen, "expected ')'");
                expr = new CallExpression(expr, arguments);
                continue;
            }
            // Subscript
            if (Match(TokenType.LBracket))
            {
                var index = ParseExpressionList();
                Expect(TokenType.RBracket, "expected ']'");
                expr = new SubscriptExpression(expr, index);
                continue;
            }
            break;
        }

        return expr;
    }
    
    private Expression ParseExpressionList()
    {
        var first = ParseExpression();
        if (!Check(TokenType.Comma)) return first;

        var elements = new List<Expression> { first };
        while (Match(TokenType.Comma) && Peek().CanStartExpression())
        {
            elements.Add(ParseExpression());
        }
        return new TupleLiteral(elements);
    }
    
    private Expression ParseExpression() => ParseBoolean(0);
    
    private Expression ParseBoolean(int minPrecedence)
    {
        var left = ParseNot();
        
        while (Peek().IsBooleanOperator())
        {
            var precedence = Peek().Precedence();
            if (precedence < minPrecedence) break;

            var op = Advance().ToBooleanOperator();
            var right = ParseBoolean(precedence + 1);
            left = new BooleanExpression(op, [left, right]);
        }

        return left;
    }

    private Expression ParseNot()
    {
        if (Match(TokenType.Not))
        {
            return new UnaryExpression(UnaryOperator.Not, ParseNot());
        }
        return ParseComparison();
    }
    
    private Expression ParseBinaryExpression(int minPrecedence)
    {
        var left = ParseUnaryExpression();
        
        while (Peek().IsBinaryOp())
        {
            var precedence = Peek().Precedence();
            if (precedence < minPrecedence) break;

            var op = Advance().ToBinaryOperator();
            var right = ParseBinaryExpression(precedence + 1);
            left = new BinaryExpression(op, left, right);
        }

        return left;
    }

    private Expression ParseComparison()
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
        return new CompareExpression(left, operators, comparators);
    }
    
    private ComparisonOperator ParseComparisonOperator()
    {
        var type = Advance().Type;
        switch (type)
        {
            case TokenType.DoubleEqual:  return ComparisonOperator.Equal;
            case TokenType.NotEqual:     return ComparisonOperator.NotEqual;
            case TokenType.Less:         return ComparisonOperator.Less;
            case TokenType.LessEqual:    return ComparisonOperator.LessOrEqual;
            case TokenType.Greater:      return ComparisonOperator.Greater;
            case TokenType.GreaterEqual: return ComparisonOperator.GreaterOrEqual;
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

        var varArg = parameters.FirstOrDefault(p => p.Kind == ParameterKind.VarArg);
        var kwArg  = parameters.FirstOrDefault(p => p.Kind == ParameterKind.KwArg);

        var body = ParseBlock();
        return new FunctionDef(name, parameters, varArg, kwArg, body);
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
            Expression? defaultValue = Match(TokenType.Equal) ? ParseExpression() : null;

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

    private IfStatement ParseIf()
    {
        Advance();
        var test = ParseExpression();
        var body = ParseBlock();
        if (Check(TokenType.Elif))
        {
            return new IfStatement(test, body, [ParseIf()]);
        }
        if (Match(TokenType.Else))
        {
            return new IfStatement(test, body, ParseBlock());
        }
        return new IfStatement(test, body, []);
    }

    private ReturnStatement ParseReturn()
    {
        Advance();
        return new ReturnStatement(IsTerminated() ? null : ParseExpressionList());
    }
}