namespace PythonCompiler.Ir;

public class IrControlFlowGraph
{
    public IrControlFlowGraph(BasicBlock entry, BasicBlock exit)
    {
        Entry = entry;
        TryAddBlock(entry);
        Exit = exit;
        TryAddBlock(exit);
    }

    public IrControlFlowGraph(BasicBlock entry)
    {
        Entry = entry;
        Exit = entry;
        TryAddBlock(entry);
    }

    public BasicBlock Entry { get; }

    //NOTE: A basic block is an "exit" block if it does not have any successors (eg.: control leaves the function)
    //Compilers usually modify CFG-s so that it only has ONE exit block.
    public BasicBlock Exit { get; }

    private HashSet<int> _blockIds = [];
    private readonly List<BasicBlock> _blocks = [];

    // public void AddBlock(BasicBlock block)
    // {
    //     _blockIds.Add(block.Id);
    //     _blocks.Add(block);
    // }

    public bool TryAddBlock(BasicBlock block)
    {
        if (_blockIds.Add(block.Id))
        {
            _blocks.Add(block);
            return true;
        }
        return false;
    }

    public List<BasicBlock> LayoutBlocks()
    {
        var result = new List<BasicBlock>();
        result.Add(Entry);
        foreach (var block in _blocks)
        {
            if (block.Id != Entry.Id && block.Id != Exit.Id)
            {
                result.Add(block);
            }
        }
        if (Entry.Id != Exit.Id) result.Add(Exit);
        return result;
    }

    public void Cleanup()
    {
        var result = new List<BasicBlock>();
        var blocks = LayoutBlocks();
        var swaps = new Dictionary<BasicBlock, BasicBlock>();

        for (var i = 0; i < blocks.Count; i++)
        {
            var block = blocks[i];
            if (block.IsEmpty)
            {
                if (i < blocks.Count - 1)
                {
                    var nextBlock = blocks[i + 1];
                    swaps.Add(block, nextBlock);
                    foreach (var pred in block.Predecessors)
                    {
                        pred.Successors.Remove(block);
                        pred.Successors.Add(nextBlock);
                        nextBlock.Predecessors.Add(pred);
                    }

                    if (block.Successors.Count > 0)
                    {
                        //TODO: We might have to update the block's successors as well, not sure yet.
                        throw new Exception();
                    }
                }
                else
                {
                    // Last block can not be empty because it must be the dedicated exit block?
                    // Maybe this whole index check is not even needed then, but keep for now
                    throw new Exception();
                }
            }
            else
            {
                result.Add(block);
            }
        }

        foreach (var block in result)
        {
            var instr = block.GetTerminator();
            if (instr is Br br)
            {
                if (swaps.ContainsKey(br.Target.BasicBlock))
                {
                    br.Target = new BasicBlockOperand(swaps[br.Target.BasicBlock]);
                }
            }
            if (instr is Brif brif)
            {
                if (swaps.ContainsKey(brif.TrueTarget.BasicBlock))
                {
                    brif.TrueTarget = new BasicBlockOperand(swaps[brif.TrueTarget.BasicBlock]);
                }

                if (swaps.ContainsKey(brif.FalseTarget.BasicBlock))
                {
                    brif.FalseTarget = new BasicBlockOperand(swaps[brif.FalseTarget.BasicBlock]);
                }
            }
        }

        _blocks.Clear();
        _blocks.AddRange(result);
    }

    public void Verify()
    {
        if (Exit.Id == Entry.Id && _blocks.Count > 1)
        {
            throw new Exception();
        }

        foreach (var block in _blocks)
        {
            if (!block.IsWellFormed)
            {
                throw new Exception();
            }
        }
    }
}