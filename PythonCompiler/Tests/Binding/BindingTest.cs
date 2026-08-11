using PythonCompiler.Lexing;

namespace PythonCompiler.Tests.Binding;

public class BindingTest
{
    public static string ProjectDir = "/Users/valzalan/Projects/python-compiler/PythonCompiler/";

    public static void Run()
    {
        Console.WriteLine("Running binding error tests:");
        var testFiles = Directory.EnumerateFiles(Path.Combine(ProjectDir, "Tests/Binding/"), "*.py", SearchOption.AllDirectories);
        
        foreach (var path in testFiles)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"Compiling: {path}");
            var outOrig = Console.Out;
            Console.SetOut(TextWriter.Null);
            
            var failed = true;
            try
            {
                Program.Main([path, Path.Combine(ProjectDir, "Build/program.nasm")]);
            }
            catch (SyntaxError e)
            {
                failed = false;
                Console.SetOut(outOrig);
                Console.WriteLine(e.Message);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Test passed.");
            }
            finally
            {
                Console.SetOut(outOrig);
                if (failed)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Test failed.");
                }
            }
        }
    }
}