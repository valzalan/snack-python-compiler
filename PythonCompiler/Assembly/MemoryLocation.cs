namespace PythonCompiler.Assembly;

public class MemoryLocation : IOperand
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

    public MemoryLocation(Register baseRegister, Register indexRegister, Size scale, int offset)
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
    public Size? Scale;
    
    public int Offset;
    
    public Size Size { get; } = Sizes.QWord;
    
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