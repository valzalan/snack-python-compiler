using PythonCompiler.Parsing;

namespace PythonCompiler.SemanticAnalysis;

//TODO: Rename to ScopeTreeBuilder?
public class SymbolTableBuilder : AstVisitor
{
    private SymbolTable _symbolTable;

    private Scope GetCurrentScope()
    {
        if (IsInModuleScope) return _module.Scope;
        if (IsInFunctionScope) return _currentFunction.Scope;
        
        return _currentFunction != null ? _currentFunction.Scope : _module.Scope;
    }

    private Module _module;
    
    private Function? _currentFunction;
    private bool IsInFunctionScope => _currentFunction != null;
    
    private Class? _currentClass;
    private bool IsInClassScope => _currentClass != null;

    private bool IsInModuleScope => _currentClass == null && _currentFunction == null;

    private void RegisterFunction(Function function)
    {
        _symbolTable.Functions.Add(function.Id, function);
        
        if (IsInModuleScope)
        {
            _module.Functions.Add(function);
        }
        else if (IsInFunctionScope)
        {
            _currentFunction.NestedFunctions.Add(function);
        }
        else
        {
            _currentClass.Methods.Add(function.Id, function);
        }
    }

    private void RegisterClass(Class cls)
    {
        _symbolTable.Classes.Add(cls.Id, cls);
        
        if (IsInModuleScope)
        {
            _module.Classes.Add(cls);
        }
        else if (IsInFunctionScope)
        {
            _currentFunction.Classes.Add(cls);
        }
        else
        {
            _currentClass.NestedClasses.Add(cls);
        }
    }

    public SymbolTable Build(Module module)
    {
        _module = module;
        _symbolTable = new SymbolTable(_module);
        VisitNodes(module.Body);
        return _symbolTable;
    }
    
    // public SymbolTable Build(List<Node> body)
    // {
    //     _module = new Module(body);
    //     _symbolTable = new SymbolTable(_module);
    //     VisitNodes(body);
    //     return _symbolTable;
    // }
    
    public override void VisitFunctionDef(FunctionDef funcDef)
    {
        var prevFunction = _currentFunction;
        
        var mangledName = _symbolTable.MangleFunctionName(funcDef.Name);
        var func = new Function(funcDef.Id, funcDef.Name, mangledName, funcDef.Body, funcDef.Parameters, GetCurrentScope());
        RegisterFunction(func);
        
        _currentFunction = func;
        base.VisitFunctionDef(funcDef);
        _currentFunction = prevFunction;
    }

    public override void VisitClassDef(ClassDef classDef)
    {
        var prevClass = _currentClass;
        var mangledName = _symbolTable.MangleClassName(classDef.Name);
        var cls = new Class(classDef.Id, classDef.Name, mangledName, classDef.Body, [], GetCurrentScope());
        RegisterClass(cls);
        
        _currentClass = cls;
        base.VisitClassDef(classDef);
        _currentClass = prevClass;
    }

    public override void VisitImport(Import import)
    {
        foreach (var alias in import.Names)
        {
            _symbolTable.Imports.Add(alias.OriginalName);
        }
    }
}