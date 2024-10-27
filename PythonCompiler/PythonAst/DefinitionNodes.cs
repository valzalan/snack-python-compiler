using Python.Runtime;

namespace PythonCompiler.PythonAst;

public class FunctionDef : Node
{
    // https://docs.python.org/3/library/ast.html#ast.FunctionDef
    public FunctionDef(PyObject pyObject)
    {
        Name = ConvertPyObject(pyObject, "name").ToString();
        Args = ConvertPyObject<Arguments>(pyObject, "args");
        Body = ConvertPyObjectList(pyObject, "body");
        DecoratorList = ConvertPyObjectList(pyObject, "decorator_list");
        Returns = ConvertPyObject(pyObject, "returns");
        TypeParams = ConvertPyObjectList(pyObject, "type_params");
    }

    public string Name;
    
    public Arguments Args;
    
    public List<Node> Body;
    
    // decorator_list is the list of decorators to be applied, stored outermost first (i.e. the first in the list will be applied last).
    public List<Node> DecoratorList;
    
    public Node Returns;
    
    //TODO:?
    public List<Node> TypeParams;
}

public class Arguments : Node
{
    public Arguments(PyObject pyObject)
    {
        PosOnlyArgs = ConvertPyObjectList(pyObject, "posonlyargs");
        Args = ConvertPyObjectList(pyObject, "args");
        KwOnlyArgs = ConvertPyObjectList(pyObject, "kwonlyargs");
        
        VarArg = ConvertPyObject(pyObject, "vararg");
        KwArg = ConvertPyObject(pyObject, "kwarg");
    }

    public List<Node> PosOnlyArgs;
    public List<Node> Args;
    public List<Node> KwOnlyArgs;
    
    // refers to the *args parameter
    public Node VarArg;
    // refers to the **kwargs parameter.
    public Node KwArg;
    
    // kw_defaults is a list of default values for keyword-only arguments. If one is None, the corresponding argument is required.
    //
    // defaults is a list of default values for arguments that can be passed positionally. If there are fewer defaults, they correspond to the last n arguments.
}

public class Arg : Node
{
    public Arg(PyObject pyObject)
    {
        Name = ConvertPyObject(pyObject, "arg").ToString();
        Annotation = ConvertPyObject(pyObject, "annotation");
        TypeComment = ConvertPyObject(pyObject, "type_comment").ToString();
    }

    // NOTE: "arg" attribute
    public string Name;
    public Node Annotation;
    public string TypeComment;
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