using System.Diagnostics;
using PythonCompiler.Codegen;

namespace PythonCompiler;

public static class Assembler
{
    private static string BaseDir = GetBaseDir();
    private static string IncludeDir = Path.Combine(BaseDir, "Include");
    public static string BuildDir = Path.Combine(BaseDir, "Build");
    public static string NasmBuildDir = Path.Combine(BuildDir, "Nasm");
    private static string DebugBuildDir = Path.Combine(BuildDir, "Debug");
    private static string RuntimeDir = Path.Combine(BaseDir, "Runtime");
    private static string _outDir;

    public static void Assemble()
    {
#if DEBUG
        Build(isDebug: true);
#endif
        Build(isDebug: false);
    }

    private static void Build(bool isDebug)
    {
        _outDir = isDebug ? DebugBuildDir : BuildDir;

        Directory.CreateDirectory(_outDir);
        
#if DEBUG
        Nasm(Path.Combine(IncludeDir, $"call_native_{Settings.CallingConvention.ShortName}.nasm"), "call_native");
        Nasm(Path.Combine(IncludeDir, $"panic_{Settings.OS.ShortName}.nasm"), "panic");
        CompileRuntime(isDebug);
#else
        ExtractObjectFile("call_native.o");
        ExtractObjectFile("panic.o");
        ExtractObjectFile("runtime.o");
#endif
        
        foreach (var file in  Directory.GetFiles(NasmBuildDir, "*.nasm"))
        {
            Nasm(file);
        }
        
        Link();
    }

    // NOTE: Only parameterless methods can be added as run configurations
    public static void CompileRuntimeForRelease()
    {
        _outDir = BuildDir;
        Settings.OS = OSPlatform.DetectHostOS();
        Nasm(Path.Combine(IncludeDir, $"call_native_{Settings.CallingConvention.ShortName}.nasm"), "call_native");
        Nasm(Path.Combine(IncludeDir, $"panic_{Settings.OS.ShortName}.nasm"), "panic");
        CompileRuntime(false);
    }

    [Conditional("DEBUG")]
    private static void CompileRuntime(bool isDebug)
    {
        var outDir = isDebug ? DebugBuildDir : BuildDir;
        var debugFlag = isDebug ? "-DDEBUG=true" : "-DDEBUG=false";

        var sources = new List<string>();
        
        foreach (var file in Directory.GetFiles(RuntimeDir, "*.c", SearchOption.AllDirectories))
        {
            if (Path.GetFileName(file) == "main.c" || file.Contains("cmake-build-debug"))
                continue;
            
            sources.Add(file);
        }

        var objName = isDebug ? "debug_runtime.o" : "runtime.o";
        var args = new List<string>{
            "-r",
            "-std=gnu23",
            "-nostdlib",
            $"-iquote{RuntimeDir}",
            $"-iquote{Path.Combine(RuntimeDir, "objects")}",
            $"-iquote{Path.Combine(RuntimeDir, "modules")}",
            debugFlag,
            "-w",
            "-Wno-error=incompatible-pointer-types"
        };
        if (OperatingSystem.IsMacOS())
        {
            //TODO: -arch arg doesn't exist on windows?
            args.AddRange(["-arch", "x86_64"]);
        }
        args.AddRange(sources);
        args.Add("-o");
        args.Add(Path.Combine(outDir, objName));
        Run("gcc", args.ToArray());
    }

    private static void ExtractObjectFile(string resourceName)
    {
        Directory.CreateDirectory(BuildDir);
        using var stream = typeof(Assembler).Assembly.GetManifestResourceStream(resourceName) 
                           ?? throw new InvalidOperationException($"Embedded resource '{resourceName}' not found.");
        using var file = File.Create(Path.Combine(BuildDir, resourceName));
        stream.CopyTo(file);
    }
    
    private static void Link()
    {
        var objectFiles = Directory.GetFiles(_outDir, "*.o");
        var linkArgs = new List<string>
        {
            "-ggdb",
            "-O0",
            "-o",
            Path.Combine(_outDir, "program"),
            "-Wl",
            "-w"
        };
        if (OperatingSystem.IsMacOS())
        {
            //TODO: -arch arg doesn't exist on windows?
            linkArgs.AddRange(["-arch", "x86_64"]);
        }
        linkArgs.AddRange(objectFiles);
        Run("gcc", linkArgs.ToArray());
    }

    private static void Nasm(string path, string? outputName = null)
    {
        var fileName = Path.GetFileNameWithoutExtension(path);
        var args = new List<string>
        {
            "-f",
            Settings.OS.NasmFormat,
            path,
            "-o",
            Path.Combine(_outDir, $"{outputName ?? fileName}.o"),
        };
        Run("nasm", args.ToArray());
    }

    private static void Run(string command, params string[] args)
    {
        var startInfo = new ProcessStartInfo
        {
            FileName = command,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        foreach (var arg in args)
        {
            startInfo.ArgumentList.Add(arg);
        }

        using var process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"Failed to start '{command}'.");
        
        var stdoutTask = process.StandardOutput.ReadToEndAsync();
        var stderrTask = process.StandardError.ReadToEndAsync();

        process.WaitForExit();
        
        var stdout = stdoutTask.GetAwaiter().GetResult();
        var stderr = stderrTask.GetAwaiter().GetResult();

        if (process.ExitCode != 0)
        {
            throw new Exception($"'{command} {string.Join(' ', args)}' failed with exit code {process.ExitCode}.\n{stderr}");
        }

        if (!string.IsNullOrEmpty(stdout)) Debug.Write(stdout);
        if (!string.IsNullOrEmpty(stderr)) Console.Error.Write(stderr);
    }

    private static string GetBaseDir()
    {
#if !DEBUG
        return Directory.GetCurrentDirectory();
#endif
        return FindProjectDir();
    }
    
    //TODO: Meh remove?
    private static string FindProjectDir()
    {
        var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, "PythonCompiler.csproj")))
                return dir.FullName;
            dir = dir.Parent;
        }
        throw new InvalidOperationException(
            $"Could not find PythonCompiler.csproj above {AppContext.BaseDirectory}");
    }
}