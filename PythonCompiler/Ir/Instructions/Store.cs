using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

public class Store : IrInstruction
{
    public Store(Variable var, IOperand operand, PyType type) : base(IrOp.Store, operand)
    {
        Variable = var;
        Type = type;
    }

    public Store(Variable var, object imm, PyType type) : this(var, ConvertObjToOperand(imm), type)
    {
    }

    public Store(Variable var, int imm) : this(var, imm, PyType.Int)
    {
    }

    public Store(Variable var, double imm) : this(var, imm, PyType.Float)
    {
    }

    public Store(Variable var, bool imm) : this(var, imm, PyType.Boolean)
    {
    }

    public Variable Variable;
    public PyType Type;

    public override string ToString()
    {
        return $"${Variable.Name} = store {Operand1}, {Type.ToString().ToLower()}";
    }
}