namespace PythonCompiler.PythonAst;

public class RangeValues
{
    // public RangeValues(Node end)
    // {
    //     End = end;
    //
    //     if (end.TryGetIntValue(out var endVal))
    //     {
    //         if (end < 0)
    //         {
    //             Increment = new Constant(-1);
    //         }
    //         else
    //         {
    //             Increment = new Constant(1);
    //         }
    //     }
    // }
    //
    // public RangeValues(int start, int end)
    // {
    //     Start = new Constant(start);
    //     End = new Constant(end);
    //
    //     if (end < start)
    //     {
    //         Increment = new Constant(-1);
    //     }
    //     else
    //     {
    //         Increment = new Constant(1);
    //     }
    // }
    //
    // public RangeValues(int start, int end, int incr)
    // {
    //     Start = new Constant(start);
    //     End = new Constant(end);
    //     Increment = new Constant(incr);
    // }

    public Node Start = new IntConstant(0);
    public Node End;
    public Node Increment = new IntConstant(1);
}