using PythonCompiler.Parsing;
using Attribute = PythonCompiler.Parsing.Attribute;

namespace PythonCompiler.SemanticAnalysis;

public abstract class AstVisitor
{
    protected void VisitNodes(List<Node> nodes)
    {
        foreach (var node in nodes)
        {
            VisitNode(node);
        }
    }

    public virtual void VisitNode(Node node)
    {
        switch (node)
        {
            // Roots
            // case AstModule module:
                // VisitModule(module);
                // break;

            // Statements
            case Assign assign:
                VisitAssign(assign);
                break;
            case AugAssign augAssign:
                VisitAugAssign(augAssign);
                break;
            case ClassDef classDef:
                VisitClassDef(classDef);
                break;
            case FunctionDef functionDef:
                VisitFunctionDef(functionDef);
                break;
            case Parameter parameter:
                VisitParameter(parameter);
                break;
            case If ifStmt:
                VisitIf(ifStmt);
                break;
            case While whileStmt:
                VisitWhile(whileStmt);
                break;
            case For forStmt:
                VisitFor(forStmt);
                break;
            case Return returnStmt:
                VisitReturn(returnStmt);
                break;
            case Pass pass:
                VisitPass(pass);
                break;
            case Break breakStmt:
                VisitBreak(breakStmt);
                break;
            case Continue continueStmt:
                VisitContinue(continueStmt);
                break;
            case Global global:
                VisitGlobal(global);
                break;
            case Nonlocal nonlocal:
                VisitNonlocal(nonlocal);
                break;
            case Import import:
                VisitImport(import);
                break;

            // Expressions
            case Name name:
                VisitName(name);
                break;
            case Attribute attribute:
                VisitAttribute(attribute);
                break;
            case Subscript subscript:
                VisitSubscript(subscript);
                break;
            case Starred starred:
                VisitStarred(starred);
                break;
            case Slice slice:
                VisitSlice(slice);
                break;
            case Call call:
                VisitCall(call);
                break;
            case Keyword keyword:
                VisitKeyword(keyword);
                break;
            case UnaryExpr unaryExpr:
                VisitUnaryExpr(unaryExpr);
                break;
            case BinaryExpr binaryExpr:
                VisitBinaryExpr(binaryExpr);
                break;
            case BooleanExpr booleanExpr:
                VisitBooleanExpr(booleanExpr);
                break;
            case Compare compare:
                VisitCompare(compare);
                break;
            case IfExpression ifExpr:
                VisitIfExpression(ifExpr);
                break;
            case Comprehension comprehension:
                VisitComprehension(comprehension);
                break;
            case ListComprehension listComprehension:
                VisitListComprehension(listComprehension);
                break;

            // Literals
            case NoneLiteral noneLiteral:
                VisitNoneLiteral(noneLiteral);
                break;
            case BoolLiteral boolLiteral:
                VisitBoolLiteral(boolLiteral);
                break;
            case StringLiteral stringLiteral:
                VisitStringLiteral(stringLiteral);
                break;
            case FloatLiteral floatLiteral:
                VisitFloatLiteral(floatLiteral);
                break;
            case IntLiteral intLiteral:
                VisitIntLiteral(intLiteral);
                break;
            case ListLiteral listLiteral:
                VisitListLiteral(listLiteral);
                break;
            case SetLiteral setLiteral:
                VisitSetLiteral(setLiteral);
                break;
            case DictLiteral dictLiteral:
                VisitDictLiteral(dictLiteral);
                break;
            case TupleLiteral tupleLiteral:
                VisitTupleLiteral(tupleLiteral);
                break;

            default:
                throw new ArgumentOutOfRangeException(nameof(node), node.GetType().Name, "Unhandled AST node type.");
        }
    }
    
    // Roots
    // public virtual void VisitModule(AstModule module)
    // {
    //     VisitNodes(module.Body);
    // }

    // Statements

    public virtual void VisitAssign(Assign assign)
    {
        VisitNodes(assign.Targets);
        VisitNode(assign.Value);
    }

    public virtual void VisitAugAssign(AugAssign augAssign)
    {
        VisitNode(augAssign.Target);
        VisitNode(augAssign.Value);
    }

    public virtual void VisitClassDef(ClassDef classDef)
    {
        VisitNodes(classDef.Bases);
        VisitNodes(classDef.Body);
    }

    public virtual void VisitFunctionDef(FunctionDef functionDef)
    {
        foreach (var parameter in functionDef.Parameters)
        {
            VisitNode(parameter);
        }
       
        VisitNodes(functionDef.Body);
    }

    public virtual void VisitParameter(Parameter parameter)
    {
        if (parameter.Default != null)
        {
            VisitNode(parameter.Default);
        }
    }

    public virtual void VisitIf(If ifStmt)
    {
        VisitNode(ifStmt.Test);
        VisitNodes(ifStmt.Body);
        VisitNodes(ifStmt.ElseBody);
    }

    public virtual void VisitWhile(While whileStmt)
    {
        VisitNode(whileStmt.Test);
        VisitNodes(whileStmt.Body);
        VisitNodes(whileStmt.ElseBody);
    }

    public virtual void VisitFor(For forStmt)
    {
        VisitNode(forStmt.Target);
        VisitNode(forStmt.Iter);
        VisitNodes(forStmt.Body);
        VisitNodes(forStmt.ElseBody);
    }

    public virtual void VisitReturn(Return returnNode)
    {
        if (returnNode.Value != null)
        {
            VisitNode(returnNode.Value);
        }
    }

    public virtual void VisitPass(Pass pass)
    {
    }

    public virtual void VisitBreak(Break breakStmt)
    {
    }

    public virtual void VisitContinue(Continue continueStmt)
    {
    }

    public virtual void VisitGlobal(Global global)
    {
    }

    public virtual void VisitNonlocal(Nonlocal nonlocal)
    {
    }

    public virtual void VisitImport(Import import)
    {
    }
    
    // Expressions

    public virtual void VisitName(Name name)
    {
    }

    public virtual void VisitAttribute(Attribute attribute)
    {
        VisitNode(attribute.Value);
    }

    public virtual void VisitSubscript(Subscript subscript)
    {
        VisitNode(subscript.Value);
        VisitNode(subscript.Slice);
    }

    public virtual void VisitSlice(Slice slice)
    {
        VisitNode(slice.Start);
        VisitNode(slice.Stop);
        VisitNode(slice.Step);
    }

    public virtual void VisitCall(Call call)
    {
        VisitNode(call.Func);
        VisitNodes(call.Args);
        foreach (var keyword in call.Keywords)
        {
            VisitNode(keyword);
        }
    }

    public virtual void VisitStarred(Starred starred)
    {
        VisitNode(starred.Value);
    }
    
    public virtual void VisitKeyword(Keyword keyword)
    {
        VisitNode(keyword.Value);
    }

    public virtual void VisitUnaryExpr(UnaryExpr unaryExpr)
    {
        VisitNode(unaryExpr.Operand);
    }

    public virtual void VisitBinaryExpr(BinaryExpr binaryExpr)
    {
        VisitNode(binaryExpr.Left);
        VisitNode(binaryExpr.Right);
    }

    public virtual void VisitBooleanExpr(BooleanExpr booleanExpr)
    {
        VisitNode(booleanExpr.Left);
        VisitNode(booleanExpr.Right);
    }

    public virtual void VisitCompare(Compare compare)
    {
        VisitNode(compare.Left);
        VisitNodes(compare.Comparators);
    }
    
    public virtual void VisitIfExpression(IfExpression ifExpression)
    {
        VisitNode(ifExpression.Test);
        VisitNode(ifExpression.Body);
        VisitNode(ifExpression.OrElse);
    }

    public virtual void VisitComprehension(Comprehension comprehension)
    {
        VisitNode(comprehension.Target);
        VisitNode(comprehension.Iterable);
        VisitNodes(comprehension.Ifs);
    }

    public virtual void VisitListComprehension(ListComprehension listComprehension)
    {
        VisitNode(listComprehension.Element);
        foreach (var generator in listComprehension.Generators)
        {
            VisitNode(generator);
        }
    }

    // Literals

    public virtual void VisitNoneLiteral(NoneLiteral noneLiteral)
    {
    }

    public virtual void VisitBoolLiteral(BoolLiteral boolLiteral)
    {
    }

    public virtual void VisitStringLiteral(StringLiteral stringLiteral)
    {
    }

    public virtual void VisitFloatLiteral(FloatLiteral floatLiteral)
    {
    }

    public virtual void VisitIntLiteral(IntLiteral intLiteral)
    {
    }

    public virtual void VisitListLiteral(ListLiteral listLiteral)
    {
        VisitNodes(listLiteral.Elements);
    }

    public virtual void VisitSetLiteral(SetLiteral setLiteral)
    {
        VisitNodes(setLiteral.Elements);
    }

    public virtual void VisitDictLiteral(DictLiteral dictLiteral)
    {
        VisitNodes(dictLiteral.Keys.OfType<Node>().ToList());
        VisitNodes(dictLiteral.Values);
    }

    public virtual void VisitTupleLiteral(TupleLiteral tupleLiteral)
    {
        VisitNodes(tupleLiteral.Elements);
    }
}