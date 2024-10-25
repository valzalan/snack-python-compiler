using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

//NOTE: x86-64 Intel CoreI7 MacOs
public static class Generator
{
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
    
    public static string GenerateInstructions(Node node)
    {
        // Root nodes
        if (node is Module module)
        {
            return GenerateInstructionsForModule(module);
        }
        // Import nodes
        
        // Expression nodes
        else if (node is Expr expr)
        {
            return GenerateInstructionsForExpr(expr);
        }
        else if (node is Call call)
        {
            return GenerateInstructionsForCall(call);
        }
        // Statement nodes
        else if (node is Add add)
        {
            return GenerateInstructionsForAdd(add);
        }
        else if (node is Assign assign)
        {
            return GenerateInstructionsForAssign(assign);
        }
        // Definition nodes
        else if (node is FunctionDef functionDef)
        {
            return GenerateInstructionsForFunctionDef(functionDef);
        }
        // Control flow nodes
        
        
        else
        {
            throw new ArgumentException();
        }

        return null;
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
        return null;
    }
    
    public static string GenerateInstructionsForAdd(Add add)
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