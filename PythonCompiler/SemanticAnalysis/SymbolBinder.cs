using PythonCompiler.Lexing;
using PythonCompiler.Parsing;

namespace PythonCompiler.SemanticAnalysis;

//TODO: Exhaustive tests are needed for this: closure capturing, proper error handling etc.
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
        _scope = cls.Scope;
        
        VisitNodes(cls.Body);
        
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

        foreach (var param in function.Parameters)
        {
            _scope.GetOrCreate(param.Name);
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
            case TupleLiteral tuple:
                foreach (var element in tuple.Elements) BindTarget(element);
                break;
            case ListLiteral list:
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
        foreach (var name in node.CollectNames())
        {
            _scope.MarkUsed(name.Id);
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
            case Call call:
                Visit(call);
                break;
            case ClassDef classDef:
                Visit(classDef);
                break;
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
            case Import import:
                Visit(import);
                break;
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
        BindLoad(augAssign.Value);
        BindTarget(augAssign.Target);
    }

    private void Visit(Call call)
    {
        BindLoad(call.Func);
        foreach (var arg in call.Args)
        {
            BindLoad(arg);
        }
        foreach (var keyword in call.Keywords)
        {
            BindLoad(keyword.Value);
        }
    }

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
        if (ret.Value != null) BindLoad(ret.Value);
    }

    private void Visit(FunctionDef funcDef)
    {
        _scope.GetOrCreate(funcDef.Name);
    }

    private void Visit(ClassDef classDef)
    {
        _scope.GetOrCreate(classDef.Name);
    }

    private void Visit(Import import)
    {
        foreach (var alias in import.Names)
        {
            _scope.GetOrCreate(alias.GetName());
        }
    }

    private void Visit(Global global)
    {
        foreach (var name in global.Names)
        {
            if (_scope.IsUsed(name))
            {
                throw new SyntaxError($"name '{name}' is used prior to global declaration");
            }
            
            if (_scope.LocalExists(name))
            {
                throw new SyntaxError($"name '{name}' is assigned to before global declaration");
            }

            if (_scope.HasNonlocalDirective(name))
            {
                throw new SyntaxError($"name '{name}' is nonlocal and global");
            }
            
            _scope.AddGlobalDirective(name);
        }
    }

    private void Visit(Nonlocal nonlocal)
    {
        if (_scope.IsTopLevel)
        {
            throw new SyntaxError("nonlocal declaration not allowed at module level");
        }

        foreach (var name in nonlocal.Names)
        {
            if (_scope.IsUsed(name))
            {
                throw new SyntaxError($"name '{name}' is used prior to nonlocal declaration");
            }
            
            if (_scope.LocalExists(name))
            {
                throw new SyntaxError($"name '{name}' is assigned to before nonlocal declaration");
            }

            if (_scope.HasGlobalDirective(name))
            {
                throw new SyntaxError($"name '{name}' is nonlocal and global");
            }
            
            if (!_scope.EnclosingScope!.LocalExists(name))
            {
                throw new SyntaxError($"no binding for nonlocal '{name}' found");
            }

            _scope.AddNonlocalDirective(name);
        }
    }
}