namespace PythonCompiler.Ir;

public class IrControlFlowGraph
{
    public BasicBlock Entry { get; }

    public readonly HashSet<BasicBlock> Blocks = [];

    public IrControlFlowGraph(BasicBlock entry)
    {
        Entry = entry;

        AddBlock(entry);
    }

    public void AddBlock(BasicBlock block)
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