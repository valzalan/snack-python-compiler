using Python.Runtime;

namespace PythonCompiler.PythonAst;

// https://docs.python.org/3/library/ast.html#ast.Subscript
public class Subscript : Node
{
    public Subscript(PyObject pyObject)
    {
        Value = ConvertPyObject(pyObject, "value");
        Slice = ConvertPyObject(pyObject, "slice");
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
        Lower = ConvertPyObject(pyObject, "lower");
        Upper = ConvertPyObject(pyObject, "upper");
    }

    public Node Lower;
    public Node Upper;
}