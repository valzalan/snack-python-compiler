namespace PythonCompiler.PythonAst;

public class FunctionDef : Node
{
// public class Function
// {
//     public Function(string name)
//     {
//         Name = name;
//     }
//     
//     public string Name { get; set; }
//     public List<Variable> Arguments { get; set; } = [];
//     public List<Variable> ScopedVariables { get; set; } = [];
//     public List<Expr> Expressions { get; set; } = [];
// }

// public static Function ConvertPyFunction(PyObject pyObject)
// {
//     var name = pyObject.GetAttr("id");
//     var result = new Function(name.ToString());
//     return result;
// }
}

public class Lambda : Node
{
}

public class ClassDef : Node
{
}

public class AsyncFunctionDef : Node
{
}