using Python.Runtime;
using PythonCompiler.Assembly;
using PythonCompiler.PythonAst;

namespace PythonCompiler;

class Program
{
    static void Main(string[] args)
    {
        //TODO: Proper way of getting project dir????
        var projectDir = "/Users/zalan/Projects/python-compiler/PythonCompiler/";
        
        var path = Path.Combine(projectDir, "Input/read-ast.py");
        var content = File.ReadAllText(path);
        var pyAst = GetPythonAst(content);

        var generator = new Generator();
        generator.Prepare();
        generator.ProcessModule(pyAst);
        var assemblyStr = generator.GenerateAssemblyFileContent();
        Console.Write(assemblyStr);
        var nasmFilePath = Path.Combine(projectDir, "Output/program.nasm");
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