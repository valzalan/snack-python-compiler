using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

public class MachineControlFlowGraph
{
    public MachineBasicBlock Entry { get; }

    public readonly HashSet<MachineBasicBlock> Blocks = [];

    public MachineControlFlowGraph(MachineBasicBlock entry)
    {
        Entry = entry;

        AddBlock(entry);
    }

    public void AddBlock(MachineBasicBlock block)
    {
        Blocks.Add(block);
    }

    //TODO:?
    // public void AddEdge(BasicBlock from, BasicBlock to)
    // {
    //     from.Successors.Add(to);
    //     to.Predecessors.Add(from);
    // }

    public List<Instruction> GetLinearInstructionList()
    {
        var result = new List<Instruction>();
        foreach (var mbb in Blocks)
        {
            if (mbb.Label != null)
            {
                result.Add(new Instruction(AsmOp.Label, mbb.Label));
            }

            foreach (var instr in mbb.Instructions)
            {
                result.Add(instr);
            }
        }
        return result;
    }
}