using Python.Runtime;
using PythonCompiler.Assembly;
using PythonCompiler.Ast;
using PythonCompiler.Codegen;
using PythonCompiler.Ir;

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

        //TODO: Maybe this should be a module instead. Works currently, and should work like this bc. of nested functions
        // But main is special.
        var mainFunction = new IrFunction("_main", module.Body);
        mainFunction.Emit(new Ir.Call(RuntimeFunctions.StartRuntime));
        mainFunction.Build();
        mainFunction.Emit(new Ir.Call(RuntimeFunctions.StopRuntime));
        mainFunction.FinalizeCfg();

        PrintAndWriteIr(mainFunction);

        // instructions.Insert(0, new Call(AssemblyEmitter.StartRuntimeLabel));
        // instructions.Insert(1, new Call(AssemblyEmitter.CppTestLabel));
        // var index = instructions.Count - 1;
        // instructions.Insert(index, new Call(AssemblyEmitter.StopRuntimeLabel));
        // instructions.Insert(instructions.Count - 1, new Mov(Registers.RAX, 0));

        var mainSubroutine = CreateSubroutine(mainFunction);
        mainSubroutine.IsMain = true;
        mainSubroutine.BuildStackFrame();

        var funcSubroutines = GetAllSubroutines(mainFunction);

        var assemblyFileContent = AssemblyEmitter.GenerateAssemblyFileContent(mainSubroutine, funcSubroutines);
        Console.Write(assemblyFileContent);
        File.WriteAllText(outputNasmFilePath, assemblyFileContent);
        
        PythonEngine.Shutdown();
    }

    private static List<Subroutine> GetAllSubroutines(IrFunction function)
    {
        var result = new List<Subroutine>();
        foreach (var func in function.NestedFunctions)
        {
            var subroutine = CreateSubroutine(func);
            subroutine.BuildStackFrame();
            result.Add(subroutine);
            result.AddRange(GetAllSubroutines(func));
        }

        foreach (var func in function.ClassFunctions)
        {
            var subroutine = CreateSubroutine(func);
            subroutine.BuildStackFrame();
            result.Add(subroutine);
            result.AddRange(GetAllSubroutines(func));
        }

        return result;
    }

    private static Subroutine CreateSubroutine(IrFunction function)
    {
        var codegen = new CodeGenerator();
        codegen.Lower(function);
        var cfg = codegen.GetMachineCfg();

        var gprRegalloc = new RegisterAllocator(RegisterClass.Gpr);
        var xmmRegalloc = new RegisterAllocator(RegisterClass.Xmm);
        gprRegalloc.Allocate(cfg, codegen.StackFrame);
        xmmRegalloc.Allocate(cfg, codegen.StackFrame);

        return new Subroutine(function.Name, cfg.GetLinearInstructionList(), codegen.StackFrame);
    }

    private static void PrintAndWriteIr(IrFunction function)
    {
        var irFilePath = "/Users/macintosh/Projects/python-compiler/PythonCompiler/Build/program_ir.txt";
        var irFileContent = function.GetIrFileContent();

        function.Print();

        foreach (var fn in GetNestedFunctions(function))
        {
            fn.Print();
            irFileContent += fn.GetIrFileContent();
        }

        foreach (var fn in function.ClassFunctions)
        {
            fn.Print();
            irFileContent += fn.GetIrFileContent();
        }

        File.WriteAllText(irFilePath, irFileContent);
    }

    private static List<IrFunction> GetNestedFunctions(IrFunction parent)
    {
        var result = new List<IrFunction>();
        foreach (var func in parent.NestedFunctions)
        {
            result.Add(func);
            result.AddRange(func.NestedFunctions);
        }
        return result;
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
        return pyObject.ToNode<Module>();
    }
}