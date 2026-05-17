using System.Reflection;

namespace PythonCompiler.Assembly;

public static class RuntimeFunctions
{
    public static ExternFunction StartRuntime = new("_startRuntime");
    public static ExternFunction StopRuntime = new("_stopRuntime");

    // Variables
    //TODO: WHAT IS THE POINT OF THESE?
    public static ExternFunction StorePyObject = new("_storePyObject", 2);
    public static ExternFunction SetPyObjectInt = new("_setPyObject_int", 2);
    public static ExternFunction SetPyObjectFloat = new("_setPyObject_float", 2);
    public static ExternFunction SetPyObjectBool = new("_setPyObject_bool", 2);
    public static ExternFunction SetPyObjectString = new("_setPyObject_string", 2);

    public static ExternFunction SetGlobal = new("_setGlobal", 2);
    public static ExternFunction GetGlobal = new("_getGlobal", 1);

    // Value boxing
    public static ExternFunction BoxInt = new("_pyObject_create_int", 1);
    public static ExternFunction BoxFloat = new("_pyObject_create_float", 1);
    public static ExternFunction BoxBool = new("_pyObject_create_bool", 1);
    public static ExternFunction BoxString = new("_pyObject_create_string", 1);
    public static ExternFunction BoxPtr = new("_pyObject_create_ptr", 1);
    public static ExternFunction Unbox = new("_unbox", 1);

    // PyObject
    public static ExternFunction BoolCast = new("_pyObject_cast_bool", 1);
    public static ExternFunction Compare = new("_pyObject_cmp", 3);

    // Binary operations
    public static ExternFunction Add = new("_pyObject_add", 2);
    public static ExternFunction Sub = new("_pyObject_sub", 2);
    public static ExternFunction Mult = new("_pyObject_mult", 2);
    public static ExternFunction Div = new("_pyObject_div", 2);
    public static ExternFunction FloorDiv = new("_pyObject_floorDiv", 2);
    public static ExternFunction Mod = new("_pyObject_mod", 2);
    public static ExternFunction Pow = new("_pyObject_pow", 2);
    public static ExternFunction BitAnd = new("_pyObject_bitAnd", 2);
    public static ExternFunction BitOr = new("_pyObject_bitOr", 2);
    public static ExternFunction BitXor = new("_pyObject_bitXor", 2);
    public static ExternFunction Lshift = new("_pyObject_lshift", 2);
    public static ExternFunction Rshift = new("_pyObject_rshift", 2);

    // Unary operations
    public static ExternFunction Neg = new("_pyObject_neg", 1);
    public static ExternFunction Invert = new("_pyObject_invert", 1);
    public static ExternFunction Not = new("_pyObject_not", 1);

    // Boolean operations
    public static ExternFunction And = new("_pyObject_and", 2);
    public static ExternFunction Or = new("_pyObject_or", 2);

    // Iterator
    public static ExternFunction IteratorCreate = new("_iterator_create", 1);
    public static ExternFunction IteratorNext = new("_iterator_next", 1);

    // ?Dispatching operations?
    public static ExternFunction GetItem = new("_getItem", 2);
    public static ExternFunction SetItem = new("_setItem", 3);
    public static ExternFunction SetAttribute = new("_setAttribute", 3);
    public static ExternFunction GetAttribute = new("_getAttribute", 2);

    // Builtins
    public static ExternFunction Print = new("_print", true);
    public static ExternFunction Range = new("_range_create", true);
    public static ExternFunction Len = new("_len", 1);
    public static ExternFunction Zip = new("_zip", true);
    public static ExternFunction Abs = new("_py_abs", 1);
    public static ExternFunction All = new("_all", 1);
    public static ExternFunction Any = new("_any", 1);
    public static ExternFunction Sum = new("_sum", 1);
    public static ExternFunction List = new("_list", 1);
    public static ExternFunction Tuple = new("_tuple", 1);
    public static ExternFunction Set = new("_set", 1);
    public static ExternFunction Dict = new("_dict", 1);
    public static ExternFunction Super = new("_super", 2);

    // List
    public static ExternFunction CreateList = new("_list_create", true);
    public static ExternFunction ListAppend = new("_list_append", 2);

    // Tuple
    public static ExternFunction CreateTuple = new("_tuple_create", true);

    // Dict
    public static ExternFunction CreateDict = new("_dict_create", true);

    // Set
    public static ExternFunction CreateSet = new("_set_create", true);
    public static ExternFunction SetAdd = new("_set_add", 2);
    public static ExternFunction SetRemove = new("_set_remove", 2);

    // Classes
    public static ExternFunction CreateClass = new("_class_create", 2);
    public static ExternFunction CreateInstance = new("_instance_create", 1);

    public static List<Label> GetAllLabels()
    {
        return typeof(RuntimeFunctions).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(ExternFunction))
            .Select(f => ((ExternFunction) f.GetValue(null)).Label)
            .ToList();
    }
}

public class ExternFunction
{
    public ExternFunction(Label label, bool isVariadic = false)
    {
        Label = label;
        IsVariadic = isVariadic;
    }

    public ExternFunction(string name, bool isVariadic = false) : this(new Label(name), isVariadic)
    {
    }

    public ExternFunction(Label label, int argCount)
    {
        Label = label;
        ArgCount = argCount;
        IsVariadic = false;
    }

    public ExternFunction(string name, int argCount) : this(new Label(name), argCount)
    {
    }

    public Label Label;
    public int ArgCount;
    public bool IsVariadic;
}