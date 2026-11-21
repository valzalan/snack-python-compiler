using System.Diagnostics;
using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

public class RegisterAllocator
{
    public RegisterAllocator(RegisterClass registerClass)
    {
        _registerClass = registerClass;
        if (registerClass == RegisterClass.Gpr)
        {
            _k = _gprRegisters.Length;
        }
        else if(registerClass == RegisterClass.Xmm)
        {
            _k = _xmmRegisters.Length;
        }
    }

    private int _k;
    private RegisterClass _registerClass;
    private MachineControlFlowGraph _cfg;
    private StackFrame _stackFrame;
    private Stack<SelectItem> _selectStack = new();
    private HashSet<int> _spills = [];
    private Dictionary<int, int> _coloring = new();

    public void Allocate(MachineControlFlowGraph cfg, StackFrame stackFrame)
    {
        _spills.Clear();
        _coloring.Clear();

        _cfg = cfg;
        _stackFrame = stackFrame;

        // Console.WriteLine($"Before allocation ({_registerClass}):");
        // DebugPrintBlocks();
        if (_registerClass == RegisterClass.Gpr)
        {
            Debug.WriteLine("Before allocation:");
            // DebugPrintBlocks();
        }

        while (true)
        {
            // var prevSpills = new HashSet<int>(_spills);
            _spills.Clear();
            _selectStack.Clear();

            ComputeLiveness();
            Debug.WriteLine("Liveness analysis:");
            // DebugPrintBlocks();
            Debug.WriteLine("-------------------");

            var graph = BuildInterferenceGraph();
            // graph.PrintDotGraph();
            Simplify(graph);
            Assign();
            // Console.WriteLine("BEFORE Rewrite:");
            // DebugPrintBlocks();
            // Console.WriteLine("------------------");
            if (_spills.Count > 0)
            {
                RewriteProgram();
                // Console.WriteLine("------------------");
                // Console.WriteLine("AFTER Rewrite:");
                // DebugPrintBlocks();
                // Console.WriteLine("------------------");
            }
            else
            {
                break;
            }
        }

        Replace();

        if (_registerClass == RegisterClass.Gpr)
        {
            // Console.WriteLine($"Before saveVolatileRegs:");
            // DebugPrintBlocks();

            SaveVolatileRegs();

            // Console.WriteLine($"After saveVolatileRegs:");
            // DebugPrintBlocks();
        }
    }

    //TODO: Traverse blocks backwards: more efficient apparently
    private void ComputeLiveness()
    {
        foreach (var block in _cfg.Blocks)
        {
            block.LiveIn.Clear();
            block.LiveOut.Clear();
            block.CalculateDefsAndUses();
        }

        while (true)
        {
            var changed = false;

            foreach (var block in _cfg.Blocks)
            {
                var prevLiveIn = new HashSet<int>(block.LiveIn);
                var prevLiveOut = new HashSet<int>(block.LiveOut);

                foreach (var successor in block.Successors)
                {
                    foreach (var liveIn in successor.LiveIn)
                    {
                        block.LiveOut.Add(liveIn);
                    }
                }

                // in = use U (out - def)
                foreach (var use in block.Uses)
                {
                    block.LiveIn.Add(use);
                }
                foreach (var liveOut in block.LiveOut)
                {
                    if (!block.Defs.Contains(liveOut))
                    {
                        block.LiveIn.Add(liveOut);
                    }
                }

                if (!prevLiveIn.SetEquals(block.LiveIn) || !prevLiveOut.SetEquals(block.LiveOut))
                {
                    changed = true;
                }
            }

            if (!changed) break;
        }
        
        foreach (var block in _cfg.Blocks)
        {
            block.CalculateLiveRanges();
        }

        Diagnostics.DiagnoseDeadDefs(_cfg);
    }

    //TODO: Could build interference at the instruction level for less register pressure,
    // would have to do liveness analysis at the instr. level too.
    //TODO: Only add interference between same register class
    //TODO: Nodes in an interference graph can be real OR virtual registers!!
    private InterferenceGraph BuildInterferenceGraph()
    {
        var graph = new InterferenceGraph();

        foreach (var block in _cfg.Blocks)
        {
            // Values with no interference need to be present as single nodes.
            foreach (var value in block.LiveRanges.Keys)
            {
                graph.AddNode(value);
            }

            foreach (var def in block.Defs)
            {
                foreach (var liveOut in block.LiveOut)
                {
                    graph.AddEdge(def, liveOut);
                }
            }

            for (var i = 0; i < block.Instructions.Count; i++)
            {
                var instr = block.Instructions[i];
                var liveAt = block.GetLiveValuesAt(i);
                foreach (var live in liveAt)
                {
                    foreach (var def in instr.Defs)
                    {
                        graph.AddEdge(live, def);
                    }
                    foreach (var use in instr.Uses)
                    {
                        graph.AddEdge(live, use);
                    }
                }
            }
        }

        return graph;
    }

    // Pushes color or potential spill decisions onto the selectStack
    private void Simplify(InterferenceGraph graph)
    {
        while (!graph.IsEmpty)
        {
            // Console.WriteLine("---------");
            // graph.PrintDotGraph();
            if (graph.TryGetNode(_k - 1, out var node))
            {
                var neighbors = graph.Neighbors(node);
                var item = new SelectItem(node, neighbors, true);
                _selectStack.Push(item);
                graph.RemoveNode(node);
            }
            else
            {
                // Pick the highest degree node for spilling
                var spillNode = graph.MaxDegreeNodes[0];
                var neighbors = graph.Neighbors(spillNode);
                var item = new SelectItem(spillNode, neighbors, false);
                _selectStack.Push(item);
                graph.RemoveNode(spillNode);
            }
            // Console.WriteLine("---------");
        }
    }

    private void Assign()
    {
        while (_selectStack.Count > 0)
        {
            var item = _selectStack.Pop();
            if (item.ShouldColor)
            {
                ColorNode(item);
            }
            else
            {
                // Optimistic coloring:
                var coloredNeighbors = 0;
                foreach (var neighbor in item.Neighbors)
                {
                    if (_coloring.ContainsKey(neighbor)) coloredNeighbors++;
                }
                if (coloredNeighbors < _k)
                {
                    ColorNode(item);
                }
                else
                {
                    _spills.Add(item.Node);
                }
            }
        }
    }

    private void ColorNode(SelectItem item)
    {
        var usedColors = new HashSet<int>();
        foreach (var neighbor in item.Neighbors)
        {
            if (_coloring.TryGetValue(neighbor, out var c))
            {
                usedColors.Add(c);
            }
        }

        // Get first available color
        var color = -1;
        for (var i = 0; i < _k; i++)
        {
            if (!usedColors.Contains(i))
            {
                color = i;
                break;
            }
        }

        _coloring[item.Node] = color;
    }

    private void RewriteProgram()
    {
        foreach (var block in _cfg.Blocks)
        {
            for (var i = 0; i < block.Instructions.Count; i++)
            {
                var instr = block.Instructions[i];
                
                var loads = new List<Instruction>();
                var stores = new List<Instruction>();

                if (instr.Operand1 is VirtualRegister vreg1 && vreg1.RegisterClass == _registerClass
                                                            && _spills.Contains(vreg1.Id))
                {
                    instr.Operand1 = RewriteSpilledOperand(instr, vreg1, loads, stores);
                }

                if (instr.Operand2 is VirtualRegister vreg2 && vreg2.RegisterClass == _registerClass
                                                            && _spills.Contains(vreg2.Id))
                {
                    instr.Operand2 = RewriteSpilledOperand(instr, vreg2, loads, stores);
                }

                for (var j = 0; j < loads.Count; j++)
                {
                    block.Insert(i + j, loads[j]);
                }
                i += loads.Count;

                for (var j = 0; j < stores.Count; j++)
                {
                    block.Insert(i + 1 + j, stores[j]);
                }
                i += stores.Count;
            }
        }
    }
    
    private VirtualRegister RewriteSpilledOperand(
        Instruction instr, VirtualRegister vreg, List<Instruction> loads, List<Instruction> stores)
    {
        var isUse = instr.Uses.Contains(vreg.Id);
        var isDef = instr.Defs.Contains(vreg.Id);
        
        var slot = _stackFrame.GetOrCreateSpillSlot(vreg.Id, vreg.Size);

        var moveOp = Util.GetMoveOp(vreg.Type);
        var temp = new VirtualRegister(vreg.Type);

        if (isUse)
        {
            loads.Add(Util.CreateInstruction(moveOp, temp, slot));
        }
        if (isDef)
        {
            stores.Add(Util.CreateInstruction(moveOp, slot, temp));
        }

        return temp;
    }

    public void Replace()
    {
        foreach (var mbb in _cfg.Blocks)
        {
            for (var i = 0; i < mbb.Instructions.Count; i++)
            {
                var instr = mbb.Instructions[i];

                if ((instr.Operand1?.TryGetVirtualRegister(out var v1) ?? false) && v1.RegisterClass == _registerClass)
                {
                    var realReg = GetRealRegisterFor(v1);

                    if (instr.Operand1 is MemoryAddress mem)
                    {
                        instr.Operand1 = new MemoryAddress(realReg, mem.Size, mem.Offset);
                    }
                    else
                    {
                        instr.Operand1 = realReg;
                    }
                }
                if ((instr.Operand2?.TryGetVirtualRegister(out var v2) ?? false) && v2.RegisterClass == _registerClass)
                {
                    var realReg = GetRealRegisterFor(v2);

                    if (instr.Operand2 is MemoryAddress mem)
                    {
                        instr.Operand2 = new MemoryAddress(realReg, mem.Size, mem.Offset);
                    }
                    else
                    {
                        instr.Operand2 = realReg;
                    }
                }
            }
        }
    }

    private IRegister GetRealRegisterFor(VirtualRegister vreg)
    {
        var color = _coloring[vreg.Id];
        if (_registerClass == RegisterClass.Xmm)
        {
            return Registers.GetXmmRegister(_xmmRegisters[color]);
        }
        else
        {
            var reg = Registers.GetGprRegister(_gprRegisters[color]);
            if (!reg.IsVolatile) _stackFrame.AddUsedCalleeSaveReg(reg);
            // If the instruction itself does not have a constraint, but the vreg was set to an alias.
            reg.SetAlias(vreg.Size);
            return reg;
        }
    }

    private void SaveVolatileRegs()
    {
        foreach (var block in _cfg.Blocks)
        {
            var newInstructions = new List<Instruction>();

            for (var i = 0; i < block.Instructions.Count; i++)
            {
                var liveVolatileRegs = new List<Register>();
                var instr = block.Instructions[i];
                if (instr.Op == AsmOp.Call)
                {
                    // Add live values at the instruction level
                    var liveValues = new HashSet<int>(block.GetLiveValuesAt(i));
                    // Add values that are live throughout the block from a prev block.
                    foreach (var value in block.LiveIn.Intersect(block.LiveOut))
                    {
                        liveValues.Add(value);
                    }

                    foreach (var live in liveValues)
                    {
                        if (_coloring.TryGetValue(live, out var color))
                        {
                            var reg = Registers.GetGprRegister(_gprRegisters[color]);
                            if (reg.IsVolatile) liveVolatileRegs.Add(reg);
                        }
                    }
                    var needsAlignment = liveVolatileRegs.Count % 2 == 1;

                    // TODO: Maybe we should be saving live volatiles into fixed frame slots instead, like this:
                    // mov [rbp - saveSlot], r10
                    // call ...
                    // mov r10, [rbp - saveSlot]
                    
                    foreach (var reg in liveVolatileRegs)
                    {
                        newInstructions.Add(new Push(reg));
                    }

                    if (needsAlignment)
                    {
                        newInstructions.Add(new Assembly.Sub(Registers.RSP, 8));
                    }
                    var shadowSpace = Settings.CallingConvention.ShadowSpace;
                    if (shadowSpace > 0)
                    {
                        newInstructions.Add(new Assembly.Sub(Registers.RSP, shadowSpace));
                    }
                    
                    newInstructions.Add(instr);

                    if (shadowSpace > 0)
                    {
                        newInstructions.Add(new Assembly.Add(Registers.RSP, shadowSpace));
                    }

                    if (needsAlignment)
                    {
                        newInstructions.Add(new Assembly.Add(Registers.RSP, 8));
                    }

                    for (var j = liveVolatileRegs.Count - 1; j >= 0; j--)
                    {
                        var reg = liveVolatileRegs[j];
                        newInstructions.Add(new Pop(reg));
                    }
                }
                else
                {
                    newInstructions.Add(instr);
                }
            }

            block.Instructions.Clear();
            block.Instructions.AddRange(newInstructions);
        }
    }

    private readonly GprRegisters[] _gprRegisters =
    [
        // Volatile, non-arg
        GprRegisters.R11,
        GprRegisters.R10,

        // Volatile, arg
        //TODO: Arg registers need to be interfering at call instructions!
        // GprRegisters.R9,
        // GprRegisters.R8,
        // GprRegisters.Rcx,
        // GprRegisters.Rdx,
        // GprRegisters.Rsi,
        // GprRegisters.Rdi,

        // Non-volatile
        GprRegisters.Rbx,
        GprRegisters.R12,
        GprRegisters.R13,
        GprRegisters.R14,
        GprRegisters.R15,
    ];

    private readonly XmmRegisters[] _xmmRegisters =
    [
        XmmRegisters.Xmm8,
        XmmRegisters.Xmm9,
        XmmRegisters.Xmm10,
        XmmRegisters.Xmm11,
        XmmRegisters.Xmm12,
        XmmRegisters.Xmm13,
        XmmRegisters.Xmm14,
        XmmRegisters.Xmm15
    ];

    private void DebugPrintBlocks()
    {
        foreach (var block in _cfg.Blocks)
        {
            block.PrintDebugHeader();
            block.PrintInstructions();
            // block.PrintLiveRanges();
        }
    }

    private class SelectItem
    {
        public SelectItem(int node, HashSet<int> neighbors, bool shouldColor)
        {
            Node = node;
            Neighbors = neighbors;
            ShouldColor = shouldColor;
        }

        public int Node { get; }
        public HashSet<int> Neighbors { get; }
        public bool ShouldColor { get; }
    }
}