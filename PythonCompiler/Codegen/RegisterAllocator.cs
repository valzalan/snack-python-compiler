using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

/// <summary>
/// Register allocator used to assign real registers to virtual registers
/// </summary>

//TODO: Add spilling
// Should be regular class maybe?
public static class RegisterAllocator
{
    private static Dictionary<string, IRegister> _mapping = [];
    //TODO: Will be removed later
    private static Dictionary<Registers64, string> _currentPairs = [];
    private static Dictionary<XmmRegisters, string> _currentXmmPairs = [];

    public static List<Instruction> Allocate(Context context, List<Instruction> instructions)
    {
        _mapping.Clear();
        _currentPairs.Clear();

        var result = new List<Instruction>();
        // var mapping = new Dictionary<string, Register>();
        // var currentPairs = new Dictionary<Register, string>();

        for (var i = 0; i < instructions.Count; i++)
        {
            var instr = instructions[i];
            if (instr.Operand1 is VirtualRegister v1)
            {
                var constraint = instr.GetOperand1Constraint();
                instr.Operand1 = MapToRealRegister(context, v1, constraint ?? Size.Qword);
            }
            if (instr.Operand2 is VirtualRegister v2)
            {
                var constraint = instr.GetOperand2Constraint();
                instr.Operand2 = MapToRealRegister(context, v2, constraint ?? Size.Qword);
            }

            result.Add(instr);

            // TODO: Temporary
            foreach (var reg in context.GetReservedRegisters())
            {
                var vregName = _currentPairs[reg];
                if (!IsLiveAt(vregName, instructions, i + 1))
                {
                    context.FreeRegister(reg);
                    _currentPairs.Remove(reg);
                }
            }

            // TODO: Temporary
            foreach (var reg in context.GetReservedXmmRegisters())
            {
                var vregName = _currentXmmPairs[reg];
                if (!IsLiveAt(vregName, instructions, i + 1))
                {
                    context.FreeRegister(reg);
                    _currentXmmPairs.Remove(reg);
                }
            }
        }
        return result;
    }

    private static IRegister MapToRealRegister(Context context, VirtualRegister vreg, Size size)
    {
        if (!_mapping.ContainsKey(vreg.Name))
        {
            if (vreg.IsFloat)
            {
                var xmmReg = new XmmRegister(context.ReserveNextXmmRegister());
                _mapping.Add(vreg.Name, xmmReg);
                if (!_currentXmmPairs.TryAdd(xmmReg.Enum, vreg.Name))
                {
                    _currentXmmPairs[xmmReg.Enum] = vreg.Name;
                }
            }
            else
            {
                var reg = context.ReserveNextRegister();
                reg.SetAlias(size);
                _mapping.Add(vreg.Name, reg);

                if (!_currentPairs.TryAdd(reg.BaseReg, vreg.Name))
                {
                    _currentPairs[reg.BaseReg] = vreg.Name;
                }
            }
        }

        return _mapping[vreg.Name];
    }

    public static bool IsLiveAt(string vregName, /* this should be a BB?? */ List<Instruction> instructions, int atIndex)
    {
        for (var i = atIndex; i < instructions.Count; i++)
        {
            var vregs = instructions[i].GetVirtualRegisters();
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