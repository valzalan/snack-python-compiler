using System.Diagnostics;

namespace PythonCompiler.Tests;

public class Test
{
    public static string ProjectDir = "/Users/macintosh/Projects/python-compiler/PythonCompiler/";

    public static void Run()
    {
        Console.WriteLine("Running test");

        Program.Main([Path.Combine(ProjectDir, "Tests/test.py"),
            Path.Combine(ProjectDir, "Build/program.nasm"),
            Path.Combine(ProjectDir, "Include/Bin/Python39")]);
        
        AssembleTest();

        var referenceFilePath = Path.Combine(ProjectDir, "Tests/test_reference_output.txt");
        var referenceFileContent = File.ReadAllText(referenceFilePath);
        var referenceList = referenceFileContent.Split("\n");
        
        var startInfo = new ProcessStartInfo
        {
            FileName = Path.Combine(ProjectDir, "Build/program"),
            WorkingDirectory = ProjectDir,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            CreateNoWindow = true
        };
        var process = new Process
        {
            StartInfo = startInfo,
        };

        Console.WriteLine("Starting test process.");
        process.Start();
        process.WaitForExit();

        var outputLines = new List<string>();

        while (!process.StandardOutput.EndOfStream)
        {
            var line = process.StandardOutput.ReadLine();
            if (line != null) outputLines.Add(line);
        }

        Console.WriteLine("Test process finished.");

        var testCount = referenceList.Length;
        var passed = 0;
        var failed = 0;

        for (var i = 0; i < testCount; i++)
        {
            if (i >= outputLines.Count)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"TEST FAILED: Process terminated early. Expected: '{referenceList[i]}'");
                failed++;
                continue;
            }

            var result = outputLines[i];

            if (result != referenceList[i])
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"TEST FAILED: (Output: {result}, Reference: {referenceList[i]})");
                failed++;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"TEST PASSED: (Output: {result}, Reference: {referenceList[i]})");
                passed++;
            }
        }

        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine("------------------------------");
        Console.WriteLine($"Total number of tests: {testCount}");
        Console.WriteLine($"Passed: {passed}");
        Console.WriteLine($"Failed: {failed}");
        Console.WriteLine("------------------------------");

        if (process.ExitCode != 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;

            Console.WriteLine($"CRASH: Process exited abnormally with Exit Code: {process.ExitCode}");

            if (process.ExitCode == 139)
            {
                Console.WriteLine("139: Segmentation Fault (SIGSEGV)");
            }
            else if (process.ExitCode == 135)
            {
                Console.WriteLine("135: Bus Error (bad memory access) (SIGBUS)");
            }
            else if (process.ExitCode == 134)
            {
                Console.WriteLine("134: Process Aborted (SIGABRT)");
            }
        }
    }

    public static void AssembleTest()
    {
        Console.WriteLine("Start assemble");
        var startInfo = new ProcessStartInfo
        {
            FileName = Path.Combine(ProjectDir, "assemble.sh"),
            WorkingDirectory = ProjectDir
        };
        var proc = new Process
        {
            StartInfo = startInfo
        };
        proc.Start();
        proc.WaitForExit();
        Console.WriteLine("Assemble finished");
    }
}

