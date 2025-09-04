using PythonCompiler.Codegen;
using PythonCompiler.Ir;
using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

// NOTE: x86-64 Intel CoreI7 MacOs
// TODO: Avoid name collisions later

//TODO: RENAME THIS BASTARD
// EBBŐL CSAK EGY LEHET MÉG
public class Generator
{
    public List<Subroutine> Subroutines = [];
    
    public static Label MainLabel = new("_main");

    //TODO: RENAME
    public void ProcessIr(IrBuilder irBuilder)
    {
        var main = new CodeGenerator(MainLabel);
        main.Emit(new Instructions.Call(StartRuntimeLabel));
        main.ProcessIr(irBuilder.IrInstructions);
        main.GenExit();
        Subroutines.Add(new Subroutine(main.Label, main.Lines));

        foreach (var builder in irBuilder.FunctionBuilders)
        {
            var function = new CodeGenerator(builder.Name);
            function.ProcessIr(builder.IrInstructions);
            //TODO: Prologue and epilogue
            Subroutines.Add(new Subroutine(function.Label, function.Lines));
        }
    }

    public List<Label> ExternLabels =
    [
        PrintLabel,
        PrintBoolLabel,
        PrintIntLabel,
        PrintFloatLabel,
        PrintCharLabel,
        PowLabel,
        StartRuntimeLabel,
        StopRuntimeLabel,
        AddListItemLabel,
        CreateListLabel,
        GetListItemLabel,
    ];
    
    public static Label PrintLabel = new("print");
    public static Label PrintIntLabel = new("printInt");
    public static Label PrintBoolLabel = new("printBool");
    public static Label PrintFloatLabel = new("printFloat");
    public static Label PrintCharLabel = new("printChar");
    
    public static Label PowLabel = new("_pow");
    
    public static Label StartRuntimeLabel = new("_startRuntime");
    public static Label StopRuntimeLabel = new("_stopRuntime");
    public static Label CreateListLabel = new("_createList");
    public static Label AddListItemLabel = new("_addListItem");
    public static Label GetListItemLabel = new("_getListItem");
    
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