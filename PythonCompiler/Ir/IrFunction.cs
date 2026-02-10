using PythonCompiler.Assembly;
using PythonCompiler.Codegen;
using PythonCompiler.PythonAst;

namespace PythonCompiler.Ir;

//TODO: From cranelift: When entering a function, the incoming function parameters are passed as arguments to the entry BB's parameters.
public class IrFunction
{
    public IrFunction(string name, List<Node> astNodes)
    {
        Name = name;
        _astNodes = astNodes;
    }

    public IrFunction(FunctionDef functionDef)
    {
        Name = functionDef.Name;
        _astNodes = functionDef.Body;
        for (var i = 0; i < functionDef.Args.Args.Count; i++)
        {
            var arg = functionDef.Args.Args[i];
            Arguments.Add(new Arg(arg.Name, PyType.Int));
        }

        // foreach (var node in functionDef.Body)
        // {
        //     if (node is Return retNode)
        //     {
        //         _returnNodes.Add(retNode);
        //     }
        // }
    }

    public string Name;
    // public PyType ReturnType;
    public List<Arg> Arguments = [];

    public ControlFlowGraph<BasicBlock> Cfg;
    // public List<BasicBlock> Blocks;
    // public BasicBlock EntryBlock;

    private List<Node> _astNodes;
    // private List<Return> _returnNodes = [];
    // private List<PyType> _returnTypes = [];

    public void Build()
    {
        var entryBlock = new BasicBlock();
        var irBuilder = new IrBuilder(entryBlock);

        for(var i = 0; i < Arguments.Count; i++)
        {
            var arg = Arguments[i];
            var variable = irBuilder.Context.AddVariable(arg.Name, arg.Type);
            var argReg = Registers.GetArgRegister(i);
            irBuilder.Emit(new Store(variable, argReg, arg.Type));
        }

        irBuilder.Build(_astNodes);
        if (!irBuilder.IsCurrentBlockClosed())
        {
            irBuilder.Emit(new Ret());
            irBuilder.CloseCurrentBlock();
        }

        Cfg = new ControlFlowGraph<BasicBlock>(entryBlock);
        foreach (var block in irBuilder.GetBlocks())
        {
            Cfg.AddBlock(block);
        }

        // irBuilder.PrintBlocks();
    }

    public void Print()
    {
        Console.WriteLine($"define {Name}({GetArgString()}) {{");
        // Cfg.Entry.PrintInstructions();
        foreach (var block in Cfg.Blocks)
        {
            // if (block.Id == Cfg.Entry.Id) continue;
            // Console.WriteLine();
            // Console.WriteLine($"{block.Id}:");
            // block.PrintShortInfo();
            block.PrintDebugHeader();
            block.PrintInstructions();
        }
        Console.WriteLine("}");
        Console.WriteLine();
    }

    public string GetIrFileContent()
    {
        var result = $"define {Name}({GetArgString()}) {{\n";
        result += Cfg.Entry.GetIrString();
        foreach (var block in Cfg.Blocks)
        {
            if (block.Id == Cfg.Entry.Id) continue;
            result += "\n";
            result += $"{block.Id}:\n";
            result += block.GetIrString();
        }
        result += "}\n\n";
        return result;
    }

    private string GetArgString()
    {
        var count = Arguments.Count;
        var result = "";
        for (var i = 0; i < count; i++)
        {
            var arg = Arguments[i];
            var type = arg.Type.ToString().ToLower();
            result += $"{type} {arg.Name}";
            if (count > 1 && i != count - 1)
            {
                result += ", ";
            }
        }
        return result;
    }
}

public class Arg
{
    public Arg(string name, PyType type)
    {
        Name = name;
        Type = type;
    }

    public string Name;
    public PyType Type;
}