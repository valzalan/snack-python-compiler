using Python.Runtime;
using PythonCompiler.Assembly;
using PythonCompiler.Codegen;
using PythonCompiler.Ir;
using PythonCompiler.PythonAst;

namespace PythonCompiler;

// AST → IR (front-end)
//      Functions are abstract entities
//      No concrete stack or registers
//      IR-level lowering / legalization
//      Calls, returns, and allocas become explicit
//      Still target-independent (or semi-dependent)
//
// Backend / Code Generation
//     Instruction selection
//     Register allocation
//     Stack frame layout
//
// Prologue/Epilogue Insertion
//     After register allocation
//     After stack frame size is known
//     Often implemented as a dedicated pass


public static class Program
{
    public static void Main(string[] args)
    {
        var scriptPath = args[0];
        var outputNasmFilePath = args[1];
        Runtime.PythonDLL = args[2];

        var readAstPyCode = @$"
import ast

path = ""{scriptPath}""
file = open(path, ""r"")
content = file.read()
astResult = ast.parse(content)";

        var pyAst = GetPythonAst(readAstPyCode);

        //TODO: Should add a pass before IR generation to gather info, such as find function definitions?

        //TODO: Find function defs -> create own function classes -> create IrBuilders for each?

        var functions = new List<IrFunction>();
        foreach (var node in pyAst.Body)
        {
            if (node is FunctionDef funcDef)
            {
                var func = new IrFunction(funcDef);
                func.Build();
                functions.Add(func);
            }
        }

        var mainFunction = new IrFunction("_main", pyAst.Body);
        mainFunction.Build();

        // var irBuilder = new IrBuilder();
        // irBuilder.Build(pyAst.Body);
        // irBuilder.Emit(new Ret());
        // irBuilder.CloseCurrentBlock();
        // irBuilder.PrintBlocks();
        // irBuilder.PrintCfg();


        // irBuilder.PrintIr();

        // var cfgBuilder = new CfgBuilder(irBuilder.IrInstructions);
        // var cfg = cfgBuilder.Build();
        // cfg.Print();


        var codeGen = new CodeGenerator();
        codeGen.Lower(mainFunction.Blocks);
        // codeGen.PrintBlocks();

        var allocatedInstructions = RegisterAllocator.Allocate(codeGen.Context, codeGen.Instructions);
        var mainSubroutine = new Subroutine("_main", allocatedInstructions);

        mainSubroutine.Instructions.Insert(0, new Instruction(AsmOp.Call, AssemblyEmitter.StartRuntimeLabel));
        var index = mainSubroutine.Instructions.Count - 1;
        mainSubroutine.Instructions.Insert(index, new Instruction(AsmOp.Call, AssemblyEmitter.StopRuntimeLabel));
        mainSubroutine.Instructions.Insert(index + 1, new Instruction(AsmOp.Mov, Registers.RAX, 0));
        var stackSize = Math.Abs(codeGen.Context.CurrentOffset);
        mainSubroutine.SetupStackFrame(stackSize);

        var funcSubroutines = new List<Subroutine>();
        foreach (var func in functions)
        {
            var funcCodegen = new CodeGenerator();
            funcCodegen.Lower(func.Blocks);
            var funcAlloc = RegisterAllocator.Allocate(funcCodegen.Context, funcCodegen.Instructions);
            var funcSubroutine = new Subroutine(func.Name, funcAlloc);
            var funcStackSize = Math.Abs(funcCodegen.Context.CurrentOffset);
            funcSubroutine.SetupStackFrame(funcStackSize);
            funcSubroutines.Add(funcSubroutine);
        }

        var assemblyFileContent = AssemblyEmitter.GenerateAssemblyFileContent(mainSubroutine, funcSubroutines);
        Console.Write(assemblyFileContent);
        File.WriteAllText(outputNasmFilePath, assemblyFileContent);
        
        PythonEngine.Shutdown();
    }
    
    public static Module GetPythonAst(string pyCode)
    {
        PyObject pyObject;
        // NOTE: Default formatter is BinaryFormatter, which is no longer supported on .NET 9
        // https://learn.microsoft.com/en-gb/dotnet/standard/serialization/binaryformatter-security-guide
        // Issue: https://github.com/pythonnet/pythonnet/issues/2469
        Python.Runtime.RuntimeData.FormatterFactory = () => new NoopFormatter();
        PythonEngine.Initialize();
        using (Py.GIL())
        {
            using var scope = Py.CreateScope();
            {
                scope.Exec(pyCode);
                pyObject = scope.Get<PyObject>("astResult");
            }
        }
        return Node.ConvertPyObject(pyObject) as Module;
    }
}