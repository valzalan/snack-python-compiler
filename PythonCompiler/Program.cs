using Python.Runtime;
using PythonCompiler.Assembly;
using PythonCompiler.PythonAst;

namespace PythonCompiler;

class Program
{
    static void Main(string[] args)
    {
        var path = Path.Combine(Environment.CurrentDirectory, "Input/read-ast.py");
        var content = File.ReadAllText(path);
        var pyAst = GetPythonAst(content);
        Console.Write(pyAst);
        
        var assemblyStr = AssemblyInstructions.GenerateAssembly(pyAst);
        Console.Write(assemblyStr);
        var nasmFilePath = Path.Combine(Environment.CurrentDirectory, "Output/hi.nasm");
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