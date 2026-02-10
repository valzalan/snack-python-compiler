namespace PythonCompiler.Ir;

public class ControlFlowGraph<T>
{
    public T Entry { get; }

    public readonly HashSet<T> Blocks = [];

    public ControlFlowGraph(T entry)
    {
        Entry = entry;

        AddBlock(entry);
    }

    public void AddBlock(T block)
    {
        Blocks.Add(block);
    }

    //TODO:?
    // public void AddEdge(BasicBlock from, BasicBlock to)
    // {
    //     from.Successors.Add(to);
    //     to.Predecessors.Add(from);
    // }
}