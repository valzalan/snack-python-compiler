using Python.Runtime;
using PythonCompiler.Ast;
using PythonCompiler.Codegen;
using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Ir;
using PythonCompiler.Lexing;
using PythonCompiler.Parsing;
using PythonCompiler.SemanticAnalysis;
using Module = PythonCompiler.SemanticAnalysis.Module;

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

        var code = File.ReadAllText("/Users/valzalan/Projects/python-compiler/PythonCompiler/Input/lexing_test.py");
        var lexer = new Lexer();
        var tokens = lexer.Tokenize(code);
        var parser = new Parser();
        var m = parser.Parse(tokens);
        
        var astModule = GetPythonAst(scriptPath);

        var module = new Module(astModule);

        var binder = new SymbolBinder();
        binder.Bind(module);

        var mainBuilder = new IrBuilder();
        mainBuilder.Emit(new Ir.Call(RuntimeFunctions.StartRuntime));
        mainBuilder.Build(module);
        mainBuilder.Emit(new Ir.Call(RuntimeFunctions.StopRuntime));

        mainBuilder.Print();

        // PrintAndWriteIr(mainFunction);

        var codegen = LowerIr(mainBuilder.FinalizeCfg(), module.Scope);
        var machineCfg = codegen.GetMachineCfg();
        var mainSubroutine = new Subroutine("_main", machineCfg.GetLinearInstructionList(), codegen.StackFrame);

        mainSubroutine.IsMain = true;
        mainSubroutine.BuildStackFrame();

        var subroutines = GenerateSubroutines(module.AllFunctionsAndMethods);

        var assemblyFileContent = AssemblyEmitter.GenerateAssemblyFileContent(mainSubroutine, subroutines);
        Console.Write(assemblyFileContent);
        File.WriteAllText(outputNasmFilePath, assemblyFileContent);
        
        PythonEngine.Shutdown();
    }

    private static List<Subroutine> GenerateSubroutines(List<Function> functions)
    {
        var result = new List<Subroutine>();
        
        // Order by scope depth, so parent stack slots have assigned offsets before lowering
        var ordered = functions.OrderBy(func => func.Scope.Depth).ToList();
        
        foreach (var func in ordered)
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
        }

        return result;
    }

    private static CodeGenerator LowerIr(IrControlFlowGraph irCfg, Scope scope)
    {
        var codegen = new CodeGenerator();
        var stackFrame = new StackFrame();
        
        // NOTE: Symbol ids are global, but it's fine
        var locals = scope.GetLocalSymbols().OrderBy(symbol => symbol.Id).ToList();
        foreach (var local in locals)
        {
            stackFrame.AllocateLocal(local.Name, 8);
        }
        foreach (var free in scope.FreeVars)
        {
            stackFrame.AllocateLocal(free.Name, 8);
        }

        codegen.Lower(irCfg, stackFrame);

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