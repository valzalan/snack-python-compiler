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

        var scope = new Scope();
        //TODO: Refine node type filter
        var topLevelStatements = module.Body.Where(node => node is not FunctionDef).ToList();
        var entryInstructions = new List<Instruction>();
        foreach (var node in topLevelStatements)
        {
            entryInstructions.AddRange(CreateInstructions(node, scope));
        }
        var entrySubroutine = new Subroutine(EntryPointLabel, entryInstructions);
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
        var instructions = new List<Instruction>();
        var scope = new Scope();
        foreach (var node in functionDef.Body)
        {
            instructions.AddRange(CreateInstructions(node, scope));
        }
        var subroutine = new Subroutine(functionDef.Name, instructions);
        Subroutines.Add(functionDef.Name, subroutine);
    }

    public static List<Instruction> CreateInstructions(Node node, Scope scope)
    {
        var instructionBuilder = new InstructionBuilder(scope);
        if (node is Call callNode)
        {
            instructionBuilder.AddInstructions(callNode);
        }
        else if (node is Assign assignNode)
        {
            instructionBuilder.AddInstructions(assignNode);
        }
        else if (node is Return retNode)
        {
            instructionBuilder.AddInstructions(retNode);
        }
        else
        {
            throw new NotImplementedException();
        }
        return instructionBuilder.Instructions;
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