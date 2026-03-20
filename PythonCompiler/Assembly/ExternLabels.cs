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

    public static Label Pow = new("_pow");

    public static Label StartRuntime = new("_startRuntime");
    public static Label StopRuntime = new("_stopRuntime");

    public static Label CreatePyObject = new("_createPyObject");
    public static Label SetPyObjectInt = new("_setPyObject_int");
    public static Label SetPyObjectFloat = new("_setPyObject_float");
    public static Label StorePyObject = new("_storePyObject");

    public static Label Add = new("_add_pyObj");
    public static Label AddInt = new("_add_pyObj_int");
    public static Label AddFloat = new("_add_pyObj_float");

    public static Label Sub = new("_sub_pyObj");
    public static Label SubPyObjInt = new("_sub_pyObj_int");
    public static Label SubIntPyObj = new("_sub_int_pyObj");
    public static Label SubPyObjFloat = new("_sub_pyObj_float");
    public static Label SubFloatPyObj = new("_sub_float_pyObj");

    public static Label Mult = new("_mult_pyObj");
    public static Label MultInt = new("_mult_pyObj_int");
    public static Label MultFloat = new("_mult_pyObj_float");

    public static Label Div = new("_pyObj_div");
    public static Label Mod = new("_pyObj_mod");

    public static Label PrintPyObject = new("_printPyObject");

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