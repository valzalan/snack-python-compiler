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

public class RegisterAllocator2
{
    public RegisterAllocator2(RegisterClass registerClass)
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
    ControlFlowGraph _cfg;

    public List<Instruction> Allocate(IrFunction function)
    {
        _cfg = function.Cfg;
        // while (true)
        // {
                ComputeLiveness();
                var graph = BuildInterferenceGraph();
                Simplify(graph);
                Select(graph);
        //     if (!HasSpills)
        //         return Finalize();
        //
        //     RewriteProgram();
        // }
        return null;
    }

    public List<Instruction> Finalize()
    {
        foreach (var block in _cfg.Blocks)
        {
            foreach (var instr in block.Instructions)
            {
                // foreach (var op in instr.)
                // {
                //
                // }
            }
        }

        return null;
    }

    public void ComputeLiveness()
    {
        bool changed;
        do
        {
            changed = false;
            foreach (var block in _cfg.Blocks)
            {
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

                changed = !newLiveIn.SetEquals(block.LiveIn) || !newLiveOut.SetEquals(block.LiveOut);

                block.LiveIn = newLiveIn;
                block.LiveOut = newLiveOut;
            }
        } while (changed);
    }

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

    // public void Select(InterferenceGraph graph)
    // {
    //     Dictionary<int, int> coloring = new(); // virtual -> physical
    //
    //     while (_selectStack.Count > 0)
    //     {
    //         var r = _selectStack.Pop();
    //
    //         var used = graph.Neighbors(r)
    //             .Where(n => coloring.ContainsKey(n))
    //             .Select(n => coloring[n])
    //             .ToHashSet();
    //
    //         int color = Enumerable.Range(0, _k)
    //             .FirstOrDefault(c => !used.Contains(c));
    //
    //         if (used.Count == _k)
    //             _spillCandidates.Add(r);
    //         else
    //             coloring[r] = color;
    //     }
    // }

    // public void BuildInterferenceGraph()
    // {
    //     foreach (var block in blocks)
    //     {
    //         var live = new HashSet<int>(block.LiveOut);
    //
    //         foreach (var instr in block.Instructions.AsEnumerable().Reverse())
    //         {
    //             foreach (var def in instr.Defs)
    //             {
    //                 foreach (var l in live)
    //                     graph.AddEdge(def, l);
    //             }
    //
    //             foreach (var def in instr.Defs)
    //                 live.Remove(def);
    //
    //             foreach (var use in instr.Uses)
    //                 live.Add(use);
    //         }
    //     }
    // }

    // public void ComputeLiveness()
    // {
    //     bool changed;
    //     do
    //     {
    //         changed = false;
    //         foreach (var block in _cfg.Blocks)
    //         {
    //             var newLiveOut = new HashSet<int>(
    //                 block.Successors.SelectMany(s => s.LiveIn)
    //             );
    //
    //             var newLiveIn = new HashSet<int>(newLiveOut);
    //             foreach (var instr in block.Instructions.AsEnumerable().Reverse())
    //             {
    //                 if(instr.Def != null) newLiveIn.Remove(instr.Def.Value);
    //
    //                 foreach (var use in instr.Uses)
    //                     newLiveIn.Add(use);
    //             }
    //
    //             changed = !newLiveIn.SetEquals(block.LiveIn)
    //                        || !newLiveOut.SetEquals(block.LiveOut);
    //
    //             block.LiveIn = newLiveIn;
    //             block.LiveOut = newLiveOut;
    //         }
    //     } while (changed);
    // }
}