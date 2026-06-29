using PythonCompiler.Ast;

namespace PythonCompiler.Ir;

public class SymbolBinder : AstVisitor
{
    private Scope _scope;

    public void BindSymbols(Module module)
    {
        _scope = module.Scope;

        VisitNodes(module.Body);

        foreach (var func in module.Functions)
        {
            BindSymbols(func);
        }

        foreach (var cls in module.Classes)
        {
            BindSymbols(cls);
        }
    }

    public void BindSymbols(Class cls)
    {
        foreach (var method in cls.Methods.Values)
        {
            BindSymbols(method);
        }

        foreach (var nestedCls in cls.NestedClasses)
        {
            BindSymbols(nestedCls);
        }
    }

    public void BindSymbols(Function function)
    {
        _scope = function.Scope;

        foreach (var arg in function.Arguments)
        {
            _scope.GetOrCreate(arg.Name);
        }

        VisitNodes(function.Body);
        
        foreach (var func in function.NestedFunctions)
        {
            BindSymbols(func);
        }

        foreach (var cls in function.Classes)
        {
            BindSymbols(cls);
        }
    }

    private bool TryGetOrCreateSymbol(Name name, out Symbol symbol)
    {
        switch (name.Ctx)
        {
            case Ast.Load:
                return _scope.TryGetSymbol(name.Id, out symbol);
            case Ast.Store:
                symbol = _scope.GetOrCreate(name.Id);
                return true;
            default:
                //TODO: Del.
                throw new NotImplementedException();
        }
    }
    
    public override void Visit(Assign assign)
    {
        var names = assign.CollectNames();
        foreach (var name in names)
        {
            if (TryGetOrCreateSymbol(name, out var symbol) && _scope.IsNonlocal(symbol))
            {
                _scope.Capture(symbol);
            }
        }
    }
    
    public override void Visit(AugAssign augAssign)
    {
        var names = augAssign.CollectNames();
        foreach (var name in names)
        {
            if (TryGetOrCreateSymbol(name, out var symbol) && _scope.IsNonlocal(symbol))
            {
                _scope.Capture(symbol);
            }
        }
    }

    public override void Visit(Expr expr)
    {
        var names = expr.CollectNames();
        foreach (var name in names)
        {
            if (TryGetOrCreateSymbol(name, out var symbol) && _scope.IsNonlocal(symbol))
            {
                _scope.Capture(symbol);
            }
        }
    }

    public override void Visit(For forNode)
    {
        var names = forNode.CollectNames();
        foreach (var name in names)
        {
            if (TryGetOrCreateSymbol(name, out var symbol) && _scope.IsNonlocal(symbol))
            {
                _scope.Capture(symbol);
            }
        }
        VisitNodes(forNode.Body);
    }

    public override void Visit(If ifNode)
    {
        var names = ifNode.CollectNames();
        foreach (var name in names)
        {
            if (TryGetOrCreateSymbol(name, out var symbol) && _scope.IsNonlocal(symbol))
            {
                _scope.Capture(symbol);
            }
        }
        VisitNodes(ifNode.Body);
    }

    public override void Visit(While whileNode)
    {
        var names = whileNode.CollectNames();
        foreach (var name in names)
        {
            if (TryGetOrCreateSymbol(name, out var symbol) && _scope.IsNonlocal(symbol))
            {
                _scope.Capture(symbol);
            }
        }
        VisitNodes(whileNode.Body);
    }

    public override void Visit(Return ret)
    {
        var names = ret.CollectNames();
        foreach (var name in names)
        {
            if (TryGetOrCreateSymbol(name, out var symbol) && _scope.IsNonlocal(symbol))
            {
                _scope.Capture(symbol);
            }
        }
    }

    public override void Visit(FunctionDef funcDef)
    {
        _scope.GetOrCreate(funcDef.Name);
    }

    public override void Visit(ClassDef classDef)
    {
        _scope.GetOrCreate(classDef.Name);
    }

    public override void Visit(Global global)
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

    public override void Visit(Nonlocal nonlocal)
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