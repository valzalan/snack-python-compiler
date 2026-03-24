using System.Globalization;
using PyType = PythonCompiler.Ir.PyType;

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
    public static string GenerateAssemblyFileContent(Subroutine mainSubroutine, List<Subroutine> otherSubroutines)
    {
        var result = $"global {mainSubroutine.Label.Name}\n\n";

        //TODO: Only add actually used labels
        foreach (var label in ExternLabels.GetAllLabels())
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

    //TODO: Rename to double?
    private static Dictionary<string, StaticData<double>> _allStaticFloatData = new();
    private static Dictionary<double, string> _declaredFloats = new();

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

    public static StaticData<double> GetOrCreateStaticFloatData(double value)
    {
        if (_declaredFloats.TryGetValue(value, out var name))
        {
            return _allStaticFloatData[name];
        }

        var newName = $"f{_declaredFloats.Count}";
        var newData = new StaticData<double>(newName, value, 4);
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

    public static string GetDataDeclaration(double value, string name)
    {
        var formatInfo = new NumberFormatInfo
        {
            NumberDecimalSeparator = "."
        };
        var floatStr = value.ToString("0.0########", formatInfo);
        return $"    {name}: dq {floatStr}\n";
    }

    public static string GetDataDeclaration(int value, string name) =>    $"    {name}: dd {value}\n";

    public static Label GetPrintLabelForType(PyType type)
    {
        switch (type)
        {
            case PyType.Int:
                return ExternLabels.PrintInt;
            case PyType.Float:
                return ExternLabels.PrintFloat;
            case PyType.Boolean:
                return ExternLabels.PrintBool;
            case PyType.String:
                return ExternLabels.Print;
            // case PyType.Double:
            //     break;
            // case PyType.List:
            //     break;
            default:
                throw new NotImplementedException();
        }
    }
}