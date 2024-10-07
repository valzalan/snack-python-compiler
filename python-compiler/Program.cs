using python_compiler_dotnet.Assembly;
using Python.Runtime;

namespace python_compiler_dotnet;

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
        return PythonAst.ConvertPyObject(pyObject) as Module;
    }
}