using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

public class Store : IrInstruction
{
    public Store(string name, IOperand operand, PyType type = PyType.Unknown) : base(IrOp.Store, operand)
    {
        Name = name;
        Type = type;
    }

    public Store(string name, object imm, PyType type) : this(name, ConvertObjToOperand(imm), type)
    {
    }

    // public Variable Variable;
    public string Name;
    public PyType Type;

    public override string ToString()
    {
        return $"${Name} = store {Operand1}, {Type.ToString().ToLower()}";
    }
}

public class StoreGlobal : IrInstruction
{
    public StoreGlobal(string name, IOperand operand) : base(IrOp.Store, operand)
    {
        Name = name;
        // Type = type;
    }

    public string Name;
    // public PyType Type;

    public override string ToString()
    {
        return $"${Name} = storeglobal {Operand1}";
    }
}