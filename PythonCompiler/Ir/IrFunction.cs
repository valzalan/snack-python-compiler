using PythonCompiler.Assembly;
using PythonCompiler.Ast;

namespace PythonCompiler.Ir;

//TODO: From cranelift: When entering a function, the incoming function parameters are passed as arguments to the entry BB's parameters.
public class IrFunction
{
    // public IrFunction(string name, List<Arg> arguments, IrControlFlowGraph cfg)
    // {
    //     Name = name;
    //     Arguments = arguments;
    //     Cfg = cfg;
    // }
    //
    // public string Name;
    // public List<Arg> Arguments;
    // public IrControlFlowGraph Cfg;
    //
    // public void Print()
    // {
    //     Console.WriteLine($"define {Name}({GetArgString()}) {{");
    //     // Cfg.Entry.PrintInstructions();
    //     foreach (var block in Cfg.LayoutBlocks())
    //     {
    //         // if (block.Id == Cfg.Entry.Id) continue;
    //         // Console.WriteLine();
    //         // Console.WriteLine($"{block.Id}:");
    //         // block.PrintShortInfo();
    //         block.PrintDebugHeader();
    //         block.PrintInstructions();
    //     }
    //     Console.WriteLine("}");
    //     Console.WriteLine();
    // }
    //
    // public string GetIrFileContent()
    // {
    //     var result = $"define {Name}({GetArgString()}) {{\n";
    //     result += Cfg.Entry.GetIrString();
    //     foreach (var block in Cfg.LayoutBlocks())
    //     {
    //         if (block.Id == Cfg.Entry.Id) continue;
    //         result += $"{block.Id}:\n";
    //         result += block.GetIrString();
    //     }
    //     result += "}\n\n";
    //     return result;
    // }
    //
    // private string GetArgString()
    // {
    //     var count = Arguments.Count;
    //     var result = "";
    //     for (var i = 0; i < count; i++)
    //     {
    //         var arg = Arguments[i];
    //         var type = arg.Type.ToString().ToLower();
    //         result += $"{type} {arg.Name}";
    //         if (count > 1 && i != count - 1)
    //         {
    //             result += ", ";
    //         }
    //     }
    //     return result;
    // }
}