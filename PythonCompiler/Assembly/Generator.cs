using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

// NOTE: x86-64 Intel CoreI7 MacOs
public static class Generator
{
    public static List<Subroutine> Subroutines = [];
    public static Dictionary<string, string> StringConstants = [];

    public static string EntryPointLabel = "_main";
    // TODO: Avoid name collisions later
    public static string ExitPointLabel = ".exit";

    //TODO: 'LOCK' prefix for atomic exec? check where necessary
    public static void ProcessModule(Module module)
    {
        var topLevelScope = new Scope();
        
        var builder = new InstructionBuilder(topLevelScope);
        builder.AddInstructions(module.Body);
        builder.StartNewLabelSection(ExitPointLabel);
        builder.AddExitInstructions();
        
        AddNewSubroutine(builder, EntryPointLabel);
    }

    public static void AddNewSubroutine(InstructionBuilder builder, string label)
    {
        var subroutine = new Subroutine(label, builder);
        Subroutines.Add(subroutine);
    }

    public static string GenerateAssemblyFileContent()
    {
        var result = PreprocessorStr;
        result += TextSectionStr;
        foreach (var subroutine in Subroutines)
        {
            result += subroutine;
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
        global {EntryPointLabel}
        extern _puts
        
        """;

    public static string TextSectionStr = "section .text\n";
    public static string DataSectionStr = "section .data\n";

    // TODO:
    public static string GetDataLabelStr(string labelName, string labelValue) => 
        $"""
            {labelName}:
            default rel
            db "{labelValue}", 0
         """;
}