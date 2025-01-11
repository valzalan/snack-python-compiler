using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

// NOTE: x86-64 Intel CoreI7 MacOs
public static class Generator
{
    public static List<SourceLine> SourceLines = [];
    
    public static Dictionary<string, string> StringConstants = [];

    public static string EntryPointLabelName = "_main";
    // TODO: Avoid name collisions later
    public static string ExitPointLabelName = "exit";

    //TODO: 'LOCK' prefix for atomic exec? check where necessary
    public static void ProcessModule(Module module)
    {
        var builder = new InstructionBuilder();
        SourceLines.Add(new Label(EntryPointLabelName));
        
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
        foreach (var pair in StringConstants)
        {
            result += GetDataLabelStr(pair.Key, pair.Value);
        }
        return result;
    }
    
    public static string PreprocessorStr = 
        $"""
        global {EntryPointLabelName}
        extern _puts
        
        """;

    public static string TextSectionStr = "section .text\n";
    public static string DataSectionStr = "section .data\n";
    
    public static string GetDataLabelStr(string labelName, string labelValue) => 
        $"""
            {labelName}:
            default rel
            db "{labelValue}", 0
         """;
}