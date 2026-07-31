using PythonCompiler.Ir;

namespace PythonCompiler.Codegen.Assembly;

public static class Extensions
{
    public static Register AsAlias(this Register reg, Size size)
    {
        reg.SetAlias((int) size);
        return reg;
    }

    public static bool HasVirtualRegister(this IOperand operand)
    {
        switch (operand)
        {
            case VirtualRegister v:
                return true;
            case MemoryAddress m:
                if (m.BaseRegister is VirtualRegister)
                {
                    return true;
                }
                break;
        }
        return false;
    }

    public static bool TryGetVirtualRegister(this IOperand operand, out VirtualRegister vreg)
    {
        switch (operand)
        {
            case VirtualRegister v:
                vreg = v;
                return true;
            case MemoryAddress m:
                if (m.BaseRegister is VirtualRegister mv)
                {
                    vreg = mv;
                    return true;
                }
                break;
        }

        vreg = null;
        return false;
    }
}