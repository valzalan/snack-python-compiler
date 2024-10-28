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
        if (node is Call call)
        {
            return call.GenerateInstructions();
        }
        if (node is BinOp binOp)
        {
            return binOp.GenerateInstructions(scope);
        }
        if (node is Assign assign)
        {
            return assign.GenerateInstructions(scope);
        }
        if (node is Return retNode)
        {
            return retNode.GenerateInstructions();
        }

        throw new NotImplementedException();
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
    
    public static List<Instruction> StoreLocalIntVariable(Scope scope, string name, int value)
    {
        var result = new List<Instruction>();
        var int32Size = 4;
        
        // Make room for a 4-byte local variable
        result.Add(new Instructions.Sub(Registers.StackPointer_RSP, int32Size));

        var offset = (scope.LocalVariables.Count + 1) * int32Size * -1;
        
        var address = new MemoryLocation(Registers.FramePointer_RBP, offset);
        // Store value in the local variable
        result.Add(new Instructions.Mov(address, value));
        
        scope.LocalVariables.Add(name, new IntVariable(name, value, address));
        
        return result;
    }

    public static List<Instruction> LoadLocalIntVariable(Scope scope, Register destination, string name)
    {
        var address = scope.LocalVariables[name].Location;
        return [new Instructions.Mov(destination, address)];
    }
    
    public static List<Instruction> CreateStackFrame(List<Instruction> body)
    {
        var result = new List<Instruction>();
        
        // Save the old base pointer
        result.Add(new Instructions.Push(Registers.FramePointer_RBP));
        // Set the new base pointer
        result.Add(new Instructions.Mov(Registers.FramePointer_RBP, Registers.StackPointer_RSP));
        
        result.AddRange(body);
        
        // Clean up local variables
        result.Add(new Instructions.Mov(Registers.StackPointer_RSP, Registers.FramePointer_RBP));
        // Restore the old base pointer
        result.Add(new Instructions.Pop(Registers.FramePointer_RBP));
        // Return
        result.Add(new Instructions.Ret());
        
        return result;
    }
    
    public static string GetPrintStr(string labelName) => 
        $"""
                 sub rsp, 8
                 lea rdi, [{labelName}]
                 call _puts
                 add rsp, 8
         """;
}

public class Subroutine
{
    public Subroutine(string label, List<Instruction> instructions)
    {
        Label = label;
        Instructions = instructions;
    }

    public string Label;
    public List<Instruction> Instructions;

    public override string ToString()
    {
        var result = $"{Label}:";
        foreach (var instr in Instructions)
        {
            result += $"    {instr}";
        }
        return result;
    }
}

public class Scope
{
    public Dictionary<string, IntVariable> LocalVariables = [];
}

public class IntVariable
{
    public IntVariable(string name, int value, MemoryLocation location)
    {
        Name = name;
        Value = value;
        Location = location;
    }

    public string Name;
    public int Value;
    public MemoryLocation Location;
}