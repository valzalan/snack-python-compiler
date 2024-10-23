using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public class AssemblyInstructions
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

    //TODO: remove
    public const string HiLabelName = "message";
    public const string HiLabelValue = "hi";

    public static string GetPrintStr(string labelName) => 
        $"""
                 sub rsp, 8
                 lea rdi, [{labelName}]
                 call _puts
                 add rsp, 8
         """;

    public static string GenerateAssembly(Module astRoot)
    {
        var instructions = TextSectionStr + "\n";
        // foreach (var expr in astRoot.Expressions)
        // {
        //     if (expr is FunctionCall functionCall)
        //     {
        //         instructions += GenerateInstructionsForFunctionCall(functionCall);
        //     }
        // }

        var data = DataSectionStr + "\n";

        // foreach (var label in _variables)
        // {
        //     var stringConstant = label.Constant as string;
        //     data += GetDataLabelStr(HiLabelName, stringConstant);
        // }
        
        return PreprocessorStr + "\n" + instructions + "\n" + data;
    }

    // static List<Variable> _variables = [];

    public static string GenerateInstructionsForFunctionCall(Call functionCall)
    {
        // var function = functionCall.FunctionNode;
        //TODO: Builtin special cases
        // if (function.Name == "print")
        // {
        //     var resultStr = "";
        //     foreach (var arg in function.Arguments)
        //     {
        //         _variables.Add(arg);
        //         // var dataLabelName = arg.Name;
        //         var dataLabelName = HiLabelName;
        //         resultStr += GetPrintStr(dataLabelName);
        //         resultStr += "\n      ret\n";
        //     }
        //     return resultStr;
        // }
        // else
        // {
        return "";
        // }
    }

    public static string GetHelloWorldInstructions()
        => PreprocessorStr + "\n\n"
                           + TextSectionStr + "\n"
                           + GetPrintStr(HiLabelName)
                           + "\n      ret\n\n"
                           + DataSectionStr + "\n"
                           + GetDataLabelStr(HiLabelName, HiLabelValue);

    public static string GetDataLabelStr(string labelName, string labelValue) => 
        $"""
            {labelName}:
            default rel
            db "{labelValue}", 0
         """;
}