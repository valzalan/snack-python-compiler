using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

public static class RegisterAllocator
{
    //TODO: SPILL SPILL!
    
    public static Dictionary<string, Register> Allocate(Context context, List<IrInstruction> ir)
    {
        var result = new Dictionary<string, Register>();
        for (var i = 0; i < ir.Count; i++)
        {
            foreach (var vreg in ir[i].GetRegisterOperands())
            {
                // If not already mapped
                if (!result.ContainsKey(vreg.Name))
                {
                    switch (vreg.Type)
                    {
                        case RegisterType.General:
                            var realReg = context.ReserveNextRegister(vreg.IsFloat);
                            result.Add(vreg.Name, realReg);
                            break;
                        case RegisterType.Argument:
                            var argReg = Registers.GetArgRegister(vreg.Id, vreg.IsFloat);
                            result.Add(vreg.Name, argReg);
                            break;
                        case RegisterType.Return:
                            var retReg = vreg.IsFloat ? Registers.Xmm0 : Registers.RAX;
                            result.Add(vreg.Name, retReg);
                            break;
                        case RegisterType.FramePointer:
                            result.Add(vreg.Name, Registers.FramePointer_RBP);
                            break;
                        case RegisterType.StackPointer:
                            result.Add(vreg.Name, Registers.StackPointer_RSP);
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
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

    public static bool CheckLiveness(string vregName, List<IrInstruction> ir)
    {
        foreach (var instr in ir)
        {
            if (instr.GetRegisterOperands().Any(r => r.Name == vregName)) return true;
        }
        return false;
    }
}