using System.Reflection;

namespace PythonCompiler.Assembly;

public static class ExternLabels
{
    public static Label Print = new("print");
    public static Label PrintInt = new("printInt");
    public static Label PrintBool = new("printBool");
    public static Label PrintFloat = new("printFloat");
    public static Label PrintChar = new("printChar");
    public static Label PrintUnknown = new("printUnknown");

    public static Label StartRuntime = new("_startRuntime");
    public static Label StopRuntime = new("_stopRuntime");

    public static Label CreatePyObject = new("_createPyObj");
    public static Label StorePyObject = new("_storePyObj");
    public static Label SetPyObjectInt = new("_setPyObj_int");
    public static Label SetPyObjectFloat = new("_setPyObj_float");
    public static Label SetPyObjectBool = new("_setPyObj_bool");
    public static Label BoxInt = new("_boxInt");
    public static Label BoxFloat = new("_boxFloat");
    public static Label BoxBool = new("_boxBool");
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

    public static Label PrintPyObject = new("_printPyObj");

    // public static Label CreateList = new("_createList");
    //
    // public static Label AppendListItem_int = new("_appendListItem_int");
    // public static Label AppendListItem_float = new("_appendListItem_float");
    // public static Label AppendListItem_bool = new("_appendListItem_bool");
    //
    // public static Label SetListItem_int = new("_setListItem_int");
    // public static Label SetListItem_float = new("_setListItem_float");
    // public static Label SetListItem_bool = new("_setListItem_bool");
    //
    // public static Label GetListItem_int = new("_getListItem_int");
    // public static Label GetListItem_float = new("_getListItem_float");
    // public static Label GetListItem_bool = new("_getListItem_bool");
    // public static Label GetListItem_unknown = new("_getListItem_unknown");
    //
    // public static Label SetListItemType = new("_setListItemType");
    // public static Label GetListItemType = new("_getListItemType");

    public static Label CppTest = new("_myCppFunction");

    public static List<Label> GetAllLabels()
    {
        return typeof(ExternLabels).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(Label))
            .Select(f => (Label) f.GetValue(null))
            .ToList();
    }
}