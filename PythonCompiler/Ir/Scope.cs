namespace PythonCompiler.Ir;

// NOTE: Name resolution order: LEGB (Local, Enclosing, Global, Builtin)
public class Scope
{
    public Scope(Scope? enclosing = null)
    {
        EnclosingScope = enclosing;
        _isTopLevel = enclosing == null;
    }

    public Scope? EnclosingScope;

    private bool _isTopLevel;

    private static Dictionary<string, NameBinding> _globals = [];
    private Dictionary<string, NameBinding> _locals = [];

    public List<string> GetAllLocalBindingNames()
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
        throw new Exception();
    }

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

    public NameBinding AddNewLocal(string name, PyType type)
    {
        var binding = new NameBinding(name, type);
        _locals.Add(name, binding);
        return binding;
    }

    public static NameBinding AddNewGlobal(string name, PyType type)
    {
        var binding = new NameBinding(name, type, true);
        _globals.Add(name, binding);
        return binding;
    }

    public NameBinding AddNewNonLocal(string name, PyType type)
    {
        return EnclosingScope!.AddNewLocal(name, type);
    }

    //TODO: If it remains GetOrCreate, then we should remove the type argument? well
    public NameBinding GetOrCreateBinding(string name, PyType type = PyType.Unknown)
    {
        if (TryGetBinding(name, out var existing))
        {
            return existing;
        }

        if (_isTopLevel)
        {
            return AddNewGlobal(name, type);
        }

        return AddNewLocal(name, type);
    }
}