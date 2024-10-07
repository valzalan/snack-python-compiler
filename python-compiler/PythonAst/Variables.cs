using Python.Runtime;

namespace python_compiler_dotnet;

public class Variable : Node
{
    public Variable(string name, Constant constant)
    {
        Name = name;
        Constant = constant;
    }
    
    public string Name { get; set; }
    public Constant Constant { get; set; }
    
    public static Variable Convert(PyObject pyObject)
    {
        //TODO: Extract name from source file
        //TODO: *args, **kwargs case?
        var name = "";
        var constant = PythonAst.ConvertPyObject(pyObject) as Constant;
        var result = new Variable(name, constant);
        return result;
    }
}

public abstract class Constant : Node
{
    public Constant(Type type)
    {
        ConstantType = type;
    }
    
    public Type ConstantType { get; set; }
    
    public static Constant Convert(PyObject pyObject)
    {
        var value = pyObject.GetAttr("value");
        var result = PythonAst.ConvertPyObject(value);
        return result as Constant;
    }
}

public class StringConstant : Constant
{
    public StringConstant(string value) : base(typeof(string))
    {
        Value = value;
    }

    public string Value { get; set; }
    
    public new static StringConstant Convert(PyObject pyObject)
    {
        var pyStr = new PyString(pyObject);
        return new StringConstant(pyStr.ToString());
    }
}

//TODO: Are these useful? (use PyInt, PyStr instead?)
public class IntegerConstant : Constant
{
    public IntegerConstant(int value) : base(typeof(int))
    {
        Value = value;
    }

    public int Value { get; set; }
    
    public new static IntegerConstant Convert(PyObject pyObject)
    {
        var pyInt = new PyInt(pyObject);
        return new IntegerConstant(pyInt.ToInt32());
    }
}