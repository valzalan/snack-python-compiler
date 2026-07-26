using PythonCompiler.Ast;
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
    private bool Check(TokenType type) => Peek().Type == type;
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

    private void ExpectLineEnd(string message)
    {
        if (Check(TokenType.EndOfFile)) return;
        Expect(TokenType.NewLine, message);
    }
   
    //TODO: Could remove if we did flags enum instead?
    // private Token Expect(TokenType[] types, string message)
    // {
    //     foreach (var type in types)
    //     {
    //         if (Check(type)) return Advance();
    //     }
    //     throw new Exception("Parse error: " + message);
    // }
    
    private Statement ParseStatement()
    {
        return ParseAssign();
    }

    private Expression ParseExpression()
    {
        var current = Peek().Type;
        if (IsAtom(current))
        {
            return ParseAtom();
        }

        if (IsUnaryOp(current))
        {
            return ParseUnary();
        }

        throw new NotImplementedException();
    }
    
    private Expression ParseAtom()
    {
        if (Match(TokenType.Number)) return new IntLiteral(int.Parse(Previous().Value));
        // if (Match(TokenType.Identifier)) return new NameExpr(Previous().Value);
        throw new Exception("Parse error");
    }

    private Expression ParseUnary()
    {
        var op = ParseUnaryOp();
        var operand = ParseExpression();
        return new UnaryExpression(op, operand);
    }

    private UnaryOperator ParseUnaryOp()
    {
        var type = Advance().Type;
        switch (type)
        {
            case TokenType.Plus: return UnaryOperator.Add;
            case TokenType.Minus: return UnaryOperator.Sub;
            case TokenType.Not: return UnaryOperator.Not;
            case TokenType.Tilde: return UnaryOperator.Invert;
            default: throw new Exception();
        }
    }
    
    private AssignStatement ParseAssign()
    {
        var target = Expect(TokenType.Identifier, "");
        Expect(TokenType.Equal, "");
        var expr = ParseExpression();
        ExpectLineEnd("");
        return new AssignStatement(target.Value, expr);
    }
    
    private FunctionDef ParseFunctionDef()
    {
        return null;
    }

    private IfStatement ParseIf()
    {
        return null;
    }

    private ReturnStatement ParseReturn()
    {
        return null;
    }
    
    private bool IsAtom(TokenType type) => _atoms.Contains(type);
    
    private HashSet<TokenType> _atoms = [
        TokenType.Identifier,
        TokenType.Number,
        TokenType.String,
        TokenType.None,
        TokenType.True,
        TokenType.False
    ];

    private bool IsUnaryOp(TokenType type) => _unaryOps.Contains(type);

    private HashSet<TokenType> _unaryOps = [TokenType.Tilde, TokenType.Not, TokenType.Plus, TokenType.Minus];
}