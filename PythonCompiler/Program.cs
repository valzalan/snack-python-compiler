using PythonCompiler.Codegen;
using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Ir;
using PythonCompiler.Lexing;
using PythonCompiler.Parsing;
using PythonCompiler.Runtime;
using PythonCompiler.SemanticAnalysis;
using PythonCompiler.Transforms;
using Call = PythonCompiler.Ir.Call;

namespace PythonCompiler;

public static class Program
{
    public static void Main(string[] args)
    {
        var scriptPath = args[0];
        // var scriptPath = "/Users/valzalan/Projects/python-compiler/PythonCompiler/Tests/test.py";
        var mainModule = CompileModule(scriptPath);
        
        var instr = new List<Instruction>();
        instr.Add(new Codegen.Assembly.Call(RuntimeFunctions.StartRuntime));
        instr.Add(new Codegen.Assembly.Call(mainModule.EntryLabel, true));
        instr.Add(new Codegen.Assembly.Call(RuntimeFunctions.StopRuntime));
        // exit system call on macos
        instr.Add(new Mov(Registers.RAX, 0x2000001));
        // exit code
        instr.Add(new Mov(Registers.RDI, 0));
        instr.Add(new Syscall());
        
        var mainSubroutine = new Subroutine("_main", instr, new StackFrame(), true);
        var assemblyEmitter = new AssemblyEmitter();
        assemblyEmitter.AddSubroutine(mainSubroutine);
        var assemblyFileContent = assemblyEmitter.GenerateFileContent();
        var baseDir = "/Users/valzalan/Projects/python-compiler/PythonCompiler";
        var outDir = Path.Combine(baseDir, "Build");
        
        File.WriteAllText(Path.Combine(outDir, "main.nasm"), assemblyFileContent);
        
        Assembler.Assemble();
    }

    private static Module CompileModule(string path)
    {
        var code = File.ReadAllText(path);
        
        var lexer = new Lexer();
        var tokens = lexer.Tokenize(code);
        
        var parser = new Parser();
        var body = parser.Parse(tokens);
        
        var desugarer = new Desugarer();
        body = desugarer.RewriteBody(body);
        
        var fileName = Path.GetFileNameWithoutExtension(path);
        var module = new Module(fileName, body);
        
        var symbolTableBuilder = new SymbolTableBuilder();
        var symbolTable = symbolTableBuilder.Build(module);

        var importModules = new List<Module>();
        
        foreach (var name in symbolTable.Imports)
        {
            var dirPath = Path.GetDirectoryName(path);
            var importPath = Path.Combine(dirPath, name + ".py");
            importModules.Add(CompileModule(importPath));
        }

        var binder = new SymbolBinder();
        binder.Bind(module);
        
        var mainBuilder = new IrBuilder(symbolTable);
        foreach (var item in importModules)
        {
            mainBuilder.Emit(new Call(item.EntryLabel, true));
        }
        mainBuilder.Build(module);
        mainBuilder.Print();

        var assemblyEmitter = new AssemblyEmitter();
        
        var codegen = LowerIr(assemblyEmitter, mainBuilder.FinalizeCfg(), module.Scope);
        var machineCfg = codegen.GetMachineCfg();
        var mainSubroutine = new Subroutine(module.EntryLabel, machineCfg.GetLinearInstructionList(), codegen.StackFrame);
        mainSubroutine.BuildStackFrame();

        var subroutines = GenerateSubroutines(symbolTable.Functions.Values.ToList(), symbolTable, assemblyEmitter);
        
        assemblyEmitter.AddSubroutine(mainSubroutine);
        assemblyEmitter.AddSubroutines(subroutines);
        
        var assemblyFileContent = assemblyEmitter.GenerateFileContent();
        Console.Write(assemblyFileContent);

        var baseDir = "/Users/valzalan/Projects/python-compiler/PythonCompiler";
        var outDir = Path.Combine(baseDir, "Build");
        
        File.WriteAllText(Path.Combine(outDir, $"{fileName}.nasm"), assemblyFileContent);

        return module;
    }

    private static List<Subroutine> GenerateSubroutines(List<Function> functions, SymbolTable symbolTable, AssemblyEmitter assemblyEmitter)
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

            var codegen = LowerIr(assemblyEmitter, func.Cfg, func.Scope);
            var mcfg = codegen.GetMachineCfg();
            var subroutine = new Subroutine(func.MangledName, mcfg.GetLinearInstructionList(), codegen.StackFrame);
            subroutine.BuildStackFrame();
            result.Add(subroutine);
        }

        return result;
    }

    private static CodeGenerator LowerIr(AssemblyEmitter assemblyEmitter, IrControlFlowGraph irCfg, Scope scope)
    {
        var stackFrame = BuildStackFrame(scope);
        var codegen = new CodeGenerator(assemblyEmitter, stackFrame, irCfg);
        codegen.Run();

        var mcfg = codegen.GetMachineCfg();

        var gprRegalloc = new RegisterAllocator(RegisterClass.Gpr);
        var xmmRegalloc = new RegisterAllocator(RegisterClass.Xmm);
        gprRegalloc.Allocate(mcfg, codegen.StackFrame);
        xmmRegalloc.Allocate(mcfg, codegen.StackFrame);

        return codegen;
    }

    private static StackFrame BuildStackFrame(Scope scope)
    {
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

        return stackFrame;
    }
}