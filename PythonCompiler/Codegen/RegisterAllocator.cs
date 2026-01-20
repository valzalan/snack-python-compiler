using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

/// <summary>
/// Register allocator used to assign real registers to virtual registers
/// </summary>

public static class RegisterAllocator
{
    //TODO: SPILL SPILL!
    public static List<IrInstruction> Allocate(Context context, List<IrInstruction> irBlock)
    {
        var result = new List<IrInstruction>();
        var mapping = new Dictionary<string, Register>();
        var currentPairs = new Dictionary<Register, string>();
        var savedPairs = new Dictionary<string, MemoryLocation>();

        for (var i = 0; i < irBlock.Count; i++)
        {
            var instr = irBlock[i];

            //TODO: Save in-use volatile regs
            if (instr.Op == IrOp.Call)
            {
                var regsToSave = currentPairs.Keys.Where(r => r.IsVolatile).ToList();
                for (var j = 0; j < regsToSave.Count; j++)
                {
                    var reg = regsToSave[j];
                    var vregName = currentPairs[reg];
                    if (!savedPairs.ContainsKey(vregName))
                    {
                        var mem = context.AllocateOnStack();
                        mapping.Remove(vregName);
                        savedPairs.Add(vregName, mem);
                        result.Add(new IrInstruction(IrOp.Move, [mem, reg]));
                    }
                }
                //TODO: Spills should happen here?
            }

            // DebugLog(i, result, currentPairs);

            for (var j = 0; j < instr.Operands.Count; j++)
            {
                var operand = instr.Operands[j];
                if (operand is VirtualRegister vreg)
                {
                    if (!mapping.ContainsKey(vreg.Name) && savedPairs.ContainsKey(vreg.Name))
                    {
                        var realReg = context.ReserveNextRegister(vreg.IsFloat);
                        mapping.Add(vreg.Name, realReg);

                        if (!currentPairs.TryAdd(realReg, vreg.Name))
                        {
                            currentPairs[realReg] = vreg.Name;
                        }
                    }

                    // Restore saved register
                    if (savedPairs.ContainsKey(vreg.Name))
                    {
                        var reg = context.ReserveNextRegister(vreg.IsFloat);
                        mapping.Add(vreg.Name, reg);
                        result.Add(new IrInstruction(IrOp.Move, [reg, savedPairs[vreg.Name]]));
                        savedPairs.Remove(vreg.Name);
                    }

                    instr.Operands[j] = mapping[vreg.Name];
                }
            }

            result.Add(instr);

            foreach (var reg in context.GetReservedRegisters())
            {
                var vregName = currentPairs[reg];
                if (!IsLiveAt(vregName, irBlock, i + 1))
                {
                    context.FreeRegister(reg);
                    currentPairs.Remove(reg);
                }
            }
        }
        return result;
    }

    public static bool IsLiveAt(string vregName, /* this should be a BB?? */ List<IrInstruction> irBlock, int atIndex)
    {
        for (var i = atIndex; i < irBlock.Count; i++)
        {
            var vregs = irBlock[i].GetVirtualRegisters();
            for (var j = 0; j < vregs.Count; j++)
            {
                if(vregs[j].Name == vregName) return true;
            }
        }
        return false;
    }

    private static void DebugLog(int i, Dictionary<string, Register> result, Dictionary<Register, string> currentPairs)
    {
        Console.WriteLine($"i: {i}");
        Console.WriteLine("result:");
        foreach (var p in result)
        {
            Console.WriteLine($"[{p.Key}, {p.Value.Name}]");
        }
        Console.WriteLine("--------");
        Console.WriteLine("currentPairs:");
        foreach (var p in currentPairs)
        {
            Console.WriteLine($"[{p.Key.Name}, {p.Value}]");
        }
        Console.WriteLine("-------");
    }
}