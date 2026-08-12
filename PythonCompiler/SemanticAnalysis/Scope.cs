using PythonCompiler.Ir;

namespace PythonCompiler.SemanticAnalysis;

// NOTE: Name resolution order: LEGB (Local, Enclosing, Global, Builtin)
public class Scope
{
    private static int _idCounter;

    public Scope(Scope? enclosing = null)
    {
        Id = _idCounter++;
        EnclosingScope = enclosing;
        Depth = enclosing == null ? 0 : enclosing.Depth + 1;
        IsTopLevel = enclosing == null;
    }
    
    public int Id;
    
    public Scope? EnclosingScope;
    public int Depth { get; }
    public bool IsTopLevel { get; }

    //TODO: This being static might not work when we have more than 1 module. Globals are bound to modules.
    private static Dictionary<string, Symbol> _globals = [];
    //TODO: We could add a list here, so insertion order is preserved maybe?
    private Dictionary<string, Symbol> _locals = [];
    private HashSet<string> _uses = [];
    
    public List<Symbol> CellVars = [];
    public List<Symbol> FreeVars = [];

    //TODO: Add StorageClass enum? Store on Symbol?

    // public Dictionary<int, Function> Functions = [];
    // public Dictionary<int, Class> Classes = [];

    public List<string> GetLocalNames()
    {
        return _locals.Keys.ToList();
    }

    public List<Symbol> GetLocalSymbols()
    {
        return _locals.Values.ToList();
    }

    public Symbol GetSymbol(string name)
    {
        if (_globalDirectives.Contains(name) && _globals.ContainsKey(name))
        {
            return _globals[name];
        }
        
        //TODO: Is it possible to have a nonlocal directive and NO symbol with that name in Enclosing? Wouldn't this be caught earlier with an exception?
        // Same for the globals
        if (_nonlocalDirectives.Contains(name) && EnclosingScope.LocalExists(name))
        {
            return GetNonlocalSymbol(name);
        }

        if (_locals.ContainsKey(name))
        {
            return _locals[name];
        }

        if (EnclosingScope != null)
        {
            return GetNonlocalSymbol(name);
        }

        if (_globals.ContainsKey(name))
        {
            return _globals[name];
        }

        //TODO: Builtins

        //NOTE: Compile time NameError, but we should still compile! Just emit the exception call here!
        //TODO: Emit runtime error handler call instead of crashing the compiler!
        throw new Exception();
    }

    public Symbol GetNonlocalSymbol(string name)
    {
        return EnclosingScope.GetSymbol(name);
    }

    public bool IsNonlocal(Symbol symbol)
    {
        return symbol.Owner != this && !symbol.IsGlobal;
    }

    public void Capture(Symbol symbol)
    {
        if (FreeVars.Contains(symbol)) return;
        symbol.IsCaptured = true;
        symbol.Owner.CellVars.Add(symbol);
        FreeVars.Add(symbol);
    }

    public void MarkUsed(string name)
    {
        _uses.Add(name);
    }

    public bool IsUsed(string name)
    {
        return _uses.Contains(name);
    }
    
    // NOTE: At the module level, we treat the globals as the scope's locals
    public bool LocalExists(string name)
    {
        return IsTopLevel ? GlobalExists(name) : _locals.ContainsKey(name);
    }

    public static bool GlobalExists(string name)
    {
        return _globals.ContainsKey(name);
    }

    public bool HasSymbol(string name)
    {
        return TryGetSymbol(name, out _);
    }

    public bool TryGetSymbol(string name, out Symbol symbol)
    {
        try
        {
            symbol = GetSymbol(name);
            return true;
        }
        catch (Exception e)
        {
            symbol = null;
            return false;
        }
    }

    public Symbol CreateNewLocal(string name, PyType type = PyType.Unknown)
    {
        var symbol = new Symbol(this, name, type);
        _locals.Add(name, symbol);
        return symbol;
    }

    public Symbol CreateNewGlobal(string name, PyType type = PyType.Unknown)
    {
        var symbol = new Symbol(this, name, type, true);
        _globals.Add(name, symbol);
        return symbol;
    }

    //TODO: If we fill up scope before, we shouldn't have GetOrCreate, but rather simple get and create?
    public Symbol GetOrCreate(string name, PyType type = PyType.Unknown)
    {
        if (_globalDirectives.Contains(name))
        {
            return GetOrCreateGlobal(name, type);
        }

        if (_nonlocalDirectives.Contains(name))
        {
            return EnclosingScope.GetOrCreateLocal(name);
        }

        return GetOrCreateLocal(name, type);
    }

    public Symbol GetOrCreateLocal(string name, PyType type = PyType.Unknown)
    {
        if (IsTopLevel) return GetOrCreateGlobal(name, type);

        return _locals.ContainsKey(name) ? _locals[name] : CreateNewLocal(name, type);
    }

    public Symbol GetOrCreateGlobal(string name, PyType type = PyType.Unknown)
    {
        return _globals.ContainsKey(name) ? _globals[name] : CreateNewGlobal(name, type);
    }

    private HashSet<string> _globalDirectives = [];

    public void AddGlobalDirective(string name)
    {
        // NOTE: global statement at the module level has no effect.
        if (!IsTopLevel)
        {
            _globalDirectives.Add(name);
        }
    }

    public bool HasGlobalDirective(string name)
    {
        return _globalDirectives.Contains(name);
    }

    private HashSet<string> _nonlocalDirectives = [];

    public void AddNonlocalDirective(string name)
    {
        _nonlocalDirectives.Add(name);
    }

    public bool HasNonlocalDirective(string name)
    {
        return _nonlocalDirectives.Contains(name);
    }
}