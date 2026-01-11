using System.Diagnostics;

namespace PythonCompiler.Tests;

public class Test
{
    public static string ProjectDir = "/Users/macintosh/Projects/python-compiler/PythonCompiler/";

    public static void Run()
    {
        Console.WriteLine("Running test");

        Program.Main([Path.Combine(ProjectDir, "Tests/test.py"),
            Path.Combine(ProjectDir, "Tests/test.nasm"),
            Path.Combine(ProjectDir, "Include/Python39")]);
        
        AssembleTest();

        var referenceFilePath = Path.Combine(ProjectDir, "Tests/test_reference_output.txt");
        var referenceFileContent = File.ReadAllText(referenceFilePath);
        var referenceList = referenceFileContent.Split("\n");
        
        var startInfo = new ProcessStartInfo
        {
            FileName = Path.Combine(ProjectDir, "Tests/test"),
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
        
        var testCount = referenceList.Length;
        var passed = 0;
        var failed = 0;
        
        var i = 0;
        while (!process.StandardOutput.EndOfStream)
        {
            var result = process.StandardOutput.ReadLine();
            if (result != null)
            {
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

                Console.ForegroundColor = ConsoleColor.White;
                i++;
            }
        }
        process.WaitForExit();
        Console.WriteLine("Test process finished.");
        
        failed += testCount - i;
        Console.WriteLine("------------------------------");
        Console.WriteLine($"Total number of tests: {testCount}");
        Console.WriteLine($"Passed: {passed}");
        Console.WriteLine($"Failed: {failed}");
        Console.WriteLine("------------------------------");
    }

    public static void AssembleTest()
    {
        Console.WriteLine("Start assemble");
        var startInfo = new ProcessStartInfo
        {
            FileName = Path.Combine(ProjectDir, "Tests/assemble_test.sh"),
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

