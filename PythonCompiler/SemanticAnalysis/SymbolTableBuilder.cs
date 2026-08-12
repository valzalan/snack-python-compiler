using PythonCompiler.Parsing;

namespace PythonCompiler.SemanticAnalysis;

public class SymbolTableBuilder : AstVisitor
{
    private SymbolTable _symbolTable;
   
    private Scope CurrentScope => IsInModuleScope ? _module.Scope : _currentFunction.Scope;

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
    
    public SymbolTable Build(AstModule astModule)
    {
        _symbolTable = new SymbolTable(new Module(astModule.Body));
        VisitNodes(astModule.Body);
        return _symbolTable;
    }
    
    public override void VisitFunctionDef(FunctionDef funcDef)
    {
        var prevFunction = _currentFunction;
        
        var mangledName = _symbolTable.MangleFunctionName(funcDef.Name);
        var func = new Function(funcDef.Id, funcDef.Name, mangledName, funcDef.Body, funcDef.Parameters, CurrentScope);
        RegisterFunction(func);
        
        _currentFunction = func;
        base.VisitFunctionDef(funcDef);
        _currentFunction = prevFunction;
    }

    public override void VisitClassDef(ClassDef classDef)
    {
        var prevClass = _currentClass;
        var mangledName = _symbolTable.MangleClassName(classDef.Name);
        var cls = new Class(classDef.Id, classDef.Name, mangledName, classDef.Body, [], CurrentScope);
        RegisterClass(cls);
        
        _currentClass = cls;
        base.VisitClassDef(classDef);
        _currentClass = prevClass;
    }
}