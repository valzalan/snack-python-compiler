using System.Diagnostics;
using System.Text;

namespace PythonCompiler.Tests;

public class Test
{
    public static string ProjectDir = Assembler.BaseDir;
    public static string TestDir = Path.Combine(ProjectDir, "Tests");
    
    public static string MainTest = Path.Combine(TestDir, "test.py");
    public static string MainTestReference = Path.Combine(TestDir, "test_reference_output.txt");
    
    public static string AssignmentTest = Path.Combine(TestDir, "assignment_tests.py");
    public static string AssignmentTestReference = Path.Combine(TestDir, "assignment_tests_reference.txt");
    
    public static string BinopTest = Path.Combine(TestDir, "binop_tests.py");
    public static string BinopTestReference = Path.Combine(TestDir, "binop_tests_reference.txt");

    public static string ClassTest = Path.Combine(TestDir, "class_tests.py");
    public static string ClassTestReference = Path.Combine(TestDir, "class_tests_reference.txt");
    
    public static string NumberLiteralTest = Path.Combine(TestDir, "Lexing/number_test.py");
    public static string NumberLiteralTestReference = Path.Combine(TestDir, "Lexing/number_test_reference.txt");
    
    public static string BuiltinsTest = Path.Combine(TestDir, "Modules/builtins_tests.py");
    public static string BuiltinsTestReference = Path.Combine(TestDir, "Modules/builtins_tests_reference.txt");

    public static Dictionary<string, string> TypeTests = new()
    {
        // {Path.Combine(TestDir, "Types/int_tests.py"), Path.Combine(TestDir, "Types/int_tests_reference.txt")},
        // {Path.Combine(TestDir, "Types/float_tests.py"), Path.Combine(TestDir, "Types/float_tests_reference.txt")},
        // {Path.Combine(TestDir, "Types/bool_tests.py"), Path.Combine(TestDir, "Types/bool_tests_reference.txt")},
        // {Path.Combine(TestDir, "Types/list_tests.py"), Path.Combine(TestDir, "Types/list_tests_reference.txt")},
        // {Path.Combine(TestDir, "Types/dict_tests.py"), Path.Combine(TestDir, "Types/dict_tests_reference.txt")},
        // {Path.Combine(TestDir, "Types/set_tests.py"), Path.Combine(TestDir, "Types/set_tests_reference.txt")},
        // {Path.Combine(TestDir, "Types/str_tests.py"), Path.Combine(TestDir, "Types/str_tests_reference.txt")},
        // {Path.Combine(TestDir, "Types/tuple_tests.py"), Path.Combine(TestDir, "Types/tuple_tests_reference.txt")},
        {Path.Combine(TestDir, "Types/slice_tests.py"), Path.Combine(TestDir, "Types/slice_tests_reference.txt")},
        // {Path.Combine(TestDir, "Types/range_tests.py"), Path.Combine(TestDir, "Types/range_tests_reference.txt")}
    };
    
    public static void Run()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Running tests");
        // RunTest(MainTest, MainTestReference);
        // RunTest(AssignmentTest, AssignmentTestReference);
        // RunTest(BinopTest, BinopTestReference);
        // RunTest(ClassTest, ClassTestReference);
        // RunTest(NumberLiteralTest, NumberLiteralTestReference);
        // RunTest(BuiltinsTest, BuiltinsTestReference);

        foreach (var pair in TypeTests)
        {
            RunTest(pair.Key, pair.Value);
        }
    }

    private static void RunTest(string filePath, string referencePath)
    {
        Program.Main([filePath]);
        
        var referenceList = File.ReadAllLines(referencePath);
        
        var startInfo = new ProcessStartInfo
        {
            FileName = Settings.OutputPath,
            WorkingDirectory = ProjectDir,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8
        };
      
        Console.WriteLine("Starting test process.");
        
        using var process = Process.Start(startInfo)
                            ?? throw new InvalidOperationException("Failed to start test process.");

        var outputTask = process.StandardOutput.ReadToEndAsync();
        
        if (!process.WaitForExit(60000))
        {
            try
            {
                process.Kill();
            }
            catch (InvalidOperationException) {}
            process.WaitForExit();
            try
            {
                var partial = outputTask.GetAwaiter().GetResult();
                if (!string.IsNullOrEmpty(partial))
                {
                    Console.WriteLine(partial);
                }
            }
            catch (IOException) { }
            Console.WriteLine("Test process timed out and was killed.");
            return;
        }

        var output = outputTask.GetAwaiter().GetResult();
        using var reader = new StringReader(output);

        var outputLines = new List<string>();
        while (reader.ReadLine() is { } line)
        {
            outputLines.Add(line);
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
}

