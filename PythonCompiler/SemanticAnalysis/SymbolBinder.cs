using PythonCompiler.Parsing;

namespace PythonCompiler.SemanticAnalysis;

public class SymbolBinder
{
    private Scope _scope;

    public void Bind(Module module)
    {
        _scope = module.Scope;

        VisitNodes(module.Body);

        foreach (var func in module.Functions)
        {
            Bind(func);
        }

        foreach (var cls in module.Classes)
        {
            Bind(cls);
        }
    }

    public void Bind(Class cls)
    {
        foreach (var method in cls.Methods.Values)
        {
            Bind(method);
        }

        foreach (var nestedCls in cls.NestedClasses)
        {
            Bind(nestedCls);
        }
    }

    public void Bind(Function function)
    {
        _scope = function.Scope;

        foreach (var paramName in function.ParameterNames)
        {
            _scope.GetOrCreate(paramName);
        }

        VisitNodes(function.Body);
        
        foreach (var func in function.NestedFunctions)
        {
            Bind(func);
        }

        foreach (var cls in function.Classes)
        {
            Bind(cls);
        }
    }

    //TODO:????
    // private bool TryGetOrCreateSymbol(Name name, out Symbol symbol)
    // {
    //     // switch (name.Ctx)
    //     // {
    //     //     case Ast.Load:
    //     //         return _scope.TryGetSymbol(name.Id, out symbol);
    //     //     case Ast.Store:
    //     //         symbol = _scope.GetOrCreate(name.Id);
    //     //         return true;
    //     //     default:
    //     //         //TODO: Del.
    //     //         throw new NotImplementedException();
    //     // }
    // }
    
    //TODO:????
    // private void BindNames(Node node)
    // {
    //     var names = node.CollectNames();
    //     foreach (var name in names)
    //     {
    //         if (TryGetOrCreateSymbol(name, out var symbol) && _scope.IsNonlocal(symbol))
    //         {
    //             _scope.Capture(symbol);
    //         }
    //     }
    // }
    
    private void BindTarget(Node target)
    {
        switch (target)
        {
            case Name name:
                var symbol = _scope.GetOrCreate(name.Id);
                if (_scope.IsNonlocal(symbol))
                {
                    _scope.Capture(symbol);
                }
                break;

            // Unpacking: a, b = ...  /  [a, b] = ...
            case Parsing.Tuple tuple:
                foreach (var element in tuple.Elements) BindTarget(element);
                break;
            case List list:
                foreach (var element in list.Elements) BindTarget(element);
                break;

            // a.b = ...   -> 'a' is LOADED, not stored
            case Parsing.Attribute attribute:
                BindLoad(attribute.Value);
                break;

            // a[i] = ...  -> 'a' and 'i' are LOADED, not stored
            case Subscript subscript:
                BindLoad(subscript.Value);
                BindLoad(subscript.Slice);
                break;

            // case Starred starred:
        }
    }
    
    private void BindLoad(Node node)
    {
        foreach (var name in AstExtensions.CollectNames(node))
        {
            if (_scope.TryGetSymbol(name.Id, out var symbol) && _scope.IsNonlocal(symbol))
            {
                _scope.Capture(symbol);
            }
        }
    }
    
    public void VisitNodes(List<Node> nodes)
    {
        foreach (var node in nodes)
        {
            VisitNode(node);
        }
    }

    public void VisitNode(Node node)
    {
        switch (node)
        {
            case Assign assign:
                Visit(assign);
                break;
            case AugAssign augAssign:
                Visit(augAssign);
                break;
            // case Break breakNode:
            //     Visit(breakNode);
            //     break;
            case Call call:
                Visit(call);
                break;
            case ClassDef classDef:
                Visit(classDef);
                break;
            // case Continue continueNode:
            //     Visit(continueNode);
            //     break;
            case For forNode:
                Visit(forNode);
                break;
            case FunctionDef functionDef:
                Visit(functionDef);
                break;
            case Global global:
                Visit(global);
                break;
            case If ifNode:
                Visit(ifNode);
                break;
            case Nonlocal nonlocal:
                Visit(nonlocal);
                break;
            case Return ret:
                Visit(ret);
                break;
            case While whileNode:
                Visit(whileNode);
                break;
            // case Expr expr:
            //     Visit(expr);
            //     break;
        }
    }

    private void Visit(Assign assign)
    {
        BindLoad(assign.Value);
        foreach (var target in assign.Targets)
        {
            BindTarget(target);
        }
    }

    private void Visit(AugAssign augAssign)
    {
        // x += 1: the target is both loaded and stored; GetOrCreate covers the binding.
        BindLoad(augAssign.Value);
        BindTarget(augAssign.Target);
    }

    private void Visit(Call call)
    {
        //TODO:!!!
    }
    
    // public override void Visit(Expr expr)
    // {
    //     BindLoad(expr.Value);
    // }

    private void Visit(For forNode)
    {
        BindLoad(forNode.Iter);
        BindTarget(forNode.Target);
        VisitNodes(forNode.Body);
        VisitNodes(forNode.ElseBody);
    }

    private void Visit(If ifNode)
    {
        BindLoad(ifNode.Test);
        VisitNodes(ifNode.Body);
        VisitNodes(ifNode.ElseBody);
    }

    private void Visit(While whileNode)
    {
        BindLoad(whileNode.Test);
        VisitNodes(whileNode.Body);
        VisitNodes(whileNode.ElseBody);
    }

    private void Visit(Return ret)
    {
        BindLoad(ret.Value);
    }
    
    // public override void Visit(Assign assign)
    // {
    //     BindNames(assign);
    // }
    //
    // public override void Visit(AugAssign augAssign)
    // {
    //     BindNames(augAssign);
    // }
    //
    // public override void Visit(Expr expr)
    // {
    //     BindNames(expr);
    // }
    //
    // public override void Visit(For forNode)
    // {
    //     BindNames(forNode);
    //     VisitNodes(forNode.Body);
    //     VisitNodes(forNode.OrElse);
    // }
    //
    // public override void Visit(If ifNode)
    // {
    //     BindNames(ifNode);
    //     VisitNodes(ifNode.Body);
    //     VisitNodes(ifNode.OrElse);
    // }
    //
    // public override void Visit(While whileNode)
    // {
    //     BindNames(whileNode);
    //     VisitNodes(whileNode.Body);
    //     VisitNodes(whileNode.OrElse);
    // }
    //
    // public override void Visit(Return ret)
    // {
    //     BindNames(ret);
    // }

    private void Visit(FunctionDef funcDef)
    {
        _scope.GetOrCreate(funcDef.Name);
    }

    private void Visit(ClassDef classDef)
    {
        _scope.GetOrCreate(classDef.Name);
    }

    private void Visit(Global global)
    {
        foreach (var name in global.Names)
        {
            if (_scope.LocalExists(name))
            {
                throw new Exception($"SyntaxError: name '{name}' is assigned to before global declaration");
            }
            _scope.AddGlobalDirective(name);
        }
    }

    private void Visit(Nonlocal nonlocal)
    {
        if (_scope.IsTopLevel)
        {
            throw new Exception("SyntaxError: nonlocal declaration not allowed at module level");
        }

        foreach (var name in nonlocal.Names)
        {
            if (_scope.LocalExists(name))
            {
                throw new Exception($"SyntaxError: name '{name}' is assigned to before nonlocal declaration");
            }

            if (!_scope.EnclosingScope!.LocalExists(name))
            {
                throw new Exception($"SyntaxError: no binding for nonlocal '{name}' found");
            }

            _scope.AddNonlocalDirective(name);
        }
    }
}