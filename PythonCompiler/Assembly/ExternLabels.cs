using System.Reflection;

namespace PythonCompiler.Assembly;

public static class RuntimeFunctions
{
    public static ExternFunction CreateList = new("_list_create", true);
    public static ExternFunction CreateDict = new("_dict_create", true);
    public static ExternFunction GetItem = new("_getItem", 2);
    public static ExternFunction SetItem = new("_setItem", 3);

    // Builtins
    public static ExternFunction Print = new("_print", true);
    public static ExternFunction Range = new("_range_create", true);
    public static ExternFunction Len = new("_len", 1);
    public static ExternFunction Zip = new("_zip", true);
    public static ExternFunction List = new("_list", 1);
    public static ExternFunction Abs = new("_py_abs", 1);
    public static ExternFunction All = new("_all", 1);
    public static ExternFunction Any = new("_any", 1);
    public static ExternFunction Sum = new("_sum", 1);

    public static ExternFunction ListAppend = new("_list_append", 2);
}

public static class ExternLabels
{
    public static Label StartRuntime = new("_startRuntime");
    public static Label StopRuntime = new("_stopRuntime");

    public static Label StorePyObject = new("_storePyObject");
    public static Label SetPyObjectInt = new("_setPyObject_int");
    public static Label SetPyObjectFloat = new("_setPyObject_float");
    public static Label SetPyObjectBool = new("_setPyObject_bool");
    public static Label SetPyObjectString = new("_setPyObject_string");

    public static Label BoxInt = new("_pyObject_create_int");
    public static Label BoxFloat = new("_pyObject_create_float");
    public static Label BoxBool = new("_pyObject_create_bool");
    public static Label BoxString = new("_pyObject_create_string");
    public static Label Unbox = new("_unbox");
    public static Label BoolCast = new("_pyObject_cast_bool");

    public static Label Add = new("_pyObject_add");
    public static Label Sub = new("_pyObject_sub");
    public static Label Mult = new("_pyObject_mult");
    public static Label Div = new("_pyObject_div");
    public static Label FloorDiv = new("_pyObject_floorDiv");
    public static Label Mod = new("_pyObject_mod");
    public static Label Pow = new("_pyObject_pow");
    public static Label BitAnd = new("_pyObject_bitAnd");
    public static Label BitOr = new("_pyObject_bitOr");
    public static Label BitXor = new("_pyObject_bitXor");
    public static Label Lshift = new("_pyObject_lshift");
    public static Label Rshift = new("_pyObject_rshift");

    public static Label Neg = new("_pyObject_neg");
    public static Label Invert = new("_pyObject_invert");
    public static Label Not = new("_pyObject_not");
    public static Label And = new("_pyObject_and");
    public static Label Or = new("_pyObject_or");

    public static Label Compare = new("_pyObject_cmp");

    // Builtins
    // public static Label Print = new("_print");
    // public static Label Range = new("_range_create");
    // public static Label Len = new("_len");
    // public static Label Zip = new("_zip");
    // public static Label List = new("_list");
    // public static Label Abs = new("_py_abs");
    // public static Label All = new("_all");
    // public static Label Any = new("_any");
    // public static Label Sum = new("_sum");

    // public static Label GetItem = new("_getItem");

    // public static Label CreateList = new("_list_create");
    // public static Label GetListItem = new("_list_getItem");
    // public static Label SetListItem = new("_list_setItem");
    // public static Label ListAppend = new("_list_append");

    // public static Label CreateDict = new("_dict_create");

    public static Label IteratorCreate = new("_iterator_create");
    public static Label IteratorNext = new("_iterator_next");

    public static List<Label> GetAllLabels()
    {
        //TODO: Concat temporary until refactor
        var list1 = typeof(RuntimeFunctions).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(ExternFunction))
            .Select(f => ((ExternFunction) f.GetValue(null)).Label)
            .ToList();

        var list2 = typeof(ExternLabels).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(Label))
            .Select<FieldInfo, Label>(f => (Label) f.GetValue(null))
            .ToList();

        return list1.Concat(list2).ToList();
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