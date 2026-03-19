using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

public class Brif : IrInstruction
{
    public Brif(IRegister value, BasicBlock trueBlock, BasicBlock falseBlock) : base(IrOp.Brif)
    {
        Value = value;
        Operand1 = value;
        if (value is VirtualRegister vr) Uses.Add(vr.Id);
        TrueBlock = trueBlock;
        Operand2 = trueBlock;
        FalseBlock = falseBlock;
        Operand3 = falseBlock;
    }

    public IRegister Value;
    public BasicBlock TrueBlock;
    public BasicBlock FalseBlock;

    public override bool IsTerminator => true;

    public override string ToString()
    {
        return $"brif {Value}, {TrueBlock}, {FalseBlock}";
    }
}

public class Br : IrInstruction
{
    public Br(BasicBlock block) : base(IrOp.Br, block)
    {
        Block = block;
    }

    public BasicBlock Block;

    public override bool IsTerminator => true;

    public override string ToString()
    {
        return $"br {Block}";
    }
}

public class Cmp : IrInstruction
{
    public Cmp(Condition condition, IRegister result, IOperand operand1, IOperand operand2) : base(IrOp.Cmp, operand1, operand2, result)
    {
        Condition = condition;
    }

    //TODO: Maybe shouldn't use asm condition code here, not every cc is applicable for this ir.
    public Condition Condition;

    public override string ToString()
    {
        return $"{Result} = cmp {Condition.ToString().ToLower()}, {Operand1}, {Operand2}";
    }
}

public class Fcmp : IrInstruction
{
    public Fcmp(Condition condition, IRegister result, IOperand operand1, IOperand operand2) : base(IrOp.Fcmp, operand1, operand2, result)
    {
        Condition = condition;
    }

    //TODO: Maybe shouldn't use asm condition code here, not every cc is applicable for this ir.
    public Condition Condition;

    public override string ToString()
    {
        return $"{Result} = fcmp {Condition.ToString().ToLower()}, {Operand1}, {Operand2}";
    }
}

public class Ret : IrInstruction
{
    public Ret() : base(IrOp.Ret)
    {
    }

    public override bool IsTerminator => true;

    public override string ToString()
    {
        return "ret";
    }
}

//TODO: Maybe ret instruction shouldnt have operand and type on it. void and non void returns can both exist in a function
// and we want only one exit block with one return? do we really want only one exit block
// public class Ret : IrInstruction
// {
//     public Ret() : base(IrOp.Return)
//     {
//         IsVoid = true;
//     }
//
//     public Ret(IOperand operand, PyType type) : base(IrOp.Return, operand)
//     {
//         Type = type;
//         IsVoid = false;
//     }
//
//     public PyType? Type;
//
//     public bool IsVoid;
//
//     public override bool IsTerminator => true;
//
//     public override string ToString()
//     {
//         if (IsVoid) return "ret";
//
//         return $"ret {Type.ToString()!.ToLower()} {Operand1}";
//     }
// }

public class Load : IrInstruction
{
    public Load(IRegister result, IOperand operand, PyType type) : base(IrOp.Load, operand, result)
    {
        Type = type;
    }

    public Load(IRegister result, int imm) : this(result, new ImmOperand<int>(imm), PyType.Int)
    {
    }

    public Load(IRegister result, float imm) : this(result, new ImmOperand<float>(imm), PyType.Float)
    {
    }

    public Load(IRegister result, bool imm) : this(result, new ImmOperand<bool>(imm), PyType.Boolean)
    {
    }

    public Load(IRegister result, string imm) : this(result, new ImmOperand<string>(imm), PyType.String)
    {
    }

    public PyType Type;

    public override string ToString()
    {
        if (Operand1 is Variable)
        {
            return $"{Result} = load ${Operand1}, {Type.ToString().ToLower()}";
        }
        return $"{Result} = load {Operand1}, {Type.ToString().ToLower()}";
    }
}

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

    public Store(Variable var, float imm) : this(var, imm, PyType.Float)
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

public class Add : IrInstruction
{
    public Add(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Add, op1, op2, result)
    {
    }
}

public class Fadd : IrInstruction
{
    public Fadd(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Fadd, op1, op2, result)
    {
    }
}

public class Uadd : IrInstruction
{
    public Uadd(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Uadd, op1, op2, result)
    {
    }
}

public class NewAdd : IrInstruction
{
    public NewAdd(IRegister result, IOperand op1, PyType type1, IOperand op2, PyType type2) : base(IrOp.NewAdd, op1, op2, result)
    {
        Type1 = type1;
        Type2 = type2;
        // HasImmOperand = type1 != PyType.Unknown || type2 != PyType.Unknown;
    }

    public PyType Type1;
    public PyType Type2;

    public bool HasImmOperand;

    public override string ToString()
    {
        return $"{Result} = newadd {Operand1} ({Type1}), {Operand2} ({Type2})";
    }
}

public class Sub : IrInstruction
{
    public Sub(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Sub, op1, op2, result)
    {
    }
}

public class Fsub : IrInstruction
{
    public Fsub(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Fsub, op1, op2, result)
    {
    }
}

public class Usub : IrInstruction
{
    public Usub(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Usub, op1, op2, result)
    {
    }
}

public class Mult : IrInstruction
{
    public Mult(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Mult, op1, op2, result)
    {
    }
}

public class Fmult : IrInstruction
{
    public Fmult(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Fmult, op1, op2, result)
    {
    }
}

public class Umult : IrInstruction
{
    public Umult(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Umult, op1, op2, result)
    {
    }
}

public class Div : IrInstruction
{
    public Div(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Div, op1, op2, result)
    {
    }
}

public class Fdiv : IrInstruction
{
    public Fdiv(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Fdiv, op1, op2, result)
    {
    }
}

public class Udiv : IrInstruction
{
    public Udiv(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Udiv, op1, op2, result)
    {
    }
}


public class Mod : IrInstruction
{
    public Mod(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Mod, op1, op2, result)
    {
    }
}

public class Fmod : IrInstruction
{
    public Fmod(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Fmod, op1, op2, result)
    {
    }
}

public class Umod : IrInstruction
{
    public Umod(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Umod, op1, op2, result)
    {
    }
}

public class BitAnd : IrInstruction
{
    public BitAnd(IRegister result, IOperand op1, IOperand op2) : base(IrOp.BitAnd, op1, op2, result)
    {
    }
}

public class BitOr : IrInstruction
{
    public BitOr(IRegister result, IOperand op1, IOperand op2) : base(IrOp.BitOr, op1, op2, result)
    {
    }
}

public class BitXor : IrInstruction
{
    public BitXor(IRegister result, IOperand op1, IOperand op2) : base(IrOp.BitXor, op1, op2, result)
    {
    }
}

public class Lshift : IrInstruction
{
    public Lshift(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Lshift, op1, op2, result)
    {
    }
}

public class Rshift : IrInstruction
{
    public Rshift(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Rshift, op1, op2, result)
    {
    }
}

public class And : IrInstruction
{
    public And(IRegister result, IOperand op1, IOperand op2) : base(IrOp.And, op1, op2, result)
    {
    }
}

public class Or : IrInstruction
{
    public Or(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Or, op1, op2, result)
    {
    }
}

public class Neg : IrInstruction
{
    public Neg(IRegister result, IOperand op) : base(IrOp.Neg, op, result)
    {
    }
}

public class FNeg : IrInstruction
{
    public FNeg(IRegister result, IOperand op) : base(IrOp.Fneg, op, result)
    {
    }
}

public class Not : IrInstruction
{
    public Not(IRegister result, IOperand op) : base(IrOp.Not, op, result)
    {
    }
}

public class Invert : IrInstruction
{
    public Invert(IRegister result, IOperand op) : base(IrOp.Invert, op, result)
    {
    }
}

public class Call : IrInstruction
{
    public Call(Label label) : base(IrOp.Call)
    {
        IsVoid = true;
        Label = label;
    }

    public Call(Label label, List<IRegister> args, List<PyType> argTypes) : base(IrOp.Call)
    {
        IsVoid = true;
        Label = label;
        Arguments.AddRange(args);
        ArgumentTypes.AddRange(argTypes);
    }

    //TODO: Maybe IOperand args?
    public Call(Label label, IRegister result, PyType resultType, List<IRegister> args, List<PyType> argTypes) : base(IrOp.Call, result)
    {
        IsVoid = false;
        ResultType = resultType;
        Label = label;
        Arguments.AddRange(args);
        ArgumentTypes.AddRange(argTypes);
    }

    public PyType? ResultType;

    public bool IsVoid;
    //TODO: Should it be a label?
    // public string FunctionName;
    public Label Label;
    public List<IRegister> Arguments = [];
    public List<PyType> ArgumentTypes = [];
    
    public override string ToString()
    {
        var argStr = "(";
        for (var i = 0; i < Arguments.Count; i++)
        {
            var type = ArgumentTypes[i];
            var op = Arguments[i];
            argStr += $"{type.ToString().ToLower()} {op}";
            if (Arguments.Count > 1 && i != Arguments.Count - 1)
            {
                argStr += ", ";
            }
        }
        argStr += ")";

        if (IsVoid)
        {
            return $"call void {Label.Name}{argStr}";
        }

        var resType = ResultType.ToString()!.ToLower();
        return $"{Result} = call {resType} {Label.Name}{argStr}";
    }
}

public class Convert : IrInstruction
{
    public Convert(IRegister result, PyType resultType, IOperand op, PyType opType) : base(IrOp.Convert, op, result)
    {
        Result = result;
        ResultType = resultType;
        OperandType = opType;
    }

    public PyType ResultType;
    public PyType OperandType;

    public override string ToString()
    {
        var resType = ResultType.ToString().ToLower();
        var opType = OperandType.ToString().ToLower();
        return $"{Result} = convert {resType} {opType} {Operand1}";
    }
}