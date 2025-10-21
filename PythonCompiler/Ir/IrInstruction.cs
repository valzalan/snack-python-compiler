using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

/// <summary>
/// Class representing an IR instruction.
/// </summary>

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
        var operandList = new List<IIrOperand>();
        foreach (var obj in operands)
        {
            operandList.Add(ConvertObjToOperand(obj));
        }
        Operands = operandList;
    }

    public IrOp Op;
    
    public List<IIrOperand> Operands = [];
    
    public List<VirtualRegister> GetVirtualRegisters()
    {
        var result = new List<VirtualRegister>();
        foreach (var operand in Operands)
        {
            if(operand is VirtualRegister regOp) result.Add(regOp);
        }
        return result;
    }

    public T GetOperandAt<T>(int pos) where T : IIrOperand
    {
        return (T)Operands[pos];
    }

    public bool IsRegisterAt(int pos)
    {
        return Operands[pos] is VirtualRegister;
    }

    public bool IsImmediateAt(int pos)
    {
        return Operands[pos] is ImmediateOperand;
    }

    public bool IsIntImmAt(int pos)
    {
        return Operands[pos] is ImmediateOperand<int>;
    }

    public bool IsFloatImmAt(int pos)
    {
        return Operands[pos] is ImmediateOperand<float>;
    }

    public bool IsStringImmAt(int pos)
    {
        return Operands[pos] is ImmediateOperand<string>;
    }

    public bool IsBoolImmAt(int pos)
    {
        return Operands[pos] is ImmediateOperand<bool>;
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
        return GetOperandAt<ImmediateOperand<int>>(pos).Value;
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
            value = GetOperandAt<ImmediateOperand<float>>(pos).Value;
            return true;
        }

        value = 0;
        return false;
    }

    public bool TryGetStringImm(int pos, out string value)
    {
        if (IsStringImmAt(pos))
        {
            value = GetOperandAt<ImmediateOperand<string>>(pos).Value;
            return true;
        }

        value = "";
        return false;
    }
    
    public bool TryGetBoolImm(int pos, out bool value)
    {
        if (IsBoolImmAt(pos))
        {
            value = GetOperandAt<ImmediateOperand<bool>>(pos).Value;
            return true;
        }

        value = false;
        return false;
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
        if (Op == IrOp.Label)
        {
            return GetLabelStr(0);
        }
        
        var result = Enum.GetName(Op);
        for(var i = 0; i < Operands.Count; i++)
        {
            if (i != 0) result += ",";
            result += $" {Operands[i]}";
        }

        return result;
    }
    
    public static IIrOperand ConvertObjToOperand(object obj)
    {
        switch(obj)
        {
            case IIrOperand operand:
                return operand;
            case int intVal:
                return new ImmediateOperand<int>(intVal);
            case float floatVal:
                return new ImmediateOperand<float>(floatVal);
            case bool boolVal:
                return new ImmediateOperand<bool>(boolVal);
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