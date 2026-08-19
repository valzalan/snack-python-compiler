using System.Globalization;
using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Runtime;

namespace PythonCompiler.Codegen;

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
        foreach (var label in RuntimeFunctions.GetAllLabels())
        {
            result += $"extern {label.Name}\n";
        }

        result += $"extern {NoneObject.Name}\n";
        result += $"extern {TrueObject.Name}\n";
        result += $"extern {FalseObject.Name}\n";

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
        
        foreach (var item in _allDeclaredStringData.Values)
        {
            result += GetDataDeclaration(item.Value, item.Name);
        }
        foreach (var item in _allDeclaredFloatData.Values)
        {
            result += GetDataDeclaration(item.Value, item.Name);
        }
        foreach (var item in _allDeclaredIntData.Values)
        {
            result += GetDataDeclaration(item.Value, item.Name);
        }
        
        return result;
    }

    public static string TextSectionStr = "section .text\n\n";
    public static string DataSectionStr = "section .data\n";

    public static readonly int SignBitMask32 = -2147483648;

    public static readonly Label NoneObject = new("_noneObject", true);
    public static readonly Label TrueObject = new("_trueObject", true);
    public static readonly Label FalseObject = new("_falseObject", true);

    private static Dictionary<string, DeclaredData<int>> _allDeclaredIntData = new();
    private static Dictionary<int, string> _declaredIntValues = new();

    //TODO: Rename to double?
    private static Dictionary<string, DeclaredData<double>> _allDeclaredFloatData = new();
    private static Dictionary<double, string> _declaredFloatValues = new();

    private static Dictionary<string, DeclaredData<string>> _allDeclaredStringData = new();
    private static Dictionary<string, string> _declaredStringValues = new();

    public static DeclaredData<int> DeclareIntData(int value)
    {
        if (_declaredIntValues.TryGetValue(value, out var name))
        {
            return _allDeclaredIntData[name];
        }

        var newName = $"int{_declaredIntValues.Count}";
        var newData = new DeclaredData<int>(newName, value, 4);
        _declaredIntValues.Add(value, newName);
        _allDeclaredIntData.Add(newName, newData);
        return newData;
    }

    public static DeclaredData<double> DeclareFloatData(double value)
    {
        if (_declaredFloatValues.TryGetValue(value, out var name))
        {
            return _allDeclaredFloatData[name];
        }

        var newName = $"f{_declaredFloatValues.Count}";
        var newData = new DeclaredData<double>(newName, value, 4);
        _declaredFloatValues.Add(value, newName);
        _allDeclaredFloatData.Add(newName, newData);
        return newData;
    }

    public static DeclaredData<string> DeclareStringData(string value)
    {
        if (_declaredStringValues.TryGetValue(value, out var name))
        {
            return _allDeclaredStringData[name];
        }

        var newName = $"str{_declaredStringValues.Count}";
        var newData = new DeclaredData<string>(newName, value, 1);
        _declaredStringValues.Add(value, newName);
        _allDeclaredStringData.Add(newName, newData);
        return newData;
    }

    public static string GetDataDeclaration(string value, string name)
    {
        //TODO: Add literal string instead of byte array when possible. (for better readability)
        var bytes = System.Text.Encoding.UTF8.GetBytes(value);
        var parts = bytes.Select(b => b.ToString()).Append("0");
        return $"    {name}: db {string.Join(", ", parts)}\n";
    }
    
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
}