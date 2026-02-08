using PythonCompiler.Assembly;
using PythonCompiler.Codegen;
using PythonCompiler.PythonAst;

namespace PythonCompiler.Ir;

/// <summary>
/// Class representing an IR instruction.
/// </summary>

// Is this always in pure SSA?

public class IrInstruction
{
    public IrInstruction(IrOp op)
    {
        Op = op;
    }
    
    // public IrInstruction(IrOp op, object operand)
    // {
    //     Op = op;
    //     Operands = [ConvertObjToOperand(operand)];
    // }
    
    // public IrInstruction(IrOp op, List<object> operands)
    // {
    //     Op = op;
    //     var operandList = new List<IOperand>();
    //     foreach (var obj in operands)
    //     {
    //         operandList.Add(ConvertObjToOperand(obj));
    //     }
    //     Operands = operandList;
    // }

    public IrInstruction(IrOp op, IOperand operand1)
    {
        Op = op;
        Operand1 = operand1;
        if (operand1 is VirtualRegister v1) Uses.Add(v1.Id);
    }

    public IrInstruction(IrOp op, IRegister result)
    {
        Op = op;
        Result = result;
        if (result is VirtualRegister vr) Def = vr.Id;
    }

    public IrInstruction(IrOp op, IRegister result, IOperand operand1)
    {
        Op = op;
        Result = result;
        if (result is VirtualRegister vr) Def = vr.Id;
        Operand1 = operand1;
        if (operand1 is VirtualRegister v1) Uses.Add(v1.Id);
    }

    public IrInstruction(IrOp op, IRegister result, IOperand operand1, IOperand operand2)
    {
        Op = op;
        Result = result;
        if (result is VirtualRegister vr) Def = vr.Id;
        Operand1 = operand1;
        if (operand1 is VirtualRegister v1) Uses.Add(v1.Id);
        Operand2 = operand2;
        if (operand2 is VirtualRegister v2) Uses.Add(v2.Id);
    }

    public IrOp Op;

    public virtual bool IsTerminator { get; } = false;
    //TODO: Might be useful for printing v1 = op v2 forms?
    public virtual bool ProducesValue { get; } = false;

    public IRegister? Result;
    public IOperand? Operand1;
    public IOperand? Operand2;
    public IOperand? Operand3;

    public int? Def { get; }
    public HashSet<int> Uses = [];

    public List<BasicBlock> GetBasicBlockOperands()
    {
        var result = new List<BasicBlock>();
        if (Operand1 is BasicBlock bb1) result.Add(bb1);
        if (Operand2 is BasicBlock bb2) result.Add(bb2);
        if (Operand3 is BasicBlock bb3) result.Add(bb3);
        return result;
    }

    public List<Variable> GetVariableOperands()
    {
        var result = new List<Variable>();
        if (Operand1 is Variable var1) result.Add(var1);
        if (Operand2 is Variable var2) result.Add(var2);
        if (Operand3 is Variable var3) result.Add(var3);
        return result;
    }
    
    // public override string ToString()
    // {
    //     var result = Op.ToString().ToLower();
    //     for(var i = 0; i < Operands.Count; i++)
    //     {
    //         if (i != 0) result += ",";
    //         result += $" {Operands[i]}".ToLower();
    //     }
    //
    //     return result;
    // }

    public static IOperand ConvertObjToOperand(object obj)
    {
        switch(obj)
        {
            case IOperand operand:
                return operand;
            case int intVal:
                return new ImmOperand<int>(intVal);
            case float floatVal:
                return new ImmOperand<float>(floatVal);
            case bool boolVal:
                return new ImmOperand<bool>(boolVal);
            // case string strVal:
            //     return new ImmediateOperand<string>(strVal);
            case PyType type:
                return new TypeOperand(type);
            case string:
                throw new Exception();
            default:
                throw new NotImplementedException();
        }
    }
}