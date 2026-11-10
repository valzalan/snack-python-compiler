using static PythonCompiler.Codegen.Assembly.Registers;

namespace PythonCompiler.Codegen.Assembly;

// public enum CallingConventionType
// {
//     SysV,
//     Windows
// }

public struct CallingConvention : IEquatable<CallingConvention>
{
    public static CallingConvention SysV { get; } = new("SysV")
    {
        ShortName = "sysv",
        ArgRegisterCount = 6,
        GprArgRegisters = [RDI, RSI, RDX, RCX, R8, R9],
        XmmArgRegisters = [Xmm0, Xmm1, Xmm2, Xmm3, Xmm4, Xmm5, Xmm6, Xmm7],
        VolatileGprRegisters = [RAX, RCX, RDX, RSI, RDI, R8, R9, R10, R11],
        ShadowSpace = 0
    };

    public static CallingConvention Windows { get; } = new("Windows")
    {
        ShortName = "win",
        ArgRegisterCount = 4,
        GprArgRegisters = [RCX, RDX, R8, R9],
        XmmArgRegisters = [Xmm0, Xmm1, Xmm2, Xmm3],
        VolatileGprRegisters = [RAX, RCX, RDX, R8, R9, R10, R11],
        ShadowSpace = 32
    };

    private CallingConvention(string name)
    { 
        Name = name;
    }
    
    public string Name { get; }
    public string ShortName { get; private set; }
    
    public int ArgRegisterCount { get; private set; }
    public List<Register> GprArgRegisters { get; private set; } = [];
    public List<XmmRegister> XmmArgRegisters { get; private set; } = [];
    public HashSet<Register> VolatileGprRegisters { get; private set; } = [];
    public int ShadowSpace { get; private set; }
    
    public bool Equals(CallingConvention other)
    {
        return string.Equals(Name, other.Name, StringComparison.OrdinalIgnoreCase);
    }
    
    public override bool Equals(object? obj)
    {
        return obj is CallingConvention callConv && Equals(callConv);
    }

    public override int GetHashCode()
    {
        return Name == null ? 0 : StringComparer.OrdinalIgnoreCase.GetHashCode(Name);
    }

    public static bool operator ==(CallingConvention left, CallingConvention right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(CallingConvention left, CallingConvention right)
    {
        return !(left == right);
    }
}

