using System.Globalization;
using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Codegen;

public class AssemblyEmitter
{
    public string GenerateFileContent()
    {
        var result = "";
        
        foreach (var global in _globalLabels)
        {
            result += $"global {global}\n";
        }
        result += "\n";
        foreach (var ext in ExternLabels)
        {
            result += $"extern {ext}\n";
        }

        result += "\n";

        result += "default rel\n\n";
        
        result += TextSectionStr;

        foreach (var subroutine in _subroutines)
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
    
    private List<Subroutine> _subroutines = [];

    public void AddSubroutine(Subroutine subroutine)
    {
        ProcessSubroutine(subroutine);
        _subroutines.Add(subroutine);
    }

    public void AddSubroutines(List<Subroutine> subroutines)
    {
        foreach (var item in subroutines)
        {
            AddSubroutine(item);
        }
    }

    private void ProcessSubroutine(Subroutine subroutine)
    {
        _globalLabels.Add(subroutine.Label.ToString());
        foreach (var instr in subroutine.Instructions)
        {
            foreach (var label in instr.CollectLabels().Where(l => l.IsExtern))
            {
                ExternLabels.Add(label.ToString());
            }
        }
    }

    private HashSet<string> _globalLabels = [];
    public HashSet<string> ExternLabels = [];

    public static string TextSectionStr = "section .text\n\n";
    public static string DataSectionStr = "section .data\n";

    public static readonly int SignBitMask32 = -2147483648;

    public static readonly MemoryAddress NoneObject = new(new Label("noneObject", true));
    public static readonly MemoryAddress TrueObject = new(new Label("trueObject", true));
    public static readonly MemoryAddress FalseObject = new(new Label("falseObject", true));
    // public static readonly Label NoneObject = new("_noneObject", true);
    // public static readonly Label TrueObject = new("_trueObject", true);
    // public static readonly Label FalseObject = new("_falseObject", true);

    private Dictionary<string, DeclaredData<int>> _allDeclaredIntData = new();
    private Dictionary<int, string> _declaredIntValues = new();

    //TODO: Rename to double?
    private Dictionary<string, DeclaredData<double>> _allDeclaredFloatData = new();
    private Dictionary<double, string> _declaredFloatValues = new();

    private Dictionary<string, DeclaredData<string>> _allDeclaredStringData = new();
    private Dictionary<string, string> _declaredStringValues = new();

    public DeclaredData<int> DeclareIntData(int value)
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

    public DeclaredData<double> DeclareFloatData(double value)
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

    public DeclaredData<string> DeclareStringData(string value)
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

    public string GetDataDeclaration(string value, string name)
    {
        //TODO: Add literal string instead of byte array when possible. (for better readability)
        // Or just add a comment above it
        var bytes = System.Text.Encoding.UTF8.GetBytes(value);
        var parts = bytes.Select(b => b.ToString()).Append("0");
        return $"    {name}: db {string.Join(", ", parts)}\n";
    }
    
    public string GetDataDeclaration(double value, string name)
    {
        var formatInfo = new NumberFormatInfo
        {
            NumberDecimalSeparator = "."
        };
        var floatStr = value.ToString("0.0########", formatInfo);
        return $"    {name}: dq {floatStr}\n";
    }

    public string GetDataDeclaration(int value, string name) =>    $"    {name}: dd {value}\n";
}