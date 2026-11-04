using PythonCompiler.Codegen.Assembly;
using PythonCompiler.SemanticAnalysis;

namespace PythonCompiler.Ir;

//TODO: In llvm ir the Load instruction is used to read from memory!
// This is currently also used to just put values in registers, is this weird?
public class Load : IrInstruction
{
    public Load(IRegister result, IOperand operand, PyType type) : base(IrOp.Load, operand, result)
    {
        Type = type;
    }

    public Load(IRegister result, int imm) : this(result, ConvertObjToOperand(imm), PyType.Int)
    {
    }

    public Load(IRegister result, double imm) : this(result, ConvertObjToOperand(imm), PyType.Float)
    {
    }

    public Load(IRegister result, bool imm) : this(result, ConvertObjToOperand(imm), PyType.Boolean)
    {
    }

    public Load(IRegister result, string imm) : this(result, ConvertObjToOperand(imm), PyType.String)
    {
    }

    public Load(IRegister result, object? imm) : base(IrOp.Load, ConvertObjToOperand(imm), result)
    {
        Type = Util.GetPyType(imm);
    }

    public PyType Type;

    public override string ToString()
    {
        if (Operand1 is Symbol)
        {
            return $"{Result} = load ${Operand1}";
        }
        return $"{Result} = load {Operand1}, {Type.ToString().ToLower()}";
    }
}

public class LoadGlobal : IrInstruction
{
    public LoadGlobal(IRegister result, string name) : base(IrOp.LoadGlobal, result)
    {
        Name = name;
    }

    public string Name;

    public override string ToString()
    {
        return $"{Result} = loadglobal ${Name}";
    }
}

public class LoadCell : IrInstruction
{
    public LoadCell(IRegister result, string name) : base(IrOp.LoadCell, result)
    {
        Name = name;
    }

    public string Name;

    public override string ToString()
    {
        return $"{Result} = loadcell ${Name}";
    }
}

public class LoadClassAttr : IrInstruction
{
    public LoadClassAttr(IRegister result, IOperand cls, string name) : base(IrOp.LoadClassAttr, cls, result)
    {
        Name = name;
    }

    public string Name;

    public override string ToString()
    {
        return $"{Result} = loadclsattr ${Name}";
    }
}
