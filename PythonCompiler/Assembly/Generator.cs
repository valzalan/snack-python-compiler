using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

// NOTE: x86-64 Intel CoreI7 MacOs
public static class Generator
{
    public static List<SourceLine> SourceLines = [];
    
    public static string EntryPointLabelName = "_main";
    // TODO: Avoid name collisions later
    public static string ExitPointLabelName = "exit";

    //TODO: 'LOCK' prefix for atomic exec? check where necessary
    public static void ProcessModule(Module module)
    {
        var builder = new InstructionBuilder(EntryPointLabelName);
        
        builder.AddInstructions(module.Body);
        builder.AddNewLocalLabel(ExitPointLabelName);
        builder.AddExitInstructions();
        
        SourceLines.AddRange(builder.Instructions);
    }

    public static string GenerateAssemblyFileContent()
    {
        var result = PreprocessorStr;
        result += TextSectionStr;

        foreach (var line in SourceLines)
        {
            result += line;
        }

        result += DataSectionStr;
        
        foreach (var item in StringConstants)
        {
            result += item;
        }
        
        return result;
    }
    
    public static string PreprocessorStr = 
        $"""
        global {EntryPointLabelName}
        extern _printf
        
        """;

    public static string TextSectionStr = "section .text\n";
    public static string DataSectionStr = "section .data\ndefault rel\n";

    //TODO: Collisions later?
    public static StringConstant PrintfIntFormat = new("printfIntFormat", "%d");
    public static StringConstant BoolTrue = new("boolTrue", "True");
    public static StringConstant BoolFalse = new("boolFalse", "False");
    public static List<StringConstant> StringConstants = [PrintfIntFormat, BoolTrue, BoolFalse];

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
        return $"""
                   {Name}:
                   db "{Value}", 10, 0
                   
                """;
    }
}