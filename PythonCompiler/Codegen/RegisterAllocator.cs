using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

/*
 * Graph coloring (Chaitin / Briggs)
    - Scope: entire function
    - Unit: virtual register
    - Blocks: used only for analysis
 */

//NOTE: Register allocation happens AFTER instruction selection and lowering to machine instr.

public class RegisterAllocator
{
    //TODO: LiveOut sets are probably not correct, check again later
    public RegisterAllocator(RegisterClass registerClass)
    {
        if (registerClass == RegisterClass.Gpr)
        {
            // rbx r12 r13 r14 r15
            _k = 5;
        }
        else if(registerClass == RegisterClass.Xmm)
        {
            // xmm8 - xmm15
            _k = 8;
        }
    }

    int _k;
    // ControlFlowGraph<MachineBasicBlock> _cfg;
    private List<MachineBasicBlock> _blocks;

    public List<Instruction> Allocate(List<MachineBasicBlock> blocks)
    {
        _blocks = blocks;
        // _cfg = cfg;
        // while (true)
        // {
                ComputeLiveness();
                DebugPrintBlocks();
                var graph = BuildInterferenceGraph();
                Simplify(graph);
                Select(graph);
        //     if (!HasSpills)
                    return Finish();
        //
        //     RewriteProgram();
        // }
        return null;
    }

    private void DebugPrintBlocks()
    {
        foreach (var block in _blocks)
        {
            block.PrintDebugHeader();
            block.PrintInstructions();
        }
    }

    public List<Instruction> Finish()
    {
        var result = new List<Instruction>();
        foreach (var mbb in _blocks)
        {
            if (mbb.Label != null)
            {
                result.Add(new Instruction(AsmOp.Label, mbb.Label));
            }

            foreach (var instr in mbb.Instructions)
            {
                if (instr.Operand1 is VirtualRegister v1)
                {
                    var size = instr.GetOperand1Constraint() ?? Size.Qword;
                    var regEnum = (Registers64)_coloring[v1.Id];
                    var reg = Registers.GetRegister(regEnum);
                    reg.SetAlias(size);
                    instr.Operand1 = reg;
                }

                if (instr.Operand2 is VirtualRegister v2)
                {
                    var size = instr.GetOperand2Constraint() ?? Size.Qword;
                    var regEnum = (Registers64)_coloring[v2.Id];
                    var reg = Registers.GetRegister(regEnum);
                    reg.SetAlias(size);
                    instr.Operand2 = reg;
                }

                result.Add(instr);
            }
        }
        return result;
    }

    public void ComputeLiveness()
    {
        bool changed;
        do
        {
            changed = false;
            foreach (var block in _blocks)
            {
                // liveOut[B] = ⋃ liveIn[S] for all successors S of B
                // liveIn[B]  = uses[B] ∪ (liveOut[B] − defs[B])

                var newLiveOut = new HashSet<int>(block.Successors.SelectMany(s => s.LiveIn));

                var newLiveIn = new HashSet<int>(newLiveOut);
                foreach (var def in block.Defs)
                {
                    newLiveIn.Remove(def);
                }
                foreach (var use in block.Uses)
                {
                    newLiveIn.Add(use);
                }

                if (!newLiveIn.SetEquals(block.LiveIn) || !newLiveOut.SetEquals(block.LiveOut))
                {
                    changed = true;
                }

                block.LiveIn = newLiveIn;
                block.LiveOut = newLiveOut;
            }
        } while (changed);
    }

    public InterferenceGraph BuildInterferenceGraph()
    {
        var graph = new InterferenceGraph();

        foreach (var block in _blocks)
        {
            var live = new HashSet<int>(block.LiveOut);

            foreach (var def in block.Defs)
            {
                foreach (var l in live)
                {
                    graph.AddNode(def);
                    graph.AddNode(l);
                    graph.AddEdge(def, l);
                }
            }
        }

        return graph;
    }

    private Stack<int> _selectStack = new();
    private HashSet<int> _spillCandidates = new();

    /*
     * while graph not empty:
       if exists node n with degree < K:
           push n onto stack
           remove n from graph
       else:
           select spill candidate s
           push s onto stack (marked as spill)
           remove s from graph
     */
    // Marks nodes for coloring and spilling
    //TODO: Rename?
    public void Simplify(InterferenceGraph graph)
    {
        var copy = graph.Copy();

        while (!copy.IsEmpty)
        {
            if (copy.TryGetNode(_k - 1, out var node))
            {
                _selectStack.Push(node);
                copy.RemoveNode(node);
            }
            else
            {
                var spillCandidate = copy.MaxDegreeNodes.ToList()[0];
                _spillCandidates.Add(spillCandidate);
                copy.RemoveNode(spillCandidate);
            }
        }
    }

    private Dictionary<int, int> _coloring = new();
    // private Dictionary<int, int> _coloring = new();

    public void Select(InterferenceGraph graph)
    {
        // var coloring = new Dictionary<int, int>();

        while (_selectStack.Count > 0)
        {
            var node = _selectStack.Pop();

            // Track which colors are blocked
            bool[] used = new bool[_k];

            foreach (int neighbor in graph.Neighbors(node))
            {
                if (_coloring.TryGetValue(neighbor, out int color))
                {
                    used[color] = true;
                }
            }

            int chosenColor = -1;
            for (int c = 0; c < _k; c++)
            {
                if (!used[c])
                {
                    chosenColor = c;
                    break;
                }
            }

            if (chosenColor == -1)
            {
                // No register available
                _spillCandidates.Add(node);
            }
            else
            {
                _coloring[node] = chosenColor;
            }
        }
    }


    // true == free
    private readonly Dictionary<Registers64, bool> _registerDict = new()
    {
        // Volatile registers
        { Registers64.R11, true },
        { Registers64.R10, true },
        //------TODO: These are argument registers as well!
        { Registers64.R9, true },
        { Registers64.R8, true },
        { Registers64.Rcx, true },
        { Registers64.Rdx, true },
        //--------

        // Add register saving mechanism to allocator.
        // Non-volatile registers
        { Registers64.Rbx, true },
        { Registers64.R12, true },
        { Registers64.R13, true },
        { Registers64.R14, true },
        { Registers64.R15, true },

        //TODO: Add even more registers?
    };

    private Dictionary<XmmRegisters, bool> _xmmRegisterDict = new()
    {
        //TODO: Improve reg allocator so these could also be used
        // ------ -Argument registers
        // { Registers.Xmm0, true },
        // { Registers.Xmm1, true },
        // { Registers.Xmm2, true },
        // { Registers.Xmm3, true },
        // { Registers.Xmm4, true },
        // { Registers.Xmm5, true },
        // { Registers.Xmm6, true },
        // { Registers.Xmm7, true },
        // --------------------------
        { XmmRegisters.Xmm8, true },
        { XmmRegisters.Xmm9, true },
        { XmmRegisters.Xmm10, true },
        { XmmRegisters.Xmm11, true },
        { XmmRegisters.Xmm12, true },
        { XmmRegisters.Xmm13, true },
        { XmmRegisters.Xmm14, true },
        { XmmRegisters.Xmm15, true },
    };
}