using Python.Runtime;
using PythonCompiler.Assembly;
using PythonCompiler.Codegen;
using PythonCompiler.Ir;
using PythonCompiler.PythonAst;
using Call = PythonCompiler.Assembly.Call;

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

        var module = GetPythonAst(scriptPath);

        // Does this mean that an IrFunction can contain other IrFunctions? Yes, but those are "nested functions",
        // top level function declarations are NOT nested functions.

        var functions = new List<IrFunction>();
        foreach (var node in module.Body)
        {
            if (node is FunctionDef funcDef)
            {
                var func = new IrFunction(funcDef);
                func.Build();
                functions.Add(func);
            }
        }

        var mainFunction = new IrFunction("_main", module.Body);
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

        var gprRegalloc = new RegisterAllocator(RegisterClass.Gpr);
        var xmmRegalloc = new RegisterAllocator(RegisterClass.Xmm);

        var machineCfg = codeGen.GetMachineCfg();
        gprRegalloc.Allocate(machineCfg, codeGen.StackFrame);
        xmmRegalloc.Allocate(machineCfg, codeGen.StackFrame);

        var instructions = machineCfg.GetLinearInstructionList();
        // instructions.Insert(0, new Call(AssemblyEmitter.StartRuntimeLabel));
        // instructions.Insert(1, new Call(AssemblyEmitter.CppTestLabel));
        // var index = instructions.Count - 1;
        // instructions.Insert(index, new Call(AssemblyEmitter.StopRuntimeLabel));
        // instructions.Insert(instructions.Count - 1, new Mov(Registers.RAX, 0));

        var mainSubroutine = new Subroutine("_main", instructions, codeGen.StackFrame);

        var funcSubroutines = new List<Subroutine>();
        foreach (var func in functions)
        {
            var funcCodegen = new CodeGenerator();
            funcCodegen.Lower(func);
            var funcCfg = funcCodegen.GetMachineCfg();

            gprRegalloc.Allocate(funcCfg, funcCodegen.StackFrame);
            xmmRegalloc.Allocate(funcCfg, funcCodegen.StackFrame);

            var funcSubroutine = new Subroutine(func.Name, funcCfg.GetLinearInstructionList(), funcCodegen.StackFrame);
            funcSubroutines.Add(funcSubroutine);
        }

        var assemblyFileContent = AssemblyEmitter.GenerateAssemblyFileContent(mainSubroutine, funcSubroutines);
        Console.Write(assemblyFileContent);
        File.WriteAllText(outputNasmFilePath, assemblyFileContent);
        
        PythonEngine.Shutdown();
    }
    
    public static Module GetPythonAst(string scriptPath)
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
                var readAstPyCode = @$"
import ast

path = ""{scriptPath}""
file = open(path, ""r"")
content = file.read()
astResult = ast.parse(content)";
                scope.Exec(readAstPyCode);
                pyObject = scope.Get<PyObject>("astResult");
            }
        }
        return Node.ConvertPyObject(pyObject) as Module;
    }
}