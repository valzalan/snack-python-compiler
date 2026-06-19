using PythonCompiler.Ast;
using Tuple = PythonCompiler.Ast.Tuple;

namespace PythonCompiler.Ir;

public class SymbolBinder : AstVisitor
{
    // public SymbolResolver(Scope scope)
    // {
    //     _scope = scope;
    // }
    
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
        foreach (var method in cls.Methods)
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

    public override void Visit(Assign assign)
    {
        foreach (var node in assign.Targets)
        {
            switch (node)
            {
                case Name name:
                    _scope.GetOrCreate(name.Id);
                    break;
                case Tuple tuple:
                {
                    foreach (Name target in tuple.Elements)
                    {
                        _scope.GetOrCreate(target.Id);
                    }
                    break;
                }
            }
        }
    }

    public override void Visit(For forNode)
    {
        var loopVar = (Name) forNode.Target;
        _scope.GetOrCreate(loopVar.Id);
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