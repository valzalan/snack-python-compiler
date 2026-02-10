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


        var irFilePath = "/Users/macintosh/Projects/python-compiler/PythonCompiler/Output/program_ir.txt";
        var irFileContent = mainFunction.GetIrFileContent();
        mainFunction.Print();
        foreach (var fn in functions)
        {
            fn.Print();
            irFileContent += fn.GetIrFileContent();
        }
        File.WriteAllText(irFilePath, irFileContent);


        var codeGen = new CodeGenerator();
        codeGen.Lower(mainFunction);

        var gprRegalloc = new RegisterAllocator2(RegisterClass.Gpr);
        // var xmmRegalloc = new RegisterAllocator2(RegisterClass.Xmm);

        // var allocatedInstructions = RegisterAllocator.Allocate(codeGen.Context, codeGen.GetLinearInstructionList());
        var allocatedInstructions = gprRegalloc.Allocate(codeGen.GetBlocks());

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
            funcCodegen.Lower(func);
            var funcRegalloc = new RegisterAllocator2(RegisterClass.Gpr);
            var funcAlloc = funcRegalloc.Allocate(funcCodegen.GetBlocks());
            // var funcAlloc = RegisterAllocator.Allocate(funcCodegen.Context, funcCodegen.GetLinearInstructionList());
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