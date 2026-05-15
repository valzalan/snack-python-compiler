namespace PythonCompiler.Ir;

public class Scope
{
    public Scope(Scope? outer = null)
    {
        OuterScope = outer;
    }

    public Scope? OuterScope;

    //TODO: Store "name bindings" instead of "variables"?
    private Dictionary<string, Variable> _variableBindings = [];

    //TODO: Maybe
    // private Dictionary<string, NameBinding> _bindings = [];

    public List<string> GetAllBindingNames()
    {
        return _variableBindings.Keys.ToList();
    }

    public Variable GetVariable(string name)
    {
        if (_variableBindings.ContainsKey(name))
        {
            return _variableBindings[name];
        }

        if (OuterScope != null)
        {
            return OuterScope.GetVariable(name);
        }

        //NOTE: Compile time NameError
        throw new Exception();
    }

    public bool VariableExists(string name)
    {
        if (_variableBindings.ContainsKey(name))
        {
            return true;
        }

        return OuterScope?.VariableExists(name) ?? false;
    }

    public Variable AddNewVariable(string name, PyType type)
    {
        var variable = new Variable(name, type);
        _variableBindings.Add(name, variable);
        return variable;
    }

    //TODO: If it remains GetOrCreate, then we should remove the type argument?
    public Variable GetOrCreateVariable(string name, PyType type = PyType.Unknown)
    {
        if (!_variableBindings.TryGetValue(name, out var existing))
        {
            return AddNewVariable(name, type);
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