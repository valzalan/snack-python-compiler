using Python.Runtime;

namespace PythonCompiler.Ast;

public class FunctionDef : Node
{
    private static int _idCounter;

    public FunctionDef(PyObject pyObject)
    {
        Id = _idCounter++;
        Name = pyObject.GetAttr("name").ToNode().ToString()!;
        Args = pyObject.GetAttr("args").ToNode<Arguments>();
        Body = pyObject.GetAttr("body").ToNodeList();
        DecoratorList = pyObject.GetAttr("decorator_list").ToNodeList();
    }

    public int Id;
    public string Name;
    public Arguments Args;
    public List<Node> Body;
    // decorator_list is the list of decorators to be applied, stored outermost first (i.e. the first in the list will be applied last).
    public List<Node> DecoratorList;
}

// class ast.arguments(posonlyargs, args, vararg, kwonlyargs, kw_defaults, kwarg, defaults)
//     posonlyargs, args and kwonlyargs are lists of arg nodes.
//     vararg and kwarg are single arg nodes, referring to the *args, **kwargs parameters.
//     kw_defaults is a list of default values for keyword-only arguments. If one is None, the corresponding argument is required.
//     defaults is a list of default values for arguments that can be passed positionally. If there are fewer defaults, they correspond to the last n arguments.
    
public class Arguments : Node
{
    public Arguments(PyObject pyObject)
    {
        PosOnlyArgs = pyObject.GetAttr("posonlyargs").ToNodeList<Arg>();
        Args = pyObject.GetAttr("args").ToNodeList<Arg>();
        VarArg = pyObject.GetAttr("vararg").ToNode();
        KwOnlyArgs = pyObject.GetAttr("kwonlyargs").ToNodeList<Arg>();
        KwDefaults = pyObject.GetAttr("kw_defaults").ToNodeList();
        KwArg = pyObject.GetAttr("kwarg").ToNode();
        Defaults = pyObject.GetAttr("defaults").ToNodeList();
    }

    public List<Arg> PosOnlyArgs;
    public List<Arg> Args;
    // *args parameter
    public Node VarArg;
    public List<Arg> KwOnlyArgs;
    public List<Node> KwDefaults;
    // **kwargs parameter
    public Node KwArg;
    public List<Node> Defaults;
}

public class Arg : Node
{
    public Arg(PyObject pyObject)
    {
        Name = pyObject.GetAttr("arg").ToNode().ToString()!;
        Annotation = pyObject.GetAttr("annotation").ToNode();
    }
    
    public string Name;
    public Node Annotation;
}

public class Lambda : Node
{
}

public class ClassDef : Node
{
    private static int _idCounter;

    public ClassDef(PyObject pyObject)
    {
        Id = _idCounter++;
        Name = pyObject.GetAttr("name").ToNode().ToString();
        Bases = pyObject.GetAttr("bases").ToNodeList<Name>();
        Body = pyObject.GetAttr("body").ToNodeList();
    }

    public int Id;
    public string Name;
    public List<Name> Bases;
    public List<Node> Body;
}

public class AsyncFunctionDef : Node
{
}