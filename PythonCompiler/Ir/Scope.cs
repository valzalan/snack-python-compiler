namespace PythonCompiler.Ir;

public class Scope
{
    public Scope(Scope? outer = null)
    {
        OuterScope = outer;
    }

    public Scope? OuterScope;

    private Dictionary<string, Variable> _variableBindings = [];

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

    public Variable SetVariable(string name, PyType type)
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