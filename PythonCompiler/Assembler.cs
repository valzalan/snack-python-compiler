using System.Diagnostics;

namespace PythonCompiler;

public static class Assembler
{
    public static void Assemble(string baseDir)
    {
        Build(baseDir, isDebug: true);
        Build(baseDir, isDebug: false);
    }

    private static void Build(string baseDir, bool isDebug)
    {
        var outDir = isDebug
            ? Path.Combine(baseDir, "Build", "debug")
            : Path.Combine(baseDir, "Build");
        var cDebugFlag = isDebug ? "-DDEBUG=true" : "-DDEBUG=false";

        Directory.CreateDirectory(outDir);
        foreach (var file in Directory.GetFiles(outDir, "*.o"))
        {
            File.Delete(file);   
        }

        var includeDir = Path.Combine(baseDir, "Include");
        var buildDir = Path.Combine(baseDir, "Build");

        // Assemble the .nasm sources
        // Nasm(Path.Combine(includeDir, "print.nasm"), Path.Combine(outDir, "print.o"));
        Nasm(Path.Combine(includeDir, "panic.nasm"), Path.Combine(outDir, "panic.o"));
        Nasm(Path.Combine(includeDir, "call_native.nasm"), Path.Combine(outDir, "call_native.o"));
        Nasm(Path.Combine(buildDir, "program.nasm"), Path.Combine(outDir, "program.o"));
        
        var runtimeDir = Path.Combine(baseDir, "Runtime");
        foreach (var file in Directory.GetFiles(runtimeDir, "*.c"))
        {
            if (Path.GetFileName(file) == "main.c")
                continue;

            var objName = Path.GetFileNameWithoutExtension(file) + ".o";
            Run("gcc", "-arch", "x86_64", cDebugFlag, "-c", file, "-o", Path.Combine(outDir, objName));
        }
        
        var objectFiles = Directory.GetFiles(outDir, "*.o");
        var linkArgs = new List<string> { "-ggdb", "-O0", "-arch", "x86_64", "-o", Path.Combine(outDir, "program") };
        linkArgs.AddRange(objectFiles);
        Run("gcc", linkArgs.ToArray());
    }

    private static void Nasm(string source, string output) => Run("nasm", "-f", "macho64", source, "-o", output);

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

        var stdout = process.StandardOutput.ReadToEnd();
        var stderr = process.StandardError.ReadToEnd();
        process.WaitForExit();

        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(
                $"'{command} {string.Join(' ', args)}' failed with exit code {process.ExitCode}.\n{stderr}");
        }

        if (!string.IsNullOrEmpty(stdout)) Console.Write(stdout);
        if (!string.IsNullOrEmpty(stderr)) Console.Error.Write(stderr);
    }
}