using System.Diagnostics;
using System.Runtime.InteropServices;
using PythonCompiler.Codegen;
using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Ir;
using PythonCompiler.Lexing;
using PythonCompiler.Parsing;
using PythonCompiler.Runtime;
using PythonCompiler.SemanticAnalysis;
using PythonCompiler.Transforms;
using OSPlatform = PythonCompiler.Codegen.OSPlatform;
using StackFrame = PythonCompiler.Codegen.StackFrame;

namespace PythonCompiler;

public static class Program
{
    public static int Main(string[] args)
    {
#if DEBUG
        Trace.Listeners.Add(new ConsoleTraceListener());
#endif

        try
        {
            return Run(args);
        }
        catch (CompilerException e) when (!Debugger.IsAttached)
        {
            Console.WriteLine($"error: {e.Message}");
            return 1;
        }
    }
    
    private static int Run(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("usage: PythonCompiler <input-file> [output-name]");
            return 2;
        }
        
        Settings.OS = OSPlatform.DetectHostOS();
        
        // TODO: Toolchain discovery and/or just print error if no gcc or nasm found?
        
        CleanBuildFolder();
        
        Settings.InputPath = Path.GetFullPath(args[0]);
        if (!File.Exists(Settings.InputPath)) throw new CompilerException($"input file not found: '{Settings.InputPath}'");
        Settings.InputFileName = Path.GetFileNameWithoutExtension(Settings.InputPath);
        Settings.InputDirectory = Path.GetDirectoryName(Settings.InputPath);
        Settings.OutputName = args.Length == 1 ? Settings.InputFileName : args[1].Trim();
        //TODO: Allow setting the output path too?
        if (Settings.OutputName.Contains("\\") || Settings.OutputName.Contains("/"))
        {
            Console.WriteLine("output name can not be a path!");
            return 2;
        }

        Assembler.BuildDir = Path.Combine(Settings.InputDirectory, "Build");
        Assembler.NasmBuildDir = Path.Combine(Assembler.BuildDir, "Nasm");
        Assembler.DebugBuildDir = Path.Combine(Assembler.BuildDir, "Debug");
        Settings.OutputPath = Path.Combine(Assembler.BuildDir, Settings.OutputName);
        
        var mainModule = CompileModule(Settings.InputPath);
        
        var instr = new List<Instruction>
        {
            new Codegen.Assembly.Call(RuntimeFunctions.StartRuntime),
            new Codegen.Assembly.Call(mainModule.EntryLabel, true),
            new Mov(Registers.RAX, 0)
        };

        var mainLabel = new Label("main", false, true);
        var mainSubroutine = new Subroutine(mainLabel, instr, new StackFrame(), true);
        mainSubroutine.BuildStackFrame();
        
        var assemblyEmitter = new AssemblyEmitter();
        assemblyEmitter.AddSubroutine(mainSubroutine);
        var assemblyFileContent = assemblyEmitter.GenerateFileContent();
        
        File.WriteAllText(Path.Combine(Assembler.NasmBuildDir, "main.nasm"), assemblyFileContent);
        
        Assembler.Assemble();

        return 0;
    }
    
    private static void CleanBuildFolder()
    {
        if (!Directory.Exists(Assembler.BuildDir)) return;
        
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true,
            AttributesToSkip = 0
        };
        
        foreach (var file in Directory.EnumerateFiles(Assembler.BuildDir, "*", options))
        {
            try
            {
                File.Delete(file);
            }
            catch (Exception e)
            {
                Console.WriteLine("Could not delete file: " + file);
                Console.WriteLine(e.Message);
                if (Path.GetExtension(file) == ".nasm" || Path.GetExtension(file) == ".o")
                {
                    throw new CompilerException($"Could not delete older intermediate build file: '{file}'.");
                }
            }
        }
        
        foreach (var dir in Directory.EnumerateDirectories(Assembler.BuildDir, "*", SearchOption.AllDirectories)
                     .OrderByDescending(d => d.Length))
        {
            try
            {
                Directory.Delete(dir);
            }
            catch (IOException)
            {
                 /* not empty / in use */
            }
        }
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
        var module = new Module(fileName, path, body);
        
        var symbolTableBuilder = new SymbolTableBuilder();
        var symbolTable = symbolTableBuilder.Build(module);
        
        foreach (var name in symbolTable.Imports.Where(name => !SymbolTable.BuiltinModules.ContainsKey(name)))
        {
            var dirPath = Path.GetDirectoryName(path);
            var importPath = Path.Combine(dirPath, name + ".py");
            symbolTable.ImportedModules[name] = CompileModule(importPath);
        }

        var binder = new SymbolBinder();
        binder.Bind(module);
        
        var mainBuilder = new IrBuilder(symbolTable);
        mainBuilder.Build(module);
        mainBuilder.Print();

        var assemblyEmitter = new AssemblyEmitter();
        var stackFrame = BuildStackFrame(module.Scope);
        
        var mcfg = LowerIr(assemblyEmitter, mainBuilder.FinalizeCfg(), stackFrame);
        var moduleLabel = new Label(module.EntryLabel, false, true);
        var mainSubroutine = new Subroutine(moduleLabel, mcfg.GetLinearInstructionList(), stackFrame);
        mainSubroutine.BuildStackFrame();

        var subroutines = GenerateSubroutines(symbolTable.Functions.Values.ToList(), symbolTable, assemblyEmitter);
        
        assemblyEmitter.AddSubroutine(mainSubroutine);
        assemblyEmitter.AddSubroutines(subroutines);
        
        var assemblyFileContent = assemblyEmitter.GenerateFileContent();
        Debug.Write(assemblyFileContent);

        Directory.CreateDirectory(Assembler.NasmBuildDir);
        File.WriteAllText(Path.Combine(Assembler.NasmBuildDir, $"{fileName}.nasm"), assemblyFileContent);

        return module;
    }

    private static Subroutine LowerFunction(Function function, SymbolTable symbolTable, AssemblyEmitter assemblyEmitter)
    {
        var irBuilder = new IrBuilder(symbolTable);
        irBuilder.Build(function);
        irBuilder.Print();
        var cfg = irBuilder.FinalizeCfg();
        
        var stackFrame = BuildStackFrame(function.Scope);
        var mcfg = LowerIr(assemblyEmitter, cfg, stackFrame);
        var subroutine = new Subroutine(function.MangledName, mcfg.GetLinearInstructionList(), stackFrame);
        subroutine.BuildStackFrame();
        
        return subroutine;
    }

    private static List<Subroutine> GenerateSubroutines(List<Function> functions, SymbolTable symbolTable, AssemblyEmitter assemblyEmitter)
    {
        var result = new List<Subroutine>();
        
        // Order by scope depth, so parent stack slots have assigned offsets before lowering
        var ordered = functions.OrderBy(func => func.Scope.Depth).ToList();
        
        foreach (var func in ordered)
        {
            result.Add(LowerFunction(func, symbolTable, assemblyEmitter));
        }

        return result;
    }

    private static MachineControlFlowGraph LowerIr(AssemblyEmitter assemblyEmitter, IrControlFlowGraph irCfg, StackFrame stackFrame)
    {
        var codegen = new CodeGenerator(assemblyEmitter, stackFrame, irCfg);
        codegen.Run();

        var mcfg = codegen.GetMachineCfg();

        var gprRegalloc = new RegisterAllocator(RegisterClass.Gpr);
        var xmmRegalloc = new RegisterAllocator(RegisterClass.Xmm);
        gprRegalloc.Allocate(mcfg, stackFrame);
        xmmRegalloc.Allocate(mcfg, stackFrame);

        return mcfg;
    }

    //TODO: Rename to CreateStackFrame? BuildStackFrame is a method of Subroutine!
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

public class CompilerException : Exception
{
    public CompilerException(string? message) : base(message)
    {
    }
}