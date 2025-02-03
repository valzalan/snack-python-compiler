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

    public List<Label> ExternLabels =
    [
        PrintLabel,
        PrintBoolLabel,
        PrintIntLabel,
        PowerLabel
    ];
    
    public static Label PrintLabel = new("print");
    public static Label PrintIntLabel = new("printInt");
    public static Label PrintBoolLabel = new("printBool");
    public static Label PowerLabel = new("pow");
    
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
        foreach (var item in StringConstants)
        {
            result += item;
        }
        
        return result;
    }

    public static string TextSectionStr = "section .text\n\n";
    public static string DataSectionStr = "section .data\ndefault rel\n";
    
    public static List<StringConstant> StringConstants = [];

    public static StringConstant AddStringConstant(string value, string? name = null)
    {
        name ??= $"strConst{StringConstants.Count}";
        var strConst = new StringConstant(name, value);
        StringConstants.Add(strConst);
        return strConst;
    }
}

public class StringConstant
{
    public StringConstant(string name, string value)
    {
        Name = name;
        Value = value;
        Address = new MemoryLocation(name);
    }

    public string Name;
    public string Value;
    public MemoryLocation Address;

    public override string ToString()
    {
        // NOTE: '10': newline character
        // NOTE: '0': closing zero
        // NOTE: Python print() prints with a closing newline by default
        return $"    {Name}: db \"{Value}\", 10, 0\n";
    }
}

public class Subroutine
{
    public Subroutine(Builder builder)
    {
        Label = builder.Label;
        Lines = builder.Lines;
    }

    public Label Label;
    public List<SourceLine> Lines;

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