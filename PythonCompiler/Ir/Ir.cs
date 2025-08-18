using PythonCompiler.Assembly;
using static PythonCompiler.Ir.RegisterType;
using ValueType = PythonCompiler.Assembly.ValueType;

namespace PythonCompiler.Ir;

public enum Operation
{
    Load,
    Store,
    Call,
    Add,
    Sub,
    Mult,
    Div,
    Mod,
    BitAnd,
    BitOr,
    BitXor,
    LShift,
    RShift,
    And,
    Or,
    Neg,
    Not,
    Invert,
    Compare,
    Jump,
    JumpIfNotEqual,
    JumpIfEqual,
    JumpIfGreaterOrEqual,
    JumpIfGreater,
    JumpIfLessOrEqual,
    JumpIfLess,
    Return,
    
    Push,
    Pop,
    Move,
    
    // Weird ones:
    //TODO: What if we delete this, and add type info to each operand? Insert conversion instrs based on them?
    Convert,
    
    // Label is not an operation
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
        
        if (type == FramePointer)
        {
            Name = "framePtr";
        }
        else if (type == StackPointer)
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
        if (type != Return) throw new Exception();
        
        IsFloat = isFloat;
        Type = type;
        
        Name = isFloat ? "fRet" : "rRet";
    }
    
    public VirtualRegister(RegisterType type, int id, bool isFloat)
    {
        if (type == FramePointer || type == StackPointer || type == Return)
            throw new Exception();
        
        Type = type;
        Id = id;
        IsFloat = isFloat;

        var name = isFloat ? "f" : "r";
        if (type == Argument) name += "Arg";
        name += $"{id}";
        Name = name;
    }

    public readonly int Id;
    public bool IsFloat;
    public RegisterType Type;
    public readonly string Name;

    public override string ToString() => Name;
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
    public NameOperand(string name)
    {
        Name = name;
    }

    public string Name;

    public override string ToString() => Name;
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


//TODO: Bool flag instead?
public class ImmediateOperand : Operand
{
}


//TODO: I dont think we should have type operands. Convert ir has registers as operands, add type info as properties?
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
    
    public string GetName(int pos = 0)
    {
        var i = 0;
        foreach (var operand in Operands)
        {
            if (operand is NameOperand n)
            {
                if (i == pos) return n.Name;
                i++;
            }
        }

        throw new Exception();
    }
    
    public VirtualRegister GetRegister(int pos = 0)
    {
        var i = 0;
        foreach (var operand in Operands)
        {
            if (operand is RegisterOperand r)
            {
                if (i == pos) return r.Register;
                i++;
            }
        }

        throw new Exception();
    }

    //TODO: is there an ir with multiple label operands?
    public string GetLabel()
    {
        foreach (var operand in Operands)
        {
            if (operand is LabelOperand l) return l.Label;
        }

        throw new Exception();
    }

    public ValueType GetTypeOperand(int pos = 0)
    {
        var i = 0;
        foreach (var operand in Operands)
        {
            if (operand is TypeOperand t)
            {
                if (i == pos) return t.Type;
                i++;
            }
        }

        throw new Exception();
    }

    public T GetImmediateAt<T>(int pos)
    {
        var i = 0;
        foreach (var operand in Operands)
        {
            if (operand is ImmediateOperand<T> imm)
            {
                if (i == pos) return imm.Value;
                i++;
            }
        }

        throw new Exception();
    }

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
            case string name:
                return new NameOperand(name);
            //TODO:??
            // case Label label:
            //     return new LabelOperand(label.Name);
            case ValueType type:
                return new TypeOperand(type);
            default:
                throw new NotImplementedException();
        }
    }
}