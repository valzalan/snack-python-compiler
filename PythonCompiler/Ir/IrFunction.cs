using PythonCompiler.Assembly;
using PythonCompiler.Ast;

namespace PythonCompiler.Ir;

//TODO: From cranelift: When entering a function, the incoming function parameters are passed as arguments to the entry BB's parameters.
public class IrFunction
{
    // public IrFunction(string name, List<Ast.Arg> arguments, List<Node> body, Scope? enclosingScope = null)
    // {
    //     Name = name;
    //     foreach (var arg in arguments)
    //     {
    //         Arguments.Add(new Arg(arg.Name, PyType.Unknown));
    //     }
    //     _body = body;
    //     // _irBuilder = new IrBuilder(enclosingScope);
    //     // Scope = _irBuilder.Scope;
    // }

    // public IrFunction(string name, List<Node> body, Scope? enclosingScope = null) : this(name, [], body, enclosingScope)
    // {
    // }

    // public string Name;
    // public List<Arg> Arguments = [];

    // We might not need an "IrControlFlowGraph" if the IrFunction would just contain the blocks directly.
    // public IrControlFlowGraph Cfg;

    // private List<Node> _body;

    // private IrBuilder _irBuilder;

    // public List<IrFunction> NestedFunctions = [];
    // public List<IrFunction> ClassFunctions = [];

    // public Scope Scope;

    // public void Build()
    // {
    //     //TODO: THIS IS FINE!
    //     for(var i = 0; i < Arguments.Count; i++)
    //     {
    //         var arg = Arguments[i];
    //         var binding = _irBuilder.Scope.CreateNewLocal(arg.Name, arg.Type);
    //         //TODO: THIS IS NOT FINE?
    //         var argReg = Registers.GetArgRegister(i, arg.Type.ToAsmType());
    //
    //         _irBuilder.Emit(new Store(binding.Name, argReg, arg.Type));
    //     }
    //
    //     _irBuilder.Build(_body);
    //
    //     NestedFunctions = _irBuilder.NestedFunctions;
    //     ClassFunctions = _irBuilder.ClassFunctions;
    // }

    //TODO: Rethink IrBuilder and IrFunction relations, this seems like a symptom of a problem
    // public void Emit(IrInstruction instr)
    // {
    //     _irBuilder.Emit(instr);
    // }

    //TODO: Rethink IrBuilder and IrFunction relations, this seems like a symptom of a problem
    // public void FinalizeCfg()
    // {
    //     Cfg = _irBuilder.FinalizeCfg();
    // }

    //TODO: Add this to IrBuilder instead?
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

    //TODO: Add this to IrBuilder instead?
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

// public class Arg
// {
//     public Arg(string name, PyType type)
//     {
//         Name = name;
//         Type = type;
//     }
//
//     public string Name;
//     public PyType Type;
// }