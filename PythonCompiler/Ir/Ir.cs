using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

public enum IrOp
{
    // [reg, reg / value / name, type]
    Load,
    // [name, reg / value, type, reg (opt)]
    Store,
    // [label]
    Call,
    // [reg, reg / value, reg]
    Add,
    // [reg, reg / value, reg]
    Sub,
    //TODO: Can value be here at 2.?
    // [reg, reg / value?, reg]
    Mult,
    //TODO: Can value be here at 2.?
    // [reg, reg / value?, reg]
    Div,
    // [reg, reg, reg]
    Mod,
    // [reg, reg, reg]
    BitAnd,
    // [reg, reg, reg]
    BitOr,
    // [reg, reg, reg]
    BitXor,
    // [reg, reg, reg]
    LShift,
    // [reg, reg, reg]
    RShift,
    // [reg, reg, reg]
    And,
    // [reg, reg, reg]
    Or,
    // [reg, reg]
    Neg,
    // [reg, reg]
    Not,
    // [reg]
    Invert,
    // [reg, reg / value]
    Compare,
    // [label]
    Jump,
    // [label]
    
    //TODO: Should we introduce Jbe, Jb, Jp and family OR keep these somewhat abstract and switch in codegen?
    // If the ir's purpose is to abstract away the switching logic for floating point then we should keep these abstract as well.
    // CHECK if there's any difference between the pairs (or if they're even pairs?)
    JmpNotEq,
    // [label]
    JmpEq,
    // [label]
    JmpGreaterEq,
    // [label]
    JmpGreater,
    // [label]
    JmpLessEq,
    // [label]
    JmpLess,
    // []
    Return,
    // [reg, (...) reg]
    Push,
    // [reg, (...) reg]
    Pop,
    // [reg, reg / value]
    Move,
    
    // Weird ones:
    //TODO: What if we delete this, and add type info to each operand? Insert conversion instrs based on them?
    
    // [reg, reg, type, type]
    Convert,
    
    // Label is not an operation
    // [label]
    Label,
}

public enum RegisterType
{
    General,
    Argument,
    Return,
    FramePointer,
    StackPointer
}

//TODO: Maybe virtual registers should not have a distinction between float and int?
// I mean they kinda must have in some way, unless type info is in ir, then we can use that
public class VirtualRegister
{
    public VirtualRegister(RegisterType type)
    {
        Type = type;
        
        if (type == RegisterType.FramePointer)
        {
            Name = "framePtr";
        }
        else if (type == RegisterType.StackPointer)
        {
            Name = "stackPtr";
        }
        else
        {
            throw new Exception();
        }
    }

    public VirtualRegister(RegisterType type, bool isFloat)
    {
        if (type != RegisterType.Return) throw new Exception();
        
        IsFloat = isFloat;
        Type = type;
        
        Name = isFloat ? "fRet" : "rRet";
    }
    
    public VirtualRegister(RegisterType type, int id, bool isFloat)
    {
        if (type == RegisterType.FramePointer || type == RegisterType.StackPointer || type == RegisterType.Return)
            throw new Exception();
        
        Type = type;
        Id = id;
        IsFloat = isFloat;

        var name = isFloat ? "f" : "r";
        if (type == RegisterType.Argument) name += "Arg";
        name += $"{id}";
        Name = name;
    }

    public readonly int Id;
    public bool IsFloat;
    public RegisterType Type;
    public readonly string Name;

    public override string ToString() => Name;

    public static VirtualRegister FramePtr = new(RegisterType.FramePointer);
    public static VirtualRegister StackPtr = new(RegisterType.StackPointer);
    
    public static VirtualRegister Return => new(RegisterType.Return, false);
    public static VirtualRegister FloatReturn => new(RegisterType.Return, true);
    public static VirtualRegister Arg1 => new(RegisterType.Argument, 0, false);
    public static VirtualRegister Arg2 => new(RegisterType.Argument, 1, false);
    public static VirtualRegister Arg3 => new(RegisterType.Argument, 2, false);
    public static VirtualRegister Arg4 => new(RegisterType.Argument, 3, false);

    public static VirtualRegister FloatArg1 => new(RegisterType.Argument, 0, true);
    public static VirtualRegister FloatArg2 => new(RegisterType.Argument, 1, true);
    public static VirtualRegister FloatArg3 => new(RegisterType.Argument, 2, true);
    public static VirtualRegister FloatArg4 => new(RegisterType.Argument, 3, true);
}

public class Variable
{
    public string Name;
    public PyType Type { get; set; }
    
    public List<PyType> ItemTypes = [];

    public override string ToString()
    {
        var result = $"{Name} ({Enum.GetName(Type)})";
        
        if (Type == PyType.List)
        {
            var itemTypeStr = "[";
            for (var i = 1; i < ItemTypes.Count; i++)
            {
                var type = ItemTypes[i];
                itemTypeStr += $"{type}";
                if (i != ItemTypes.Count - 1) itemTypeStr += ", ";
            }
            itemTypeStr += "]";
            result += $", {itemTypeStr}";
        }

        return result;
    }
}

// TODO: Use empty interface instead? 
public abstract class Operand
{
}

public class RegisterOperand : Operand
{
    public RegisterOperand(VirtualRegister register)
    {
        Register = register;
    }

    public VirtualRegister Register;

    public override string ToString() => Register.ToString();
}

public class NameOperand : Operand
{
    public NameOperand(string name, PyType type)
    {
        Name = name;
        Type = type;
    }

    public string Name;
    public PyType Type;

    public override string ToString() => $"{Name} ({Enum.GetName(Type)})";
}

public class LabelOperand : Operand
{
    public LabelOperand(string label)
    {
        Label = label;
    }

    public string Label;

    public override string ToString() => Label;
}

public class ImmediateOperand<T> : ImmediateOperand
{
    public ImmediateOperand(T value)
    {
        Value = value;
    }

    public T Value;

    public override string ToString()
    {
        if (Value is string) return $"\"{Value}\"";
        return Value.ToString();
    }
}

public class ImmediateOperand : Operand
{
}

public class TypeOperand : Operand
{
    public TypeOperand(PyType type)
    {
        Type = type;
    }

    public PyType Type;

    public override string ToString() => Enum.GetName(Type);
}

// public enum OperandType
// {
//     Register,
//     Name,
//     Label,
//     Immediate,
// }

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
        var operandList = new List<Operand>();
        foreach (var obj in operands)
        {
            operandList.Add(ConvertObjToOperand(obj));
        }
        Operands = operandList;
    }

    public IrOp Op;
    
    public List<Operand> Operands = [];
    
    public List<VirtualRegister> GetRegisterOperands()
    {
        var result = new List<VirtualRegister>();
        foreach (var operand in Operands)
        {
            if(operand is RegisterOperand regOp) result.Add(regOp.Register);
        }
        return result;
    }

    public T GetOperandAt<T>(int pos) where T : Operand
    {
        return (T)Operands[pos];
    }

    public bool IsRegisterAt(int pos)
    {
        return Operands[pos] is RegisterOperand;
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
        return Operands[pos] is NameOperand;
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
        return GetOperandAt<LabelOperand>(pos).Label;
    }
    
    public PyType GetType(int pos)
    {
        return GetOperandAt<TypeOperand>(pos).Type;
    }

    public string GetName(int pos)
    {
        return GetOperandAt<NameOperand>(pos).Name;
    }

    public VirtualRegister GetRegister(int pos)
    {
        return GetOperandAt<RegisterOperand>(pos).Register;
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
            name = GetOperandAt<NameOperand>(pos).Name;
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
    
    public static Operand ConvertObjToOperand(object obj)
    {
        //TODO: Potential problem with imm string, label, and name?
        switch(obj)
        {
            case Operand operand:
                return operand;
            case VirtualRegister vreg:
                return new RegisterOperand(vreg);
            case int intVal:
                return new ImmediateOperand<int>(intVal);
            case float floatVal:
                return new ImmediateOperand<float>(floatVal);
            case bool boolVal:
                return new ImmediateOperand<bool>(boolVal);
            // case string strVal:
            //     return new ImmediateOperand<string>(strVal);
            case string:
                throw new Exception();
            case Variable irVar:
                return new NameOperand(irVar.Name, irVar.Type);
            case Label label:
                return new LabelOperand(label.Name);
            case PyType type:
                return new TypeOperand(type);
            default:
                throw new NotImplementedException();
        }
    }
}