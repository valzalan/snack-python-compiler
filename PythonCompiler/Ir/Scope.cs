using PythonCompiler.Ast;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

// NOTE: Name resolution order: LEGB (Local, Enclosing, Global, Builtin)
public class Scope
{
    public Scope(Scope? enclosing = null)
    {
        EnclosingScope = enclosing;
        Depth = enclosing == null ? 0 : enclosing.Depth + 1;
        //TODO: Is this always true? Can a non-top level scope have no enclosing scope?
        IsTopLevel = enclosing == null;

        StackFrame = new StackFrame(EnclosingScope?.StackFrame);
    }

    //TODO: We have to start building the stackFrame at the same time?? Try to remove it later?
    //TODO: THIS SHOULD NOT BE HERE IN THE FIRST PLACE
    public StackFrame StackFrame;
    
    public Scope? EnclosingScope;
    public int Depth { get; private set; }
    public bool IsTopLevel { get; private set; }

    //TODO: Might be useful, but better name?
    // public Class EnclosingClass;

    //TODO: This being static might not work when we have more than 1 module. Globals are bound to modules.
    private static Dictionary<string, Symbol> _globals = [];
    private Dictionary<string, Symbol> _locals = [];

    public Dictionary<int, Function> Functions = [];
    public Dictionary<int, Class> Classes = [];

    public List<string> GetLocalNames()
    {
        return _locals.Keys.ToList();
    }

    public Symbol GetSymbol(string name)
    {
        if (_globalDirectives.Contains(name) && _globals.ContainsKey(name))
        {
            return _globals[name];
        }

        if (_nonlocalDirectives.Contains(name) && EnclosingScope.LocalExists(name))
        {
            return EnclosingScope.GetSymbol(name);
        }

        if (_locals.ContainsKey(name))
        {
            return _locals[name];
        }

        if (EnclosingScope != null)
        {
            return EnclosingScope.GetSymbol(name);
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
        var symbol = new Symbol(name, type);
        // TODO: This is getting fishy. Try to refactor it later when we have a better mental model?
        StackFrame.AllocateLocal(name, 8);
        _locals.Add(name, symbol);
        return symbol;
    }

    public static Symbol CreateNewGlobal(string name, PyType type = PyType.Unknown)
    {
        var symbol = new Symbol(name, type, true);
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

    public static Symbol GetOrCreateGlobal(string name, PyType type = PyType.Unknown)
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

    private HashSet<string> _nonlocalDirectives = [];

    public void AddNonlocalDirective(string name)
    {
        _nonlocalDirectives.Add(name);
    }
}