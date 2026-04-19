using Python.Runtime;

namespace PythonCompiler.PythonAst;

// https://docs.python.org/3/library/ast.html#ast.Subscript
public class Subscript : Node
{
    public Subscript(PyObject pyObject)
    {
        Value = pyObject.GetAttr("value").ToNode();
        Slice = pyObject.GetAttr("slice").ToNode();
    }

    public Node Value;
    public Node Slice;
}

// value=Name(id='l', ctx=Load()),
// slice=Tuple(
//     elts=[
//         Slice(
//             lower=Constant(value=1),
//             upper=Constant(value=2)),
//         Constant(value=3)],
//     ctx=Load()),
// ctx=Load()))

// https://docs.python.org/3/library/ast.html#ast.Slice
public class Slice : Node
{
    public Slice(PyObject pyObject)
    {
        Lower = pyObject.GetAttr("lower").ToNode();
        Upper = pyObject.GetAttr("upper").ToNode();
    }

    public Node Lower;
    public Node Upper;
}