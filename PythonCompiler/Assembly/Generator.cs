using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

//NOTE: x86-64 Intel CoreI7 MacOs
public static class Generator
{
    public static Dictionary<string, Subroutine> Subroutines = [];
    public static Dictionary<string, string> StringConstants = [];

    public static string EntryPointLabel = "_main";

    //TODO: add exit instr?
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
        foreach (var node in topLevelStatements)
        {
            CreateInstructions(builder, node);
        }
        var entrySubroutine = new Subroutine(EntryPointLabel, builder.Instructions);
        Subroutines.Add(EntryPointLabel, entrySubroutine);
    }
    
    public static string GenerateAssemblyFileContent()
    {
        var result = PreprocessorStr;
        
        result += TextSectionStr;
        foreach (var subroutine in Subroutines.Values)
        {
            result += $"{subroutine.Label}:\n";
            foreach (var instr in subroutine.Instructions)
            {
                result += instr.ToString();
            }
        }

        result += DataSectionStr;
        foreach (var pair in StringConstants)
        {
            result += GetDataLabelStr(pair.Key, pair.Value);
        }
        return result;
    }
    
    public static void CreateSubroutine(FunctionDef functionDef)
    {
        var builder = new InstructionBuilder();
        //TODO: Around call instruction instead?
        builder.BeginStackFrame();
        foreach (var node in functionDef.Body)
        {
            CreateInstructions(builder, node);
        }
        builder.EndStackFrame();
        var subroutine = new Subroutine(functionDef.Name, builder.Instructions);
        Subroutines.Add(functionDef.Name, subroutine);
    }

    public static void CreateInstructions(InstructionBuilder builder, Node node)
    {
        switch (node)
        {
            case Call call:
                builder.AddInstructions(call);
                break;
            case Assign assign:
                builder.AddInstructions(assign);
                break;
            case Return ret:
                builder.AddInstructions(ret);
                break;
            default:
                throw new NotImplementedException();
        }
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