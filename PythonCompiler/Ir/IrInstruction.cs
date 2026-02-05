using PythonCompiler.Assembly;
using PythonCompiler.Codegen;
using PythonCompiler.PythonAst;

namespace PythonCompiler.Ir;

/// <summary>
/// Class representing an IR instruction.
/// </summary>

//TODO: This form might be more readable
// v3 = add v1 v2

public class IrInstruction
{
    public IrInstruction(IrOp op)
    {
        Op = op;
    }
    
    public IrInstruction(IrOp op, object operand)
    {
        Op = op;
        Operands = [ConvertObjToOperand(operand)];
    }
    
    public IrInstruction(IrOp op, List<object> operands)
    {
        Op = op;
        var operandList = new List<IOperand>();
        foreach (var obj in operands)
        {
            operandList.Add(ConvertObjToOperand(obj));
        }
        Operands = operandList;
    }

    // public IrInstruction(IrOp op, IRegister result, IOperand operand1, IOperand operand2)
    // {
    //     Op = op;
    //     Operands = [result, operand1, operand2];
    //     Result = result;
    //     Operand1 = operand1;
    //     Operand2 = operand2;
    // }

    public IrOp Op;
    
    public List<IOperand> Operands = [];

    public virtual bool IsTerminator { get; } = false;
    //TODO: Might be useful for printing v1 = op v2 forms?
    public virtual bool ProducesValue { get; } = false;

    //TODO: This might be better after all.
    // public IRegister Result;
    // public IOperand Operand1;
    // public IOperand Operand2;
    // public IOperand Operand3;
    
    public List<VirtualRegister> GetVirtualRegisters()
    {
        var result = new List<VirtualRegister>();
        foreach (var operand in Operands)
        {
            if(operand is VirtualRegister regOp) result.Add(regOp);
        }
        return result;
    }

    public T GetOperandAt<T>(int pos) where T : IOperand
    {
        return (T)Operands[pos];
    }

    public bool IsRegisterAt(int pos)
    {
        return Operands[pos] is VirtualRegister || Operands[pos] is Register;
    }

    public bool IsImmediateAt(int pos)
    {
        return Operands[pos] is ImmOperand;
    }

    public bool IsIntImmAt(int pos)
    {
        return Operands[pos] is ImmOperand<int>;
    }

    public bool IsFloatImmAt(int pos)
    {
        return Operands[pos] is ImmOperand<float>;
    }

    public bool IsStringImmAt(int pos)
    {
        return Operands[pos] is ImmOperand<string>;
    }

    public bool IsBoolImmAt(int pos)
    {
        return Operands[pos] is ImmOperand<bool>;
    }

    public bool IsNameAt(int pos)
    {
        return Operands[pos] is Variable;
    }

    public bool IsTypeAt(int pos)
    {
        return Operands[pos] is TypeOperand;
    }

    //TODO:?
    public Label GetLabel(int pos)
    {
        return new Label(GetLabelStr(pos));
    }

    //TODO:?
    public string GetLabelStr(int pos)
    {
        return GetOperandAt<Label>(pos).Name;
    }
    
    public PyType GetType(int pos)
    {
        return GetOperandAt<TypeOperand>(pos).Type;
    }

    public string GetName(int pos)
    {
        return GetOperandAt<Variable>(pos).Name;
    }

    public VirtualRegister GetRegister(int pos)
    {
        return GetOperandAt<VirtualRegister>(pos);
    }

    public bool TryGetRegister(int pos, out VirtualRegister reg)
    {
        //TODO: Add operand count check to IsXAt methods?
        if (Operands.Count > pos && IsRegisterAt(pos))
        {
            reg = GetRegister(pos);
            return true;
        }

        reg = null;
        return false;
    }

    public int GetIntImm(int pos)
    {
        return GetOperandAt<ImmOperand<int>>(pos).Value;
    }

    public bool TryGetIntImm(int pos, out int value)
    {
        if (IsIntImmAt(pos))
        {
            value = GetIntImm(pos);
            return true;
        }

        value = 0;
        return false;
    }

    public bool TryGetFloatImm(int pos, out float value)
    {
        if (IsFloatImmAt(pos))
        {
            value = GetOperandAt<ImmOperand<float>>(pos).Value;
            return true;
        }

        value = 0;
        return false;
    }

    public bool TryGetStringImm(int pos, out string value)
    {
        if (IsStringImmAt(pos))
        {
            value = GetOperandAt<ImmOperand<string>>(pos).Value;
            return true;
        }

        value = "";
        return false;
    }
    
    public bool TryGetBoolImm(int pos, out bool value)
    {
        if (IsBoolImmAt(pos))
        {
            value = GetOperandAt<ImmOperand<bool>>(pos).Value;
            return true;
        }

        value = false;
        return false;
    }

    public List<BasicBlock> GetBasicBlockOperands()
    {
        var result = new List<BasicBlock>();
        foreach (var operand in Operands)
        {
            if(operand is BasicBlock block) result.Add(block);
        }
        return result;
    }
    
    public bool TryGetName(int pos, out string name)
    {
        if (IsNameAt(pos))
        {
            name = GetOperandAt<Variable>(pos).Name;
            return true;
        }

        name = "";
        return false;
    }
    
    public override string ToString()
    {
        var result = Op.ToString().ToLower();
        for(var i = 0; i < Operands.Count; i++)
        {
            if (i != 0) result += ",";
            result += $" {Operands[i]}".ToLower();
        }

        return result;
    }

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