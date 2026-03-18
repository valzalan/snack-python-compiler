using System.Globalization;
using PyType = PythonCompiler.Codegen.PyType;

namespace PythonCompiler.Assembly;

/// <summary>
/// Constructs an x86 asm source file. External C functions and static data allocations are declared here.
/// </summary>

// NOTE: x86-64 Intel CoreI7 MacOs
// TODO: Avoid name collisions later
// Is this class the same as the Codegen class?? not really, but still
//TODO: Should this be static?
public static class AssemblyEmitter
{
    public static Label PrintLabel = new("print");
    public static Label PrintIntLabel = new("printInt");
    public static Label PrintBoolLabel = new("printBool");
    public static Label PrintFloatLabel = new("printFloat");
    public static Label PrintCharLabel = new("printChar");
    public static Label PrintUnknownLabel = new("printUnknown");
    
    public static Label PowLabel = new("_pow");
    
    public static Label StartRuntimeLabel = new("_startRuntime");
    public static Label StopRuntimeLabel = new("_stopRuntime");

    public static Label SetPyObjectIntLabel = new("_setPyObject_int");
    public static Label SetPyObjectFloatLabel = new("_setPyObject_float");
    public static Label StorePyObjectLabel = new("_storePyObject");

    public static Label AddLabel = new("_pyObj_add");
    public static Label AddImmIntLabel = new("_pyObj_add_imm_int");
    public static Label AddImmFloatLabel = new("_pyObj_add_imm_float");
    public static Label SubLabel = new("_pyObj_sub");
    public static Label MultLabel = new("_pyObj_mult");
    public static Label DivLabel = new("_pyObj_div");
    public static Label ModLabel = new("_pyObj_mod");

    public static Label PrintPyObjectLabel = new("_printPyObject");

    // public static Label CreateListLabel = new("_createList");
    //
    // public static Label AppendListItem_int_Label = new("_appendListItem_int");
    // public static Label AppendListItem_float_Label = new("_appendListItem_float");
    // public static Label AppendListItem_bool_Label = new("_appendListItem_bool");
    //
    // public static Label SetListItem_int_Label = new("_setListItem_int");
    // public static Label SetListItem_float_Label = new("_setListItem_float");
    // public static Label SetListItem_bool_Label = new("_setListItem_bool");
    //
    // public static Label GetListItem_int_Label = new("_getListItem_int");
    // public static Label GetListItem_float_Label = new("_getListItem_float");
    // public static Label GetListItem_bool_Label = new("_getListItem_bool");
    // public static Label GetListItem_unknown_Label = new("_getListItem_unknown");
    //
    // public static Label SetListItemTypeLabel = new("_setListItemType");
    // public static Label GetListItemTypeLabel = new("_getListItemType");

    public static Label CppTestLabel = new("_myCppFunction");

    public static List<Label> ExternLabels =
    [
        PrintLabel,
        PrintBoolLabel,
        PrintIntLabel,
        PrintFloatLabel,
        PrintCharLabel,
        PrintUnknownLabel,

        PowLabel,

        StartRuntimeLabel,
        StopRuntimeLabel,
        SetPyObjectIntLabel,
        SetPyObjectFloatLabel,
        StorePyObjectLabel,

        AddLabel,
        AddImmIntLabel,
        AddImmFloatLabel,
        SubLabel,
        MultLabel,
        DivLabel,
        ModLabel,

        PrintPyObjectLabel,

        // CreateListLabel,
        //
        // AppendListItem_int_Label,
        // AppendListItem_float_Label,
        // AppendListItem_bool_Label,
        //
        // SetListItem_int_Label,
        // SetListItem_float_Label,
        // SetListItem_bool_Label,
        //
        // GetListItem_int_Label,
        // GetListItem_float_Label,
        // GetListItem_bool_Label,
        // GetListItem_unknown_Label,
        //
        // SetListItemTypeLabel,
        // GetListItemTypeLabel,

        CppTestLabel,
    ];

    public static string GenerateAssemblyFileContent(Subroutine mainSubroutine, List<Subroutine> otherSubroutines)
    {
        var result = $"global {mainSubroutine.Label.Name}\n\n";
        
        foreach (var label in ExternLabels)
        {
            result += $"extern {label.Name}\n";
        }
        result += "\n";

        result += "default rel\n\n";
        
        result += TextSectionStr;

        result += mainSubroutine.ToAsmString();
        result += "\n";

        foreach (var subroutine in otherSubroutines)
        {
            result += subroutine.ToAsmString();
            result += "\n";
        }

        result += DataSectionStr;
        
        foreach (var item in _allStaticStringData.Values)
        {
            result += GetDataDeclaration(item.Value, item.Name);
        }
        foreach (var item in _allStaticFloatData.Values)
        {
            result += GetDataDeclaration(item.Value, item.Name);
        }
        foreach (var item in _allStaticIntData.Values)
        {
            result += GetDataDeclaration(item.Value, item.Name);
        }
        
        return result;
    }

    public static string TextSectionStr = "section .text\n\n";
    public static string DataSectionStr = "section .data\n";

    public static readonly int SignBitMask32 = -2147483648;

    private static Dictionary<string, StaticData<int>> _allStaticIntData = new();
    private static Dictionary<int, string> _declaredInts = new();

    private static Dictionary<string, StaticData<float>> _allStaticFloatData = new();
    private static Dictionary<float, string> _declaredFloats = new();

    private static Dictionary<string, StaticData<string>> _allStaticStringData = new();
    private static Dictionary<string, string> _declaredStrings = new();

    public static StaticData<int> GetOrCreateStaticIntData(int value)
    {
        if (_declaredInts.TryGetValue(value, out var name))
        {
            return _allStaticIntData[name];
        }

        var newName = $"int{_declaredInts.Count}";
        var newData = new StaticData<int>(newName, value, 4);
        _declaredInts.Add(value, newName);
        _allStaticIntData.Add(newName, newData);
        return newData;
    }

    public static StaticData<float> GetOrCreateStaticFloatData(float value)
    {
        if (_declaredFloats.TryGetValue(value, out var name))
        {
            return _allStaticFloatData[name];
        }

        var newName = $"f{_declaredFloats.Count}";
        var newData = new StaticData<float>(newName, value, 4);
        _declaredFloats.Add(value, newName);
        _allStaticFloatData.Add(newName, newData);
        return newData;
    }

    public static StaticData<string> GetOrCreateStaticStringData(string value)
    {
        if (_declaredStrings.TryGetValue(value, out var name))
        {
            return _allStaticStringData[name];
        }

        var newName = $"str{_declaredStrings.Count}";
        var newData = new StaticData<string>(newName, value, 1);
        _declaredStrings.Add(value, newName);
        _allStaticStringData.Add(newName, newData);
        return newData;
    }

    // NOTE: '0': closing zero
    public static string GetDataDeclaration(string value, string name) => $"    {name}: db \"{value}\", 0\n";

    public static string GetDataDeclaration(float value, string name)
    {
        var formatInfo = new NumberFormatInfo
        {
            NumberDecimalSeparator = "."
        };
        var floatStr = value.ToString(formatInfo);
        return $"    {name}: dd {floatStr}\n";
    }

    public static string GetDataDeclaration(int value, string name) =>    $"    {name}: dd {value}\n";

    public static Label GetPrintLabelForType(PyType type)
    {
        switch (type)
        {
            case PyType.Int:
                return PrintIntLabel;
            case PyType.Float:
                return PrintFloatLabel;
            case PyType.Boolean:
                return PrintBoolLabel;
            case PyType.String:
                return PrintLabel;
            // case PyType.Double:
            //     break;
            // case PyType.List:
            //     break;
            default:
                throw new NotImplementedException();
        }
    }
}