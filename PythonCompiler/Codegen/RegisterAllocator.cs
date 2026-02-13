using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

/*
 * Graph coloring (Chaitin / Briggs)
    - Scope: entire function
    - Unit: virtual register
    - Blocks: used only for analysis
 */

/*
 * The Algorithm (Chaitin’s Algorithm):
        Liveness Analysis: Determine active variables at each program point.
        Build Graph: Create the interference graph.
        Coalescing: Remove redundant move instructions (eg.: a = b) by merging non-interfering nodes.
        Simplify: Remove nodes with degree < K and push onto a stack.
        Spill: If all nodes have degree >= K, pick a node to spill, remove it, and push onto the stack.
        Select: Pop nodes from the stack and assign colors, ensuring no conflicts.
 */

//NOTE: Register allocation happens AFTER instruction selection and lowering to machine instr.

public class RegisterAllocator
{
    //TODO: LiveOut sets are probably not correct, check again later
    public RegisterAllocator(RegisterClass registerClass)
    {
        _registerClass = registerClass;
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

    private int _k;
    private RegisterClass _registerClass;
    private MachineControlFlowGraph _cfg;

    public void Allocate(MachineControlFlowGraph cfg)
    {
        _coloring.Clear();
        _selectStack.Clear();
        _spillCandidates.Clear();

        // _blocks = blocks;
        _cfg = cfg;
        // while (true)
        // {
                ComputeLiveness();
                DebugPrintBlocks();
                var graph = BuildInterferenceGraph2();
                Simplify(graph);
                Select(graph);
        //     if (!HasSpills)
                    Replace();
        //
        //     RewriteProgram();
        // }
    }

    private void DebugPrintBlocks()
    {
        foreach (var block in _cfg.Blocks)
        {
            block.PrintDebugHeader();
            block.PrintInstructions();
        }
    }

    private IRegister GetRealRegisterFor(VirtualRegister vreg)
    {
        var color = _coloring[vreg.Id];
        if (_registerClass == RegisterClass.Xmm)
        {
            return Registers.GetXmmRegister((XmmRegisters) color);
        }
        else
        {
            var reg = Registers.GetRegister((Registers64) color);
            reg.SetAlias(vreg.Size);
            return reg;
        }
    }

    public void Replace()
    {
        foreach (var mbb in _cfg.Blocks)
        {
            foreach (var instr in mbb.Instructions)
            {
                if (instr.Operand1 is VirtualRegister v1 && v1.RegisterClass == _registerClass)
                {
                    instr.Operand1 = GetRealRegisterFor(v1);
                }

                if (instr.Operand2 is VirtualRegister v2 && v2.RegisterClass == _registerClass)
                {
                    instr.Operand2 = GetRealRegisterFor(v2);
                }
            }
        }
    }

    public void ComputeLiveness()
    {
        bool changed;
        do
        {
            changed = false;
            foreach (var block in _cfg.Blocks)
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

    // live = LiveOut(block)
    //
    // walk instructions backward:
    //      for each instruction:
    //          for each def d:
    //              for each l in live:
    //                  add edge(d, l)
    //
    //          live.remove(defs)
    //          live.add(uses)
    public InterferenceGraph BuildInterferenceGraph()
    {
        var graph = new InterferenceGraph();

        foreach (var block in _cfg.Blocks)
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

    public InterferenceGraph BuildInterferenceGraph2()
    {
        var graph = new InterferenceGraph();

        foreach (var block in _cfg.Blocks)
        {
            var live = new HashSet<int>(block.LiveOut);

            for (var i = block.Instructions.Count - 1; i >= 0; i--)
            {
                var inst = block.Instructions[i];

                foreach (var def in inst.Defs)
                {
                    foreach (var l in live)
                    {
                        graph.AddNode(def);
                        graph.AddNode(l);
                        graph.AddEdge(def, l);
                    }
                }

                foreach (var def in inst.Defs)
                {
                    live.Remove(def);
                }

                foreach (var use in inst.Uses)
                {
                    live.Add(use);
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

        //TODO: What is this?
        foreach (var block in _cfg.Blocks)
        {
            foreach (var instr in block.Instructions)
            {
                foreach (var vreg in instr.GetVirtualRegisters())
                {
                    if (!_selectStack.Contains(vreg.Id) && !_spillCandidates.Contains(vreg.Id))
                    {
                        _selectStack.Push(vreg.Id);
                    }
                }
            }
        }
    }

    private Dictionary<int, int> _coloring = new();

    public void Select(InterferenceGraph graph)
    {
        while (_selectStack.Count > 0)
        {
            var node = _selectStack.Pop();

            // Track which colors are blocked
            var used = new bool[_k];

            if (graph.ContainsNode(node))
            {
                foreach (var neighbor in graph.Neighbors(node))
                {
                    if (_coloring.TryGetValue(neighbor, out var color))
                    {
                        used[color] = true;
                    }
                }
            }

            var chosenColor = -1;
            for (var c = 0; c < _k; c++)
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


    //TODO: These might not be needed:
    private Registers64 ReserveNextRegister()
    {
        var regEnum = _registerDict.First(pair => pair.Value).Key;
        _registerDict[regEnum] = false;
        // return Registers.GetRegister(regEnum);
        return regEnum;
    }

    private bool FreeRegisterAvailable()
    {
        return _registerDict.Any(pair => pair.Value);
    }

    private XmmRegisters ReserveNextXmmRegister()
    {
        var regEnum = _xmmRegisterDict.First(pair => pair.Value).Key;
        _xmmRegisterDict[regEnum] = false;
        // return Registers.GetXmmRegister(regEnum);
        return regEnum;
    }

    private bool FreeXmmRegAvailable()
    {
        return _xmmRegisterDict.Any(pair => pair.Value);
    }

    private void FreeAllRegisters()
    {
        foreach (var key in _registerDict.Keys)
        {
            _registerDict[key] = true;
        }

        foreach (var key in _xmmRegisterDict.Keys)
        {
            _xmmRegisterDict[key] = true;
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