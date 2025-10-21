using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

/// <summary>
/// Register allocator used to assign real registers to virtual registers
/// </summary>

public static class RegisterAllocator
{
    //TODO: SPILL SPILL!
    
    public static Dictionary<string, Register> Allocate(Context context, List<IrInstruction> ir)
    {
        var result = new Dictionary<string, Register>();
        for (var i = 0; i < ir.Count; i++)
        {
            foreach (var vreg in ir[i].GetVirtualRegisters())
            {
                // If not already mapped
                if (!result.ContainsKey(vreg.Name))
                {
                    Register realReg;
                    switch (vreg.Type)
                    {
                        case RegisterType.General:
                            realReg = context.ReserveNextRegister(vreg.IsFloat);
                            break;
                        case RegisterType.Argument:
                            realReg = Registers.GetArgRegister(vreg.Id, vreg.IsFloat);
                            break;
                        case RegisterType.Return:
                            realReg = vreg.IsFloat ? Registers.Xmm0 : Registers.RAX;
                            break;
                        case RegisterType.FramePointer:
                            realReg = Registers.FramePointer_RBP;
                            break;
                        case RegisterType.StackPointer:
                            realReg = Registers.StackPointer_RSP;
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                    result.Add(vreg.Name, realReg);
                }
            }
            
            /////////
            var remainingIr = ir.GetRange(i + 1, ir.Count - i - 1);
            foreach (var group in result.GroupBy(p => p.Value))
            {
                var isAnyLive = false;
                foreach (var pair in group)
                {
                    if (CheckLiveness(pair.Key, remainingIr)) isAnyLive = true;
                }
                if(!isAnyLive) context.FreeRegister(group.Key);
            }
            /////////
        }
        return result;
    }

    //TODO: Optimize
    public static bool CheckLiveness(string vregName, List<IrInstruction> ir)
    {
        foreach (var instr in ir)
        {
            if (instr.GetVirtualRegisters().Any(r => r.Name == vregName)) return true;
        }
        return false;
    }
}