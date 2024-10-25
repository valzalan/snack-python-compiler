namespace PythonCompiler.Assembly;

public class DummyGenerator
{
    public const string HiLabelName = "message";
    public const string HiLabelValue = "hi";
    
    public static string GetHelloWorldInstructions()
        => Generator.PreprocessorStr + "\n\n"
                           + Generator.TextSectionStr + "\n"
                           + Generator.GetPrintStr(HiLabelName)
                           + "\n      ret\n\n"
                           + Generator.DataSectionStr + "\n"
                           + Generator.GetDataLabelStr(HiLabelName, HiLabelValue);
    
//     public static string CreateProcedureDefinition(FunctionDef functionDef)
//     {
//         //TODO: Avoid collisions
//         var label = functionDef.Name;
//         var bodyInstructions = CreateInstructions(functionDef.Body);
//         var definitionStr = CreateStackFrame(bodyInstructions);
//         //TODO: Underscore needed?
//         return $"""
//                _{label}:
//                     {definitionStr}
//                """;
//     }
    
    // public static string GenerateAssembly(Module astRoot)
    // {
    //     var instructions = TextSectionStr + "\n";
    //     
    //     foreach (var node in astRoot.Statements)
    //     {
    //         // if (node is Call functionCall)
    //         // {
    //         //     instructions += GenerateInstructionsForFunctionCall(functionCall);
    //         // }
    //     }
    //
    //     var data = DataSectionStr + "\n";
    //
    //     // foreach (var label in _variables)
    //     // {
    //     //     var stringConstant = label as string;
    //     //     data += GetDataLabelStr(HiLabelName, stringConstant);
    //     // }
    //     
    //     return PreprocessorStr + "\n" + instructions + "\n" + data;
    // }

    // static List<Node> _variables = [];
    
    // public static string GenerateInstructionsForFunctionCall(Call functionCall)
    // {
    //     // var function = functionCall.FunctionNode;
    //     //TODO: Builtin special cases
    //     // if (function.Name == "print")
    //     // {
    //     //     var resultStr = "";
    //     //     foreach (var arg in function.Arguments)
    //     //     {
    //     //         _variables.Add(arg);
    //     //         // var dataLabelName = arg.Name;
    //     //         var dataLabelName = HiLabelName;
    //     //         resultStr += GetPrintStr(dataLabelName);
    //     //         resultStr += "\n      ret\n";
    //     //     }
    //     //     return resultStr;
    //     // }
    //     // else
    //     // {
    //     return "";
    //     // }
    // }
}