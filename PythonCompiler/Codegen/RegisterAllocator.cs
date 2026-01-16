using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

/// <summary>
/// Register allocator used to assign real registers to virtual registers
/// </summary>

public static class RegisterAllocator
{
    //TODO: SPILL SPILL!
    
    public static Dictionary<string, Register> Allocate(Context context, List<IrInstruction> irBlock)
    {
        var result = new Dictionary<string, Register>();
        var currentPairs = new Dictionary<Register, string>();

        for (var i = 0; i < irBlock.Count; i++)
        {
            // DebugLog(i, result, currentPairs);
            foreach (var vreg in irBlock[i].GetVirtualRegisters())
            {
                // If not already mapped
                if (!result.ContainsKey(vreg.Name))
                {
                    var realReg = MapToRealRegister(context, vreg);

                    result.Add(vreg.Name, realReg);

                    if (!currentPairs.TryAdd(realReg, vreg.Name))
                    {
                        currentPairs[realReg] = vreg.Name;
                    }
                }
            }

            foreach (var reg in context.GetReservedRegisters())
            {
                var vregName = currentPairs[reg];
                if (!IsLiveAt(vregName, irBlock, i + 1))
                {
                    context.FreeRegister(reg);
                }
            }

            /////////
            // var remainingIr = irBlock.GetRange(i + 1, irBlock.Count - i - 1);
            // foreach (var group in result.GroupBy(p => p.Value))
            // {
            //     var isAnyLive = false;
            //     foreach (var pair in group)
            //     {
            //         if (CheckLiveness(pair.Key, remainingIr)) isAnyLive = true;
            //     }
            //     if(!isAnyLive) context.FreeRegister(group.Key);
            // }
            /////////
        }
        return result;
    }

    private static Register MapToRealRegister(Context context, VirtualRegister vreg)
    {
        switch (vreg.Type)
        {
            case RegisterType.General:
                return context.ReserveNextRegister(vreg.IsFloat);
            case RegisterType.Argument:
                return Registers.GetArgRegister(vreg.Id, vreg.IsFloat);
            case RegisterType.Return:
                return vreg.IsFloat ? Registers.Xmm0 : Registers.RAX;
            case RegisterType.FramePointer:
                return Registers.RBP;
            case RegisterType.StackPointer:
                return Registers.RSP;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    // public static bool CheckLiveness(string vregName, List<IrInstruction> ir)
    // {
    //     foreach (var instr in ir)
    //     {
    //         if (instr.GetVirtualRegisters().Any(r => r.Name == vregName)) return true;
    //     }
    //     return false;
    // }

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