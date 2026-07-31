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
        var first = ParseExpression();
        
        if (Peek().IsAugAssign())
        {
            var op = Advance().ToBinaryOperator();
            ValidateTarget(first);
            return new AugAssignStatement(first, op, ParseExpression());
        }
        
        if (Check(TokenType.Equal))
        {
            var exprs = new List<Expression> { first };
            while (Match(TokenType.Equal)) exprs.Add(ParseExpression());
        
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
        if (target is not NameExpression)
        {
            throw new Exception($"Parse error: cannot assign to this expression.");
        }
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
        var target = ParseExpression();
        ValidateTarget(target);
        Expect(TokenType.In, "expected 'in'");
        var iter = ParseExpression();
        var body = ParseBlock();
        if (Match(TokenType.Else))
        {
            return new ForStatement(target, iter, body, ParseBlock());
        }
        return new ForStatement(target, iter, body, []);
    }

    private Statement ParseClassDef()
    {
        return null;
    }
    
    private Expression ParseAtom()
    {
        if (Match(TokenType.Number))     return ParseNumberLiteral(Previous());
        if (Match(TokenType.String))     return new StringLiteral(Unquote(Previous().Value));
        if (Match(TokenType.True))       return new BoolLiteral(true);
        if (Match(TokenType.False))      return new BoolLiteral(false);
        if (Match(TokenType.None))       return new NoneLiteral();
        if (Match(TokenType.Identifier)) return new NameExpression(Previous().Value);
        
        //TODO: Tuple
        if (Match(TokenType.LParen))
        {
            var inner = ParseExpression();
            Expect(TokenType.RParen, "expected ')'");
            return inner;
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
        var atom = ParseAtom();
        if (Match(TokenType.DoubleStar))
        {
            return new BinaryExpression(BinaryOperator.Pow, atom, ParseUnaryExpression());
        }
        return atom;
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
        return null;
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
        return new ReturnStatement(IsTerminated() ? null : ParseExpression());
    }
}