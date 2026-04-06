using System.Reflection;

namespace PythonCompiler.Assembly;

public static class ExternLabels
{
    public static Label StartRuntime = new("_startRuntime");
    public static Label StopRuntime = new("_stopRuntime");

    public static Label CreatePyObject = new("_createPyObj");
    public static Label StorePyObject = new("_storePyObj");
    public static Label SetPyObjectInt = new("_setPyObj_int");
    public static Label SetPyObjectFloat = new("_setPyObj_float");
    public static Label SetPyObjectBool = new("_setPyObj_bool");
    public static Label SetPyObjectString = new("_setPyObj_str");

    public static Label BoxInt = new("_boxInt");
    public static Label BoxFloat = new("_boxFloat");
    public static Label BoxBool = new("_boxBool");
    public static Label BoxString = new("_boxString");
    public static Label Unbox = new("_unbox");
    public static Label BoolCast = new("_boolCast");

    public static Label Add = new("_add_pyObj");
    public static Label Sub = new("_sub_pyObj");
    public static Label Mult = new("_mult_pyObj");
    public static Label Div = new("_div_pyObj");
    public static Label FloorDiv = new("_floorDiv_pyObj");
    public static Label Mod = new("_mod_pyObj");
    public static Label Pow = new("_pow_pyObj");
    public static Label BitAnd = new("_bitAnd_pyObj");
    public static Label BitOr = new("_bitOr_pyObj");
    public static Label BitXor = new("_bitXor_pyObj");
    public static Label Lshift = new("_lshift_pyObj");
    public static Label Rshift = new("_rshift_pyObj");

    public static Label Neg = new("_neg_pyObj");
    public static Label Invert = new("_invert_pyObj");
    public static Label Not = new("_not_pyObj");
    public static Label And = new("_and_pyObj");
    public static Label Or = new("_or_pyObj");

    public static Label Compare = new("_cmp_pyObj");

    public static Label Print = new("_printPyObj");

    public static Label Range = new("_range_create");

    public static Label CreateList = new("_pyList_create");
    public static Label GetListItem = new("_pyList_getItem");
    public static Label SetListItem = new("_pyList_setItem");

    public static Label IteratorCreate = new("_iterator_create");
    public static Label IteratorNext = new("_iterator_next");

    public static List<Label> GetAllLabels()
    {
        return typeof(ExternLabels).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(Label))
            .Select(f => (Label) f.GetValue(null))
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

    public Label Label;
    public bool IsVariadic;
}