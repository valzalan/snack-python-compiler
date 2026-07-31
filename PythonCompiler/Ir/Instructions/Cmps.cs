using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Ir;

public class Cmp : IrInstruction
{
    public Cmp(Comparison comparison, IRegister result, IOperand operand1, IOperand operand2) : base(IrOp.Cmp, operand1, operand2, result)
    {
        Comparison = comparison;
    }

    public Comparison Comparison;

    public override string ToString()
    {
        return $"{Result} = cmp {Comparison.ToString().ToLower()}, {Operand1}, {Operand2}";
    }
}

public class Fcmp : IrInstruction
{
    public Fcmp(Comparison comparison, IRegister result, IOperand operand1, IOperand operand2) : base(IrOp.Fcmp, operand1, operand2, result)
    {
        Comparison = comparison;
    }

    public Comparison Comparison;

    public override string ToString()
    {
        return $"{Result} = fcmp {Comparison.ToString().ToLower()}, {Operand1}, {Operand2}";
    }
}

public class Rcmp : IrInstruction
{
    public Rcmp(Comparison comparison, IRegister result, IOperand operand1, IOperand operand2) : base(IrOp.Rcmp, operand1, operand2, result)
    {
        Comparison = comparison;
    }

    public Comparison Comparison;

    public override string ToString()
    {
        return $"{Result} = rcmp {Comparison.ToString().ToLower()}, {Operand1}, {Operand2}";
    }
}