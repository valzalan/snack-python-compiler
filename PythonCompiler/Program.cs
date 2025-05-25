using Python.Runtime;
using PythonCompiler.Assembly;
using PythonCompiler.Ir;
using PythonCompiler.PythonAst;

namespace PythonCompiler;

public class Program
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
        
        // IR VERSION
        var irGenerator = new IrBuilder();
        irGenerator.Build(pyAst.Body);
        irGenerator.PrintInstructions();
        
        var generator = new Generator();
        generator.ProcessIR(irGenerator.IrInstructions);
        //
        
        
        // OLD VERSION
        // var generator = new Generator();
        // generator.ProcessModule(pyAst);
        //
        
        var assemblyStr = generator.GenerateAssemblyFileContent();
        Console.Write(assemblyStr);
        
        var nasmFilePath = Path.Combine(ProjectDir, assemblyFilePath);
        File.WriteAllText(nasmFilePath, assemblyStr);
    }
    
    public static Module GetPythonAst(string pyCode)
    {
        PyObject pyObject;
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