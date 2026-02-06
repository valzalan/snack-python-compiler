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
        AstNodes = astNodes;
    }

    public IrFunction(FunctionDef functionDef)
    {
        Name = functionDef.Name;
        AstNodes = functionDef.Body;
        for (var i = 0; i < functionDef.Args.Args.Count; i++)
        {
            var arg = functionDef.Args.Args[i];
            Arguments.Add(new Arg(arg.Name, PyType.Int));
        }
    }

    public void Build()
    {
        var irBuilder = new IrBuilder();

        for(var i = 0; i < Arguments.Count; i++)
        {
            var arg = Arguments[i];
            var variable = irBuilder.Context.AddVariable(arg.Name, arg.Type);
            var argReg = Registers.GetArgRegister(i);
            irBuilder.Emit(new Store(variable, argReg, arg.Type));
        }

        irBuilder.Build(AstNodes);
        if (!irBuilder.IsCurrentBlockClosed())
        {
            irBuilder.Emit(new Ret());
            irBuilder.CloseCurrentBlock();
        }
        Blocks = irBuilder.GetBlocks();
        irBuilder.PrintBlocks();
    }

    public string Name;
    // public PyType ReturnType;
    public List<Arg> Arguments = [];
    public List<BasicBlock> Blocks;
    public List<Node> AstNodes;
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