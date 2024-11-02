using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

// NOTE: x86-64 Intel CoreI7 MacOs
public static class Generator
{
    public static Dictionary<string, Subroutine> Subroutines = [];
    public static Dictionary<string, string> StringConstants = [];

    public static string EntryPointLabel = "_main";
    // TODO: Use non-colliding name
    public static string ExitPointLabel = "exit";

    //TODO: 'LOCK' prefix for atomic exec? check where necessary
    public static void ProcessModule(Module module)
    {
        //TODO: Add other def types
        module.Body.Where(node => node is FunctionDef)
            .Cast<FunctionDef>()
            .ToList()
            .ForEach(CreateSubroutine);

        var builder = new InstructionBuilder();
        //TODO: Refine node type filter
        var topLevelStatements = module.Body.Where(node => node is not FunctionDef).ToList();
        builder.AddInstructions(topLevelStatements);
        var entrySubroutine = new Subroutine(EntryPointLabel, builder.Instructions, builder.LocalIfSubroutines);
        Subroutines.Add(EntryPointLabel, entrySubroutine);

        var exitBuilder = new InstructionBuilder();
        exitBuilder.AddExitInstructions();
        Subroutines.Add(ExitPointLabel, new Subroutine(ExitPointLabel, exitBuilder.Instructions));
    }

    public static string GenerateAssemblyFileContent()
    {
        var result = PreprocessorStr;
        result += TextSectionStr;
        foreach (var subroutine in Subroutines.Values)
        {
            result = AppendSubroutineInstructions(result, subroutine);
            foreach (var localSubroutine in subroutine.LocalSubroutines)
            {
                result = AppendSubroutineInstructions(result, localSubroutine);
            }
        }

        result += DataSectionStr;
        foreach (var pair in StringConstants)
        {
            result += GetDataLabelStr(pair.Key, pair.Value);
        }
        return result;
    }

    public static string AppendSubroutineInstructions(string content, Subroutine subroutine)
    {
        content += $"{subroutine.Label}:\n";
        foreach (var instr in subroutine.Instructions)
        {
            content += instr.ToString();
        }
        return content;
    }
    
    public static void CreateSubroutine(FunctionDef functionDef)
    {
        var builder = new InstructionBuilder();
        //TODO: Around call instruction instead?
        builder.BeginStackFrame();
        builder.AddInstructions(functionDef.Body);
        builder.EndStackFrame();
        var subroutine = new Subroutine(functionDef.Name, builder.Instructions);
        Subroutines.Add(functionDef.Name, subroutine);
    }
    
    public static string PreprocessorStr = 
        $"""
        global {EntryPointLabel}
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
    
    public static string GetPrintStr(string labelName) => 
        $"""
                 sub rsp, 8
                 lea rdi, [{labelName}]
                 call _puts
                 add rsp, 8
         """;
}