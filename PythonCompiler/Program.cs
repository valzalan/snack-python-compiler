using Python.Runtime;
using PythonCompiler.Assembly;
using PythonCompiler.Ast;
using PythonCompiler.Codegen;
using PythonCompiler.Ir;
using Module = PythonCompiler.Ir.Module;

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

        var astModule = GetPythonAst(scriptPath);

        var module = new Module(astModule);
        var resolver = new SymbolResolver();
        resolver.ResolveSymbols(module);
        // module.ResolveSymbols();

        var mainBuilder = new IrBuilder();
        mainBuilder.Emit(new Ir.Call(RuntimeFunctions.StartRuntime));
        mainBuilder.Build(module);
        mainBuilder.Emit(new Ir.Call(RuntimeFunctions.StopRuntime));

        mainBuilder.Print();

        // PrintAndWriteIr(mainFunction);

        var codegen = LowerIr(mainBuilder.FinalizeCfg(), mainBuilder.Scope);
        var machineCfg = codegen.GetMachineCfg();
        var mainSubroutine = new Subroutine("_main", machineCfg.GetLinearInstructionList(), codegen.StackFrame);

        mainSubroutine.IsMain = true;
        mainSubroutine.BuildStackFrame();

        var funcSubroutines = GetAllSubroutines(module);

        var assemblyFileContent = AssemblyEmitter.GenerateAssemblyFileContent(mainSubroutine, funcSubroutines);
        Console.Write(assemblyFileContent);
        File.WriteAllText(outputNasmFilePath, assemblyFileContent);
        
        PythonEngine.Shutdown();
    }

    private static List<Subroutine> GetAllSubroutines(Module module)
    {
        var result = new List<Subroutine>();
        foreach (var func in module.Functions)
        {
            var funcBuilder = new IrBuilder();
            funcBuilder.Build(func);
            funcBuilder.Print();
            func.Cfg = funcBuilder.FinalizeCfg();

            var codegen = LowerIr(func.Cfg, func.Scope);
            var mcfg = codegen.GetMachineCfg();
            var subroutine = new Subroutine(func.MangledName, mcfg.GetLinearInstructionList(), codegen.StackFrame);
            subroutine.BuildStackFrame();
            result.Add(subroutine);
            result.AddRange(GetAllSubroutines(func));
        }

        return result;
    }

    private static List<Subroutine> GetAllSubroutines(Function function)
    {
        var result = new List<Subroutine>();
        foreach (var func in function.NestedFunctions)
        {
            var funcBuilder = new IrBuilder();
            funcBuilder.Build(func);
            funcBuilder.Print();
            func.Cfg = funcBuilder.FinalizeCfg();

            var codegen = LowerIr(func.Cfg, func.Scope);
            var mcfg = codegen.GetMachineCfg();
            var subroutine = new Subroutine(func.MangledName, mcfg.GetLinearInstructionList(), codegen.StackFrame);
            subroutine.BuildStackFrame();
            result.Add(subroutine);
            result.AddRange(GetAllSubroutines(func));
        }

        return result;
    }

    private static CodeGenerator LowerIr(IrControlFlowGraph irCfg, Scope scope)
    {
        var codegen = new CodeGenerator();

        // var stackFrame = new StackFrame();
        // foreach (var name in scope.GetLocalNames())
        // {
        //     stackFrame.AllocateLocal(name, 8);
        // }

        codegen.Lower(irCfg, scope, scope.StackFrame);

        var cfg = codegen.GetMachineCfg();

        var gprRegalloc = new RegisterAllocator(RegisterClass.Gpr);
        var xmmRegalloc = new RegisterAllocator(RegisterClass.Xmm);
        gprRegalloc.Allocate(cfg, codegen.StackFrame);
        xmmRegalloc.Allocate(cfg, codegen.StackFrame);

        return codegen;
    }

    // private static void PrintAndWriteIr(IrFunction function)
    // {
    //     var irFilePath = "/Users/macintosh/Projects/python-compiler/PythonCompiler/Build/program_ir.txt";
    //     var irFileContent = function.GetIrFileContent();
    //
    //     function.Print();
    //
    //     foreach (var fn in GetNestedFunctions(function))
    //     {
    //         fn.Print();
    //         irFileContent += fn.GetIrFileContent();
    //     }
    //
    //     foreach (var fn in function.ClassFunctions)
    //     {
    //         fn.Print();
    //         irFileContent += fn.GetIrFileContent();
    //     }
    //
    //     File.WriteAllText(irFilePath, irFileContent);
    // }

    // private static List<IrFunction> GetNestedFunctions(IrFunction parent)
    // {
    //     var result = new List<IrFunction>();
    //     foreach (var func in parent.NestedFunctions)
    //     {
    //         result.Add(func);
    //         result.AddRange(func.NestedFunctions);
    //     }
    //     return result;
    // }
    
    public static Ast.Module GetPythonAst(string scriptPath)
    {
        PyObject result;
        // WORKAROUND: Default formatter is BinaryFormatter, which is no longer supported on .NET 9
        // https://learn.microsoft.com/en-gb/dotnet/standard/serialization/binaryformatter-security-guide
        // TODO: Check if fixed and remove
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
                result = scope.Get<PyObject>("astResult");
            }
        }
        return result.ToNode<Ast.Module>();
    }
}