namespace PythonCompiler.Ir;

// NOTE: Name resolution order: LEGB (Local, Enclosing, Global, Builtin)
public class Scope
{
    public Scope(Scope? enclosing = null)
    {
        EnclosingScope = enclosing;
        //TODO: Is this always true? Can a non-top level scope have no enclosing scope?
        IsTopLevel = enclosing == null;
    }

    public Scope? EnclosingScope;
    public bool IsTopLevel { get; private set; }

    //TODO: This being static might not work when we implement Modules. Globals are bound to modules.
    private static Dictionary<string, NameBinding> _globals = [];
    private Dictionary<string, NameBinding> _locals = [];

    public Dictionary<string, List<Class>> DefinedClasses = [];
    public Dictionary<string, List<Function>> DefinedFunctions = [];

    public List<string> GetAllLocalNames()
    {
        return _locals.Keys.ToList();
    }

    public NameBinding GetBinding(string name)
    {
        if (_locals.ContainsKey(name))
        {
            return _locals[name];
        }

        if (EnclosingScope != null)
        {
            return EnclosingScope.GetBinding(name);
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

    public bool LocalExists(string name)
    {
        return IsTopLevel ? GlobalExists(name) : _locals.ContainsKey(name);
    }

    public static bool GlobalExists(string name)
    {
        return _globals.ContainsKey(name);
    }

    // public NameBinding GetGlobal(string name)
    // {
    //     if (_globals.ContainsKey(name))
    //     {
    //         return _globals[name];
    //     }
    //
    //     throw new Exception();
    // }

    public bool TryGetBinding(string name, out NameBinding binding)
    {
        try
        {
            binding = GetBinding(name);
            return true;
        }
        catch (Exception e)
        {
            binding = null;
            return false;
        }
    }

    public NameBinding CreateNewLocal(string name, PyType type = PyType.Unknown)
    {
        var binding = new NameBinding(name, type);
        _locals.Add(name, binding);
        return binding;
    }

    // public void AddLocal(NameBinding binding)
    // {
    //     _locals.Add(binding.Name, binding);
    // }

    public static NameBinding CreateNewGlobal(string name, PyType type = PyType.Unknown)
    {
        var binding = new NameBinding(name, type, true);
        _globals.Add(name, binding);
        return binding;
    }

    // public NameBinding CreateNewNonLocal(string name, PyType type = PyType.Unknown)
    // {
    //     return EnclosingScope!.CreateNewLocal(name, type);
    // }

    public NameBinding GetOrCreateLocal(string name, PyType type = PyType.Unknown)
    {
        if (_locals.ContainsKey(name))
        {
            return _locals[name];
        }
        else
        {
            return CreateNewLocal(name, type);
        }
    }

    public static NameBinding GetOrCreateGlobal(string name, PyType type = PyType.Unknown)
    {
        if (_globals.ContainsKey(name))
        {
            return _globals[name];
        }
        else
        {
            return CreateNewGlobal(name, type);
        }
    }

    // public static void BindGlobal(string name)
    // {
    //     GetOrCreateGlobal(name);
    // }

    private HashSet<string> _globalDirectives = [];

    public void AddGlobalDirective(string name)
    {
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

    public NameBinding GetOrCreate(string name, PyType type = PyType.Unknown)
    {
        if (IsTopLevel || _globalDirectives.Contains(name))
        {
            return GetOrCreateGlobal(name, type);
        }

        if (_nonlocalDirectives.Contains(name))
        {
            return EnclosingScope.GetOrCreateLocal(name);
        }

        return GetOrCreateLocal(name, type);
    }

    //TODO:?
    // public NameBinding Bind(string name, Class cls)
    // {
    //     if (_isTopLevel)
    //     {
    //         return GetOrCreateGlobal(name, type);
    //     }
    //
    //     return GetOrCreateLocal(name, type);
    // }
}