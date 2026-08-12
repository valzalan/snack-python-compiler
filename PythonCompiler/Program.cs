using PythonCompiler.Codegen;
using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Ir;
using PythonCompiler.Lexing;
using PythonCompiler.Parsing;
using PythonCompiler.Runtime;
using PythonCompiler.SemanticAnalysis;
using PythonCompiler.Transforms;
using Module = PythonCompiler.SemanticAnalysis.Module;

namespace PythonCompiler;

public static class Program
{
    public static void Main(string[] args)
    {
        var scriptPath = args[0];
        // var scriptPath = "/Users/valzalan/Projects/python-compiler/PythonCompiler/Tests/Binding/assigned_before_nonlocal.py";
            
        var outputNasmFilePath = args[1];

        var code = File.ReadAllText(scriptPath);
        
        var lexer = new Lexer();
        var tokens = lexer.Tokenize(code);
        
        var parser = new Parser();
        var astModule = parser.Parse(tokens);
        
        var desugarer = new Desugarer();
        astModule.Body = desugarer.RewriteBody(astModule.Body);
        
        //TODO: This does not make sense.
        // var module = new Module(astModule.Body);

        var symbolTableBuilder = new SymbolTableBuilder();
        var symbolTable = symbolTableBuilder.Build(astModule);
        
        var module = symbolTable.Module;

        var binder = new SymbolBinder();
        binder.Bind(module);
        
        var mainBuilder = new IrBuilder(symbolTable);
        mainBuilder.Emit(new Ir.Call(RuntimeFunctions.StartRuntime));
        mainBuilder.Build(module);
        mainBuilder.Emit(new Ir.Call(RuntimeFunctions.StopRuntime));

        mainBuilder.Print();

        var codegen = LowerIr(mainBuilder.FinalizeCfg(), module.Scope);
        var machineCfg = codegen.GetMachineCfg();
        var mainSubroutine = new Subroutine("_main", machineCfg.GetLinearInstructionList(), codegen.StackFrame);

        mainSubroutine.IsMain = true;
        mainSubroutine.BuildStackFrame();

        var subroutines = GenerateSubroutines(symbolTable.Functions.Values.ToList(), symbolTable);

        var assemblyFileContent = AssemblyEmitter.GenerateAssemblyFileContent(mainSubroutine, subroutines);
        Console.Write(assemblyFileContent);
        File.WriteAllText(outputNasmFilePath, assemblyFileContent);
    }

    private static List<Subroutine> GenerateSubroutines(List<Function> functions, SymbolTable symbolTable)
    {
        var result = new List<Subroutine>();
        
        // Order by scope depth, so parent stack slots have assigned offsets before lowering
        var ordered = functions.OrderBy(func => func.Scope.Depth).ToList();
        
        foreach (var func in ordered)
        {
            var funcBuilder = new IrBuilder(symbolTable);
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
}