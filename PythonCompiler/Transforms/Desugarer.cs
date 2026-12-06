using PythonCompiler.Parsing;
using Attribute = PythonCompiler.Parsing.Attribute;

namespace PythonCompiler.Transforms;

public class Desugarer
{
    private List<Node> _insertTarget;
    
    private int _tempCounter;
    private string CreateNewTargetName() => $"?compTemp{_tempCounter++}";

    private int _funcCounter;
    private string CreateNewFuncName() => $"?compFunc{_funcCounter++}";

    private string _currentClassName;
    private string _firstArgName;
    
    public List<Node> RewriteBody(List<Node> body)
    {
        var result = new List<Node>();
        foreach (var node in body)
        {
            _insertTarget = result;
            result.Add(RewriteStatement(node));
        }
        return result;
    }
    
    public Node RewriteStatement(Node node)
    {
        switch (node)
        {
            case Assign a:
                a.Value = RewriteExpression(a.Value);
                return a;
            case AugAssign a:
                a.Value = RewriteExpression(a.Value);
                return a;
            case Return r:
                if (r.Value != null) r.Value = RewriteExpression(r.Value);
                return r;
            case If i:
                //TODO: Insert target might be wrong for this case?
                i.Test = RewriteExpression(i.Test);
                i.Body = RewriteBody(i.Body);
                i.ElseBody = RewriteBody(i.ElseBody);
                return i;
            case While w:
                //TODO: Re-eval semantics lost here?
                w.Test = RewriteExpression(w.Test);
                w.Body = RewriteBody(w.Body);
                w.ElseBody = RewriteBody(w.ElseBody);
                return w;
            case For f:
                f.Iter = RewriteExpression(f.Iter);
                f.Body = RewriteBody(f.Body);
                f.ElseBody = RewriteBody(f.ElseBody);
                return f;
            case FunctionDef fn:
                foreach (var p in fn.Parameters)
                {
                    if (p.Default != null) p.Default = RewriteExpression(p.Default);
                }
                _firstArgName = fn.Parameters.FirstOrDefault()?.Name;
                fn.Body = RewriteBody(fn.Body);
                return fn;
            case ClassDef c:
                _currentClassName = c.Name;
                for (var k = 0; k < c.Bases.Count; k++)
                {
                    c.Bases[k] = RewriteExpression(c.Bases[k]);
                }
                //TODO: Comprehension scope shouldn't see class vars?
                c.Body = RewriteBody(c.Body);
                return c;
            case Pass:
            case Break:
            case Continue:
            case Global:
            case Nonlocal:
                return node;
            default:
                // Console.WriteLine($"(Desugarer) CHECK: Implicitly handled node type: {node.GetType()}");
                return RewriteExpression(node);
        }
    }

    public Node RewriteExpression(Node node)
    {
        switch (node)
        {
            case UnaryExpr u:
                u.Operand = RewriteExpression(u.Operand);
                return u;
            case BinaryExpr b:
                b.Left = RewriteExpression(b.Left);
                b.Right = RewriteExpression(b.Right);
                return b;
            case BooleanExpr b:
                b.Left = RewriteExpression(b.Left);
                b.Right = RewriteExpression(b.Right);
                return b;
            case Compare c:
                c.Left = RewriteExpression(c.Left);
                for (var i = 0; i < c.Comparators.Count; i++)
                {
                    c.Comparators[i] = RewriteExpression(c.Comparators[i]);
                }
                return c;
            case IfExpression i:
                i.Test = RewriteExpression(i.Test);
                i.Body = RewriteExpression(i.Body);
                i.OrElse = RewriteExpression(i.OrElse);
                return i;
            case Call c:
                c.Func = RewriteExpression(c.Func);
                for (var i = 0; i < c.Args.Count; i++)
                {
                    c.Args[i] = RewriteExpression(c.Args[i]);
                }
                for (var i = 0; i < c.Keywords.Count; i++)
                {
                    c.Keywords[i] = (Keyword) RewriteExpression(c.Keywords[i]);
                }

                // TODO: We might have to store the actual class in a hidden variable like cpython does with __class__. There ARE scenarios where this approach fails.
                if (c.Func is Name { Id: "super" } && c.Args.Count == 0)
                {
                    c.Args.Add(new Name(_currentClassName));
                    c.Args.Add(new Name(_firstArgName));
                }
                return c;
            // TODO: Evaluating the hoisted list comp before the other args with possible side effects can cause problems!!!!
            case Keyword k:
                k.Value = RewriteExpression(k.Value);
                return k;
            case Attribute a:
                a.Value = RewriteExpression(a.Value);
                return a;
            case Subscript s:
                s.Value = RewriteExpression(s.Value);
                s.Slice = RewriteExpression(s.Slice);
                return s;
            //TODO: Is this needed here? For the general class later, yes?
            // case Comprehension c:
            //     c.Target = RewriteExpression(c.Target);
            //     c.Iterable = RewriteExpression(c.Iterable);
            //     for (var i = 0; i < c.Ifs.Count; i++)
            //     {
            //         c.Ifs[i] = RewriteExpression(c.Ifs[i]);
            //     }
            //     return c;
            case ListComprehension listComp:
            {
                var temp = new Name(CreateNewTargetName());
                _insertTarget.AddRange(DesugarListComprehension(temp, listComp));
                return temp;
            }
            case SetComprehension setComp:
            {
                var temp = new Name(CreateNewTargetName());
                _insertTarget.AddRange(DesugarSetComprehension(temp, setComp));
                return temp;
            }
            case DictComprehension dictComp:
            {
                var temp = new Name(CreateNewTargetName());
                _insertTarget.AddRange(DesugarDictComprehension(temp, dictComp));
                return temp;
            }
            case ListLiteral l:
                for (var i = 0; i < l.Elements.Count; i++)
                {
                    l.Elements[i] = RewriteExpression(l.Elements[i]);
                }
                return l;
            case SetLiteral s:
                for (var i = 0; i < s.Elements.Count; i++)
                {
                    s.Elements[i] = RewriteExpression(s.Elements[i]);
                }
                return s;
            case DictLiteral d:
                for (var i = 0; i < d.Keys.Count; i++)
                {
                    if (d.Keys[i] != null)
                    {
                        d.Keys[i] = RewriteExpression(d.Keys[i]!);
                    }
                    d.Values[i] = RewriteExpression(d.Values[i]);
                }
                return d;
            case TupleLiteral t:
                for (var i = 0; i < t.Elements.Count; i++)
                {
                    t.Elements[i] = RewriteExpression(t.Elements[i]);
                }
                return t;
            default:
                // Console.WriteLine($"(Desugarer) CHECK: default case handled node type: {node.GetType()}");
                return node;
        }
    }
    
    // Most common placement of listComps:
    // - RHS of assignment: result = [f(x) for x in items]
    // - Function arguments: sum([...]), max(...), dict(...) etc.
    // - Return statements: return [row for row in rows if row.active]
    // - Inside other collection literals / nested comps: [[...] for ... ] or flattening [x for row in grid for x in row]
    // - Loop iterables and conditions: for item in [x for x in xs if pred(x)]:
    
    // NOTE: Comprehensions have their own scope:
    // - Should generally do inline rewrites and rename the target to something that is not a valid python id (eg.: "._listComp0" or "_comp$0").
    //   We also have to rename the targets inside the comprehensions, so it's not that simple.
    // - In class bodies we will have to synthesize a nested function instead, because the comp shouldn't be able to read class variables?
    
    // TODO: These could be refactored maybe, have lots of common parts
    private List<Node> DesugarListComprehension(Node target, ListComprehension listComp)
    {
        var list = new Name(CreateNewTargetName());
        var paramName = CreateNewTargetName();
        
        Node body = new Call(new Attribute(list, "append"), [listComp.Element]);
        
        for (var i = listComp.Generators.Count - 1; i >= 0; i--)
        {
            var generator = listComp.Generators[i];
            for (var j = generator.Ifs.Count - 1; j >= 0; j--)
            {
                body = new If(generator.Ifs[j], [body]);
            }
            var iter = i == 0 ? new Name(paramName) : generator.Iterable;
            body = new For(generator.Target, iter, [body]);
        }

        var funcBody = new List<Node>
        {
            new Assign(list, new ListLiteral()),
            body,
            new Return(list)
        };

        var funcName = CreateNewFuncName();
        var outerIterable = listComp.Generators[0].Iterable;
        return
        [
            new FunctionDef(funcName, funcBody, [new Parameter(paramName)]),
            new Assign(target, new Call(new Name(funcName), [outerIterable]))
        ];
    }
    
    private List<Node> DesugarSetComprehension(Node target, SetComprehension setComp)
    {
        var set = new Name(CreateNewTargetName());
        var paramName = CreateNewTargetName();
        
        Node body = new Call(new Attribute(set, "add"), [setComp.Element]);
        
        for (var i = setComp.Generators.Count - 1; i >= 0; i--)
        {
            var generator = setComp.Generators[i];
            for (var j = generator.Ifs.Count - 1; j >= 0; j--)
            {
                body = new If(generator.Ifs[j], [body]);
            }
            var iter = i == 0 ? new Name(paramName) : generator.Iterable;
            body = new For(generator.Target, iter, [body]);
        }

        var funcBody = new List<Node>
        {
            new Assign(set, new SetLiteral()),
            body,
            new Return(set)
        };

        var funcName = CreateNewFuncName();
        var outerIterable = setComp.Generators[0].Iterable;
        return
        [
            new FunctionDef(funcName, funcBody, [new Parameter(paramName)]),
            new Assign(target, new Call(new Name(funcName), [outerIterable]))
        ];
    }
    
    private List<Node> DesugarDictComprehension(Node target, DictComprehension dictComp)
    {
        var dict = new Name(CreateNewTargetName());
        var paramName = CreateNewTargetName();
        
        Node body = new Assign(new Subscript(dict, dictComp.KeyExpr), dictComp.ValueExpr);
        
        for (var i = dictComp.Generators.Count - 1; i >= 0; i--)
        {
            var generator = dictComp.Generators[i];
            for (var j = generator.Ifs.Count - 1; j >= 0; j--)
            {
                body = new If(generator.Ifs[j], [body]);
            }
            var iter = i == 0 ? new Name(paramName) : generator.Iterable;
            body = new For(generator.Target, iter, [body]);
        }
    
        var funcBody = new List<Node>
        {
            new Assign(dict, new DictLiteral()),
            body,
            new Return(dict)
        };
    
        var funcName = CreateNewFuncName();
        var outerIterable = dictComp.Generators[0].Iterable;
        return
        [
            new FunctionDef(funcName, funcBody, [new Parameter(paramName)]),
            new Assign(target, new Call(new Name(funcName), [outerIterable]))
        ];
    }
}