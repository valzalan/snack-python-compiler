using Python.Runtime;
using PythonCompiler.Assembly;
using PythonCompiler.Ir;
using PythonCompiler.PythonAst;

namespace PythonCompiler;

public static class Program
{
    public static void Main(string[] args)
    {
        var scriptPath = args[0];
        var outputNasmFilePath = args[1];
        Runtime.PythonDLL = args[2];

        var readAstPyCode = @$"
import ast

path = ""{scriptPath}""
file = open(path, ""r"")
content = file.read()
astResult = ast.parse(content)";

        var pyAst = GetPythonAst(readAstPyCode);
        
        var irBuilder = new IrBuilder("Main");
        irBuilder.Build(pyAst.Body);
        irBuilder.Print();
        
        var generator = new Generator();
        generator.ProcessIr(irBuilder);
        
        var assemblyStr = generator.GenerateAssemblyFileContent();
        Console.Write(assemblyStr);

        File.WriteAllText(outputNasmFilePath, assemblyStr);
        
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