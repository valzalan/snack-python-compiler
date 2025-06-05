using PythonCompiler.Codegen;
using PythonCompiler.Ir;
using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

// NOTE: x86-64 Intel CoreI7 MacOs
// TODO: Avoid name collisions later
public class Generator
{
    public List<Subroutine> Subroutines = [];
    
    public static Label MainLabel = new("_main");
    
    public void ProcessModule(Module module)
    {
        var main = new Builder(MainLabel);
        main.Generate(module.Body);
        main.GenExit();
        Subroutines.AddRange(main.ConvertToSubroutines());
    }

    public void ProcessIR(List<IrInstruction> irInstructions)
    {
        var main = new CodeGenerator(MainLabel);
        main.ProcessIr(irInstructions);
        main.GenExit();
        Subroutines.AddRange(main.ConvertToSubroutines());
    }

    public List<Label> ExternLabels =
    [
        PrintLabel,
        PrintBoolLabel,
        PrintIntLabel,
        PrintFloatLabel,
        PrintCharLabel,
        PowLabel,
        RuntimeLabel,
    ];
    
    public static Label PrintLabel = new("print");
    public static Label PrintIntLabel = new("printInt");
    public static Label PrintBoolLabel = new("printBool");
    public static Label PrintFloatLabel = new("printFloat");
    public static Label PrintCharLabel = new("printChar");
    public static Label PowLabel = new("_pow");
    public static Label RuntimeLabel = new("_startRuntime");
    // public static Label GetSymbolTypeLabel = new("_get");
    
    public string GenerateAssemblyFileContent()
    {
        var result = $"global {MainLabel.Name}\n\n";
        
        foreach (var label in ExternLabels)
        {
            result += $"extern {label.Name}\n";
        }

        result += "\n";
        
        result += TextSectionStr;
        foreach (var subroutine in Subroutines)
        {
            result += subroutine;
            result += "\n";
        }

        result += DataSectionStr;
        foreach (var item in DeclaredStrings)
        {
            result += item.GetDeclaringString();
        }
        foreach (var item in DeclaredFloats)
        {
            result += item.GetDeclaringString();
        }
        foreach (var item in DeclaredInts)
        {
            result += item.GetDeclaringString();
        }
        
        return result;
    }

    public static string TextSectionStr = "section .text\n\n";
    public static string DataSectionStr = "section .data\ndefault rel\n";
    
    public static List<StringData> DeclaredStrings = [];
    public static List<FloatData> DeclaredFloats = [];
    public static IntData SignBitMask32 = new("SignBitMask32", -2147483648);
    public static List<IntData> DeclaredInts = [SignBitMask32];

    public static StringData AddStringData(string value, string? name = null)
    {
        name ??= $"strConst{DeclaredStrings.Count}";
        var data = new StringData(name, value);
        DeclaredStrings.Add(data);
        return data;
    }
    
    public static FloatData AddFloatData(float value, string? name = null)
    {
        name ??= $"floatConst{DeclaredFloats.Count}";
        var data = new FloatData(name, value);
        DeclaredFloats.Add(data);
        return data;
    }
}

public class Subroutine
{ 
    public Subroutine(Label label, List<string> lines)
    {
        Label = label;
        Lines = lines;
    }

    public Label Label;
    public List<string> Lines;

    public override string ToString()
    {
        var result = Label.ToString();
        foreach (var line in Lines)
        {
            result += line;
        }
        return result;
    }
}