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
        GlobalScope = IsTopLevel ? this : enclosing!.GlobalScope;
    }
    
    public int Id;
    
    public Scope? EnclosingScope;
    public Scope GlobalScope;
    public int Depth { get; }
    public bool IsTopLevel { get; }

    // NOTE: At the module level, we treat the globals as the scope's locals
    private Dictionary<string, Symbol> Globals => GlobalScope._locals;
    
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
        if (_globalDirectives.Contains(name) && Globals.ContainsKey(name))
        {
            return Globals[name];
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

        if (Globals.ContainsKey(name))
        {
            return Globals[name];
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
    
    public bool LocalExists(string name)
    {
        return _locals.ContainsKey(name);
    }

    public bool GlobalExists(string name)
    {
        return Globals.ContainsKey(name);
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
        var symbol = new Symbol(this, name, type, IsTopLevel);
        _locals.Add(name, symbol);
        return symbol;
    }

    public Symbol CreateNewGlobal(string name, PyType type = PyType.Unknown)
    {
        var symbol = new Symbol(this, name, type, true);
        Globals.Add(name, symbol);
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
        return _locals.ContainsKey(name) ? _locals[name] : CreateNewLocal(name, type);
    }

    public Symbol GetOrCreateGlobal(string name, PyType type = PyType.Unknown)
    {
        return Globals.ContainsKey(name) ? Globals[name] : CreateNewGlobal(name, type);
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