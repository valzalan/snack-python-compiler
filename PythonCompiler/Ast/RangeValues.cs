namespace PythonCompiler.PythonAst;

public class RangeValues
{
    public Node Start = new IntConstant(0);
    public Node End;
    public Node Increment = new IntConstant(1);
}