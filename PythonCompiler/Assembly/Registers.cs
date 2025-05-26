namespace PythonCompiler.Assembly;

public class Register
{
    public Register(string name, bool isXmmRegister = false)
    {
        Name = name;
        IsXmmRegister = isXmmRegister;
    }
    
    public Register(string name, Instructions.Size size, bool isXmmRegister = false)
    {
        Name = name;
        Size = size;
        IsXmmRegister = isXmmRegister;
    }

    public string Name { get; }
    public Instructions.Size Size { get; } = Instructions.Sizes.QWord;

    public override string ToString() => Name;
    
    public bool IsXmmRegister { get; }

    public override bool Equals(object? obj)
    {
        return obj is Register otherReg && otherReg.Name == Name;
    }
}

public abstract class ConstData<T>
{
    public ConstData(string name, T value)
    {
        Name = name;
        Value = value;
        Address = new MemoryLocation(name);
    }

    public string Name;
    public T Value;
    //TODO: Remove?
    public MemoryLocation Address;

    public abstract string GetDeclaringString();

    //TODO: Might be confusing, dont override?
    public override string ToString()
    {
        return $"[{Name}]";
    }
}

public class StringData : ConstData<string>
{
    public StringData(string name, string value) : base(name, value)
    {
    }

    public override string GetDeclaringString()
    {
        // NOTE: '0': closing zero
        return $"    {Name}: db \"{Value}\", 0\n";
    }
}

public class FloatData : ConstData<float>
{
    public FloatData(string name, float value) : base(name, value)
    {
    }

    public override string GetDeclaringString()
    {
        return $"    {Name}: dd {Value}\n";
    }
}

public class IntData : ConstData<int>
{
    public IntData(string name, int value) : base(name, value)
    {
    }

    public override string GetDeclaringString()
    {
        return $"    {Name}: dd {Value}\n";
    }
}

public class MemoryLocation
{
    public MemoryLocation(string dataLabel)
    {
        DataLabel = dataLabel;
    }
    
    public MemoryLocation(Register baseRegister, int offset)
    {
        Base = baseRegister;
        Offset = offset;
    }

    public MemoryLocation(Register baseRegister, Register indexRegister, Instructions.Size scale, int offset)
    {
        Base = baseRegister;
        Index = indexRegister;
        Scale = scale;
        Offset = offset;
    }

    public string? DataLabel;
    
    // [base + index * scale + displacement]
    
    public Register? Base;
    public Register? Index;
    public Instructions.Size? Scale;
    public int Offset;
    
    public override string ToString()
    {
        if (Base != null)
        {
            var result = $"[{Base}";
            if (Index != null)
            {
                result += $"+{Index}*{Scale.Bytes}";
            }
            if (Offset != 0)
            {
                result += Offset > 0 ? "+" + Offset : $"{Offset}";
            }

            result += "]";
            return result;
        }
        
        return $"[{DataLabel}]";
    }
}

public static class Registers
{
    #region SpecialPurpose
    
    // Points to the base of the current stack frame
    public static Register FramePointer_RBP = new("rbp");
    
    // Points to the top of the current stack frame
    public static Register StackPointer_RSP = new("rsp");
    
    // Return
    public static Register RAX = new("rax");
    public static Register EAX => new("eax", Instructions.Sizes.DWord);
    
    // First int arg
    public static Register RDI => new("rdi");
    public static Register EDI => new("edi", Instructions.Sizes.DWord);
    
    // Second int arg
    public static Register RSI => new("rsi");
    public static Register ESI => new("esi", Instructions.Sizes.DWord);
    
    // Third int arg
    public static Register RDX => new("rdx");
    public static Register EDX => new("edx", Instructions.Sizes.DWord);

    // Fourth int arg, loop counter
    public static Register RCX => new("rcx");
    public static Register ECX = new("ecx", Instructions.Sizes.DWord);
    public static Register CL => new("cl", Instructions.Sizes.Byte);
    
    // Fifth int arg
    public static Register R8 => new("r8");
    public static Register R8d => new("r8d", Instructions.Sizes.DWord);

    // Sixth int arg
    public static Register R9 => new("r9");
    public static Register R9d => new("r9d", Instructions.Sizes.DWord);
    
    #endregion

    #region GeneralPurpose

    public static Register RBX => new("rbx");
        
    #region CalleeOwned
    
    public static Register R10 => new("r10");
    public static Register R10d => new("r10d", Instructions.Sizes.DWord);
    public static Register R11 => new("r11");
    public static Register R11d => new("r11d", Instructions.Sizes.DWord);
    
    #endregion
        
    #region CallerOwned
        
    public static Register R12 => new("r12");
    public static Register R12d => new("r12d", Instructions.Sizes.DWord);
    public static Register R13 => new("r13");
    public static Register R13d => new("r13d", Instructions.Sizes.DWord);
    public static Register R14 => new("r14");
    public static Register R14d => new("r14d", Instructions.Sizes.DWord);
    public static Register R15 => new("r15");
    public static Register R15d => new("r15d", Instructions.Sizes.DWord);

    #endregion
    
    #region FloatingPoint

    public static Register Xmm0 => new("xmm0", Instructions.Sizes.DWord, true);
    public static Register Xmm1 => new("xmm1", Instructions.Sizes.DWord, true);
    public static Register Xmm2 => new("xmm2", Instructions.Sizes.DWord, true);
    public static Register Xmm3 => new("xmm3", Instructions.Sizes.DWord, true);
    public static Register Xmm4 => new("xmm4", Instructions.Sizes.DWord, true);
    public static Register Xmm5 => new("xmm5", Instructions.Sizes.DWord, true);
    public static Register Xmm6 => new("xmm6", Instructions.Sizes.DWord, true);
    public static Register Xmm7 => new("xmm7", Instructions.Sizes.DWord, true);
    public static Register Xmm8 => new("xmm8", Instructions.Sizes.DWord, true);
    public static Register Xmm9 => new("xmm9", Instructions.Sizes.DWord, true);
    public static Register Xmm10 => new("xmm10", Instructions.Sizes.DWord, true);
    public static Register Xmm11 => new("xmm11", Instructions.Sizes.DWord, true);
    public static Register Xmm12 => new("xmm12", Instructions.Sizes.DWord, true);
    public static Register Xmm13 => new("xmm13", Instructions.Sizes.DWord, true);
    public static Register Xmm14 => new("xmm14", Instructions.Sizes.DWord, true);
    public static Register Xmm15 => new("xmm15", Instructions.Sizes.DWord, true);

    #endregion
    
    #endregion

    public static Register GetArgRegister(int pos, bool isFloatingPoint)
    {
        if (isFloatingPoint)
        {
            if (pos == 0) return Xmm0;
            if (pos == 1) return Xmm1;
            if (pos == 2) return Xmm2;
            if (pos == 3) return Xmm3;
            if (pos == 4) return Xmm4;
            if (pos == 5) return Xmm5;
            if (pos == 6) return Xmm6;
            if (pos == 7) return Xmm7;
        }
        else
        {
            if (pos == 0) return RDI;
            if (pos == 1) return RSI;
            if (pos == 2) return RDX;
            if (pos == 3) return RCX;
            if (pos == 4) return R8;
            if (pos == 5) return R9;
        }
        
        throw new ArgumentException();
    }
}

public static class Flags
{
    public static string Zero => "ZF";
    public static string Sign => "SF";
    public static string Carry => "CF";
    public static string Overflow => "OF";
}