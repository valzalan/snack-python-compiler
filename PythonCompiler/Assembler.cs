using System.Diagnostics;

namespace PythonCompiler;

public static class Assembler
{
    private static string BaseDir = "/Users/valzalan/Projects/python-compiler/PythonCompiler";
    private static string IncludeDir = Path.Combine(BaseDir, "Include");
    private static string BuildDir = Path.Combine(BaseDir, "Build");
    private static string DebugBuildDir = Path.Combine(BuildDir, "Debug");
    private static string RuntimeDir = Path.Combine(BaseDir, "Runtime");
    
    public static void Assemble()
    {
        Build(isDebug: true);
        Build(isDebug: false);
    }

    private static void Build(bool isDebug)
    {
        var outDir = isDebug ? DebugBuildDir : BuildDir;

        Directory.CreateDirectory(outDir);
        foreach (var file in Directory.GetFiles(outDir, "*.o"))
        {
            File.Delete(file);   
        }
        
        foreach (var file in Directory.GetFiles(IncludeDir, "*.nasm"))
        {
            var fileName = Path.GetFileName(file);
            Nasm(file, Path.Combine(outDir, $"{fileName}.o"));
        }

        foreach (var file in Directory.GetFiles(BuildDir, "*.nasm"))
        {
            var fileName = Path.GetFileName(file);
            Nasm(file, Path.Combine(outDir, $"{fileName}.o"));
        }
        
        var cDebugFlag = isDebug ? "-DDEBUG=true" : "-DDEBUG=false";
        
        foreach (var file in Directory.GetFiles(RuntimeDir, "*.c"))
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