using PythonCompiler.Assembly;
using ValueType = PythonCompiler.Assembly.ValueType;

namespace PythonCompiler.Ir;

//TODO: This ordering based stuff is getting clunkier?
public enum Operation
{
    // NOTE: every name operand should be followed by a type operand NO
    
    // [reg, reg / value / name, type]
    Load,
    // [name, reg / value, type, reg (opt)]
    Store,
    //TODO: This one might should only have a label operand, args should be handled by prev ir instructions no?
    
    // [label, type]
    // [label, reg, type, (... reg, type)]
    //TODO: Remove reg operands from call IR, unused.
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
    JumpIfNotEqual,
    // [label]
    JumpIfEqual,
    // [label]
    JumpIfGreaterOrEqual,
    // [label]
    JumpIfGreater,
    // [label]
    JumpIfLessOrEqual,
    // [label]
    JumpIfLess,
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

public class IrVariable
{
    public string Name;
    public ValueType Type;

    public override string ToString() => $"{Name}, {Enum.GetName(typeof(ValueType), Type)}";
}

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
    public NameOperand(string name, ValueType type)
    {
        Name = name;
        Type = type;
    }

    public string Name;
    public ValueType Type;

    public override string ToString() => $"{Name} ({Enum.GetName(typeof(ValueType), Type)})";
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
        if (Value is string) return "\"{Value}\"";
        return Value.ToString();
    }
}

//TODO: Bool flag instead? HE?
public class ImmediateOperand : Operand
{
}

public class TypeOperand : Operand
{
    public TypeOperand(ValueType type)
    {
        Type = type;
    }

    public ValueType Type;

    public override string ToString() => Enum.GetName(typeof(ValueType), Type);
}

// public enum OperandType
// {
//     Register,
//     Name,
//     Label,
//     Immediate,
// }

//TODO: Use absolute positions when indexing operands?
public class IrInstruction
{
    public IrInstruction(Operation operation)
    {
        Operation = operation;
    }
    
    public IrInstruction(Operation operation, object operand)
    {
        Operation = operation;
        Operands = [ConvertObjToOperand(operand)];
    }
    
    public IrInstruction(Operation operation, List<object> operands)
    {
        Operation = operation;
        var operandList = new List<Operand>();
        foreach (var obj in operands)
        {
            operandList.Add(ConvertObjToOperand(obj));
        }
        Operands = operandList;
    }
    
    //TODO: Is this a good idea?
    //TODO: I dont think an instruction should have a type. the operands should have them separately
    // public Type Type;

    public Operation Operation;

    //TODO: Explicit numbered operands instead of list? meh
    //TODO: def have to think about positions more for Codegen.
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
    
    //TODO: EZ KELL MERT TIPUS ALAPON KAVARODÁS VAN GECIRE
    // public Operand Operand1;
    // public Operand Operand2;
    // public Operand Operand3;
    // public Operand Operand4;

    public T GetOperandAt<T>(int pos) where T : Operand
    {
        return (T)Operands[pos];
    }
    
    // Ezeket kéne lehet inkább kivenni
    // public string GetName(int pos = 0)
    // {
    //     var i = 0;
    //     foreach (var operand in Operands)
    //     {
    //         if (operand is NameOperand n)
    //         {
    //             if (i == pos) return n.Name;
    //             i++;
    //         }
    //     }
    //
    //     throw new Exception();
    // }
    
    // public VirtualRegister GetRegister(int pos = 0)
    // {
    //     var i = 0;
    //     foreach (var operand in Operands)
    //     {
    //         if (operand is RegisterOperand r)
    //         {
    //             if (i == pos) return r.Register;
    //             i++;
    //         }
    //     }
    //
    //     throw new Exception();
    // }

    //TODO: is there an ir with multiple label operands?
    // public string GetLabel()
    // {
    //     foreach (var operand in Operands)
    //     {
    //         if (operand is LabelOperand l) return l.Label;
    //     }
    //
    //     throw new Exception();
    // }

    // public ValueType GetTypeOperand(int pos = 0)
    // {
    //     var i = 0;
    //     foreach (var operand in Operands)
    //     {
    //         if (operand is TypeOperand t)
    //         {
    //             if (i == pos) return t.Type;
    //             i++;
    //         }
    //     }
    //
    //     throw new Exception();
    // }

    // public T GetImmediateAt<T>(int pos)
    // {
    //     var i = 0;
    //     foreach (var operand in Operands)
    //     {
    //         if (operand is ImmediateOperand<T> imm)
    //         {
    //             if (i == pos) return imm.Value;
    //             i++;
    //         }
    //     }
    //
    //     throw new Exception();
    // }

    public bool IsRegisterAt(int pos)
    {
        return Operands[pos] is RegisterOperand;
    }

    public bool IsImmediateAt(int pos)
    {
        return Operands[pos] is ImmediateOperand;
    }

    public bool IsNameAt(int pos)
    {
        return Operands[pos] is NameOperand;
    }

    public bool IsTypeAt(int pos)
    {
        return Operands[pos] is TypeOperand;
    }
    
    public override string ToString()
    {
        var result = Enum.GetName(Operation);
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
            case string _:
                throw new Exception();
            case IrVariable irVar:
                return new NameOperand(irVar.Name, irVar.Type);
            case Label label:
                return new LabelOperand(label.Name);
            case ValueType type:
                return new TypeOperand(type);
            default:
                throw new NotImplementedException();
        }
    }
}