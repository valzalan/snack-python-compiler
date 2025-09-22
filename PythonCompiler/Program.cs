using Python.Runtime;
using PythonCompiler.Assembly;
using PythonCompiler.Ir;
using PythonCompiler.PythonAst;

namespace PythonCompiler;

public static class Program
{
    //TODO: Proper way of getting project dir????
    public static string ProjectDir = "/Users/zalan/Projects/python-compiler/PythonCompiler/";
    
    public static void Main(string[] args)
    {
        var readAstScriptPath = args[0];
        var assemblyFilePath = args[1];
        
        var path = Path.Combine(ProjectDir, readAstScriptPath);
        var content = File.ReadAllText(path);
        var pyAst = GetPythonAst(content);
        
        var irBuilder = new IrBuilder("Main");
        irBuilder.Build(pyAst.Body);
        irBuilder.Print();
        
        var generator = new Generator();
        generator.ProcessIr(irBuilder);
        
        var assemblyStr = generator.GenerateAssemblyFileContent();
        Console.Write(assemblyStr);
        
        var nasmFilePath = Path.Combine(ProjectDir, assemblyFilePath);
        File.WriteAllText(nasmFilePath, assemblyStr);
        
        PythonEngine.Shutdown();
    }
    
    public static Module GetPythonAst(string pyCode)
    {
        PyObject pyObject;
        // NOTE: Default formatter is BinaryFormatter, which is no longer supported on .NET 9
        // https://learn.microsoft.com/en-gb/dotnet/standard/serialization/binaryformatter-security-guide
        // Issue: https://github.com/pythonnet/pythonnet/issues/2469
        Python.Runtime.RuntimeData.FormatterFactory = () => new NoopFormatter();
        PythonEngine.Initialize();
        using (Py.GIL())
        {
            using var scope = Py.CreateScope();
            {
                scope.Exec(pyCode);
                pyObject = scope.Get<PyObject>("astResult");
            }
        }
        return Node.ConvertPyObject(pyObject) as Module;
    }
}