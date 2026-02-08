namespace PythonCompiler.Ir;

public class ControlFlowGraph
{
    public BasicBlock Entry { get; }

    public readonly HashSet<BasicBlock> Blocks = [];

    public ControlFlowGraph(BasicBlock entry)
    {
        Entry = entry;

        AddBlock(entry);
    }

    public void AddBlock(BasicBlock block)
    {
        Blocks.Add(block);
    }

    //TODO:?
    public void AddEdge(BasicBlock from, BasicBlock to)
    {
        from.Successors.Add(to);
        to.Predecessors.Add(from);
    }

    public void Print()
    {
        Console.WriteLine("Entry:");
        Entry.Print();
        Console.WriteLine();
        foreach (var block in Blocks)
        {
            block.Print();
            Console.WriteLine();
        }
    }
}