using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

//NOTE: x86-64 Intel CoreI7 MacOs
public static class Generator
{
    //TODO: Create context object?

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
        
    }
    
    public static string GenerateInstructions(Node node)
    {
        // Root nodes
        if (node is Module module)
        {
            return GenerateInstructionsForModule(module);
        }
        // Import nodes
        
        // Expression nodes
        if (node is Expr expr)
        {
            return GenerateInstructionsForExpr(expr);
        }
        if (node is Call call)
        {
            return GenerateInstructionsForCall(call);
        }
        // Statement nodes
        if (node is UnaryOp unaryOp)
        {
            return GenerateInstructionsForUnaryOp(unaryOp);
        }
        if (node is BinOp binOp)
        {
            return GenerateInstructionsForBinOp(binOp);
        }
        if (node is Assign assign)
        {
            return GenerateInstructionsForAssign(assign);
        }
        // Definition nodes
        if (node is FunctionDef functionDef)
        {
            return GenerateInstructionsForFunctionDef(functionDef);
        }
        // Control flow nodes
        
        
        throw new ArgumentException();
    }

    public static string GenerateInstructionsForModule(Module module)
    {
        var result = "";
        foreach (var node in module.Statements)
        {
            result += GenerateInstructions(node);
        }
        return result;
    }
    
    public static string GenerateInstructionsForExpr(Expr expr)
    {
        return null;
    }
    
    public static string GenerateInstructionsForCall(Call call)
    {
        //TODO: possible name collisions?
        // Needed?: mov     eax, 0 
        return new Instructions.Call(call.Func.Name).ToString();
    }
    
    public static string GenerateInstructionsForBinOp(BinOp binOp)
    {
        if (binOp.Operator is Add)
        {
            // return new Instructions.Add("", "");
        }

        if (binOp.Operator is Sub)
        {
            // return Instructions.Sub("", "");
        }

        if (binOp.Operator is Mult)
        {
            var multResult = "";
            //TODO: binOp.Left
            for (var i = 0; i < 1; i++)
            {
                // multResult += Instructions.Add("", "");
            }
            return multResult;
        }

        if (binOp.Operator is Div)
        {
            
        }
        
        if (binOp.Operator is Mod)
        {
            
        }

        return null;
    }
    
    public static string GenerateInstructionsForUnaryOp(UnaryOp unaryOp)
    {
        return null;
    }
    
    public static string GenerateInstructionsForAssign(Assign assign)
    {
        return null;
    }
    
    public static string GenerateInstructionsForFunctionDef(FunctionDef functionDef)
    {
        return null;
    }
    
    //TODO: add exit instr.
    public const string PreprocessorStr = 
        """
        global _main
        extern _puts
        """;

    public const string TextSectionStr = 
        """
        section .text
            _main:
        """;

    public const string DataSectionStr = "section .data";

    public static string GetDataLabelStr(string labelName, string labelValue) => 
        $"""
            {labelName}:
            default rel
            db "{labelValue}", 0
         """;
    
    public static string CreateStackFrame(string body)
    {
        //TODO: Check stack pointers
        return $"""
               push    rbp
               mov     rbp, rsp
               {body}
               pop     rbp
               ret
               """;
    }
    
    public static string GetPrintStr(string labelName) => 
        $"""
                 sub rsp, 8
                 lea rdi, [{labelName}]
                 call _puts
                 add rsp, 8
         """;
}