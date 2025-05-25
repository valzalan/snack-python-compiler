using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

public static class RegisterAllocator
{
    //TODO: SPILL SPILL!
    
    //TODO: Check, something might not be right here
    public static Dictionary<VirtualRegister, Register> Allocate(Context context, List<IrInstruction> ir)
    {
        var result = new Dictionary<VirtualRegister, Register>();
        for (var i = 0; i < ir.Count; i++)
        {
            var vregs = ir[i].GetVirtualRegisters();
            foreach (var vreg in vregs)
            {
                // If not already mapped
                if (!result.ContainsKey(vreg))
                {
                    var realReg = context.ReserveNextRegister(vreg.IsFloat);
                    result.Add(vreg, realReg);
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

    public static bool CheckLiveness(VirtualRegister vreg, List<IrInstruction> ir)
    {
        foreach (var instr in ir)
        {
            if (instr.GetVirtualRegisters().Any(r => r.Id == vreg.Id)) return true;
        }
        return false;
    }
}