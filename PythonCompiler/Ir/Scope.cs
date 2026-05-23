namespace PythonCompiler.Ir;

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
    //TODO: What is this exactly? This might not be needed, because it's essentially the EnclosingScope?
    // private Dictionary<string, NameBinding> _nonLocals = [];

    public List<string> GetAllBindingNames()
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

        //NOTE: Compile time NameError
        throw new Exception();
    }

    public NameBinding AddNewLocal(string name, PyType type)
    {
        var binding = new NameBinding(name, type);
        _locals.Add(name, binding);
        return binding;
    }

    public NameBinding AddNewGlobal(string name, PyType type)
    {
        var binding = new NameBinding(name, type);
        _globals.Add(name, binding);
        return binding;
    }

    public NameBinding AddNewNonLocal(string name, PyType type)
    {
        return EnclosingScope!.AddNewLocal(name, type);
    }

    //TODO: If it remains GetOrCreate, then we should remove the type argument?
    public NameBinding GetOrCreateBinding(string name, PyType type = PyType.Unknown)
    {
        if (!_locals.TryGetValue(name, out var existing))
        {
            return AddNewLocal(name, type);
        }
        else
        {
            //TODO: All variables are Unknown types currently.
            // NOTE: Override type if variable with same name is present
            // existing.Type = type;
            return existing;
        }
    }
}