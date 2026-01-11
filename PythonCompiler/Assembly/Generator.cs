using System.Globalization;
using PythonCompiler.Codegen;
using PythonCompiler.Ir;
using PyType = PythonCompiler.Codegen.PyType;

namespace PythonCompiler.Assembly;

/// <summary>
/// Constructs an x86 asm source file. External C functions and static data allocations are declared here.
/// </summary>

// NOTE: x86-64 Intel CoreI7 MacOs
// TODO: Avoid name collisions later
// TODO: Rename?
// EBBŐL CSAK EGY LEHET MÉG
public class Generator
{
    public List<Subroutine> Subroutines = [];
    
    public static Label MainLabel = new("_main");

    //TODO: RENAME
    public void ProcessIr(IrBuilder irBuilder)
    {
        var main = new CodeGenerator(MainLabel);
        main.Emit(AsmOp.Call, StartRuntimeLabel);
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
        PrintUnknownLabel,
        
        PowLabel,
        
        StartRuntimeLabel,
        StopRuntimeLabel,
        CreateListLabel,
        
        AppendListItem_int_Label,
        AppendListItem_float_Label,
        AppendListItem_bool_Label,
        
        SetListItem_int_Label,
        SetListItem_float_Label,
        SetListItem_bool_Label,
        
        GetListItem_int_Label,
        GetListItem_float_Label,
        GetListItem_bool_Label,
        GetListItem_unknown_Label,
        
        SetListItemTypeLabel,
        GetListItemTypeLabel,
    ];
    
    public static Label PrintLabel = new("print");
    public static Label PrintIntLabel = new("printInt");
    public static Label PrintBoolLabel = new("printBool");
    public static Label PrintFloatLabel = new("printFloat");
    public static Label PrintCharLabel = new("printChar");
    public static Label PrintUnknownLabel = new("printUnknown");
    
    public static Label PowLabel = new("_pow");
    
    public static Label StartRuntimeLabel = new("_startRuntime");
    public static Label StopRuntimeLabel = new("_stopRuntime");
    public static Label CreateListLabel = new("_createList");
    
    public static Label AppendListItem_int_Label = new("_appendListItem_int");
    public static Label AppendListItem_float_Label = new("_appendListItem_float");
    public static Label AppendListItem_bool_Label = new("_appendListItem_bool");
    
    public static Label SetListItem_int_Label = new("_setListItem_int");
    public static Label SetListItem_float_Label = new("_setListItem_float");
    public static Label SetListItem_bool_Label = new("_setListItem_bool");

    public static Label GetListItem_int_Label = new("_getListItem_int");
    public static Label GetListItem_float_Label = new("_getListItem_float");
    public static Label GetListItem_bool_Label = new("_getListItem_bool");
    public static Label GetListItem_unknown_Label = new("_getListItem_unknown");
    
    public static Label SetListItemTypeLabel = new("_setListItemType");
    public static Label GetListItemTypeLabel = new("_getListItemType");

    public string GenerateAssemblyFileContent()
    {
        var result = $"global {MainLabel.Name}\n\n";
        
        foreach (var label in ExternLabels)
        {
            result += $"extern {label.Name}\n";
        }

        result += "\n";

        result += "default rel\n\n";
        
        result += TextSectionStr;
        foreach (var subroutine in Subroutines)
        {
            result += subroutine;
            result += "\n";
        }

        result += DataSectionStr;
        
        foreach (var item in DeclaredStrings)
        {
            result += GetDataDeclaration(item.Key, item.Value);
        }
        foreach (var item in DeclaredFloats)
        {
            result += GetDataDeclaration(item.Key, item.Value);
        }
        foreach (var item in DeclaredInts)
        {
            result += GetDataDeclaration(item.Key, item.Value);
        }
        
        return result;
    }

    public static string TextSectionStr = "section .text\n\n";
    public static string DataSectionStr = "section .data\n";
    
    public static Dictionary<string, string> DeclaredStrings = [];
    public static Dictionary<float, string> DeclaredFloats = [];
    
    public static MemoryLocation SignBitMask32 = new("SignBitMask32");
    
    public static Dictionary<int, string> DeclaredInts = new()
    {
        {-2147483648, SignBitMask32.DataLabel!}
    };
    
    public static string AddStringConstant(string value)
    {
        if (DeclaredStrings.TryGetValue(value, out var name))
        {
            return name;
        }

        name ??= $"str{DeclaredStrings.Count}";
        DeclaredStrings.Add(value, name);
        return name;
    }
    
    public static string AddFloatConstant(float value)
    {
        if (DeclaredFloats.TryGetValue(value, out var name))
        {
            return name;
        }
        
        name ??= $"f{DeclaredFloats.Count}";
        DeclaredFloats.Add(value, name);
        return name;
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