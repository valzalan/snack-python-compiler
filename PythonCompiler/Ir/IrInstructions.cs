using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

public class Brif : IrInstruction
{
    public Brif(IRegister value, BasicBlock thenb, BasicBlock elseb) : base(IrOp.Brif)
    {
        Value = value;
        Operand1 = value;
        if(value is VirtualRegister vr) Uses.Add(vr.Id);
        TrueBlock = thenb;
        Operand2 = thenb;
        FalseBlock = elseb;
        Operand3 = elseb;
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
    public Cmp(Condition condition, IRegister result, IOperand operand1, IOperand operand2) : base(IrOp.Cmp, result, operand1, operand2)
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
    public Fcmp(Condition condition, IRegister result, IOperand operand1, IOperand operand2) : base(IrOp.Fcmp, result, operand1, operand2)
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
    public Ret() : base(IrOp.Return)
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
    public Load(IRegister result, IOperand operand, PyType type) : base(IrOp.Load, result, operand)
    {
        Type = type;
    }

    public Load(IRegister result, int imm) : base(IrOp.Load, result, new ImmOperand<int>(imm))
    {
        Type = PyType.Int;
    }

    public Load(IRegister result, float imm) : base(IrOp.Load, result, new ImmOperand<float>(imm))
    {
        Type = PyType.Float;
    }

    public Load(IRegister result, bool imm) : base(IrOp.Load, result, new ImmOperand<bool>(imm))
    {
        Type = PyType.Boolean;
    }

    public Load(IRegister result, string imm) : base(IrOp.Load, result, new ImmOperand<string>(imm))
    {
        Type = PyType.String;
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

    public override bool ProducesValue => true;
}

public class Store : IrInstruction
{
    public Store(Variable var, IOperand operand, PyType type) : base(IrOp.Store, operand)
    {
        Variable = var;
        Type = type;
    }

    public Store(Variable var, int imm) : base(IrOp.Store, new ImmOperand<int>(imm))
    {
        Variable = var;
        Type = PyType.Int;
    }
    
    public Store(Variable var, float imm) : base(IrOp.Store, new ImmOperand<float>(imm))
    {
        Variable = var;
        Type = PyType.Int;
    }
    
    public Store(Variable var, bool imm) : base(IrOp.Store, new ImmOperand<bool>(imm))
    {
        Variable = var;
        Type = PyType.Int;
    }

    public Store(Variable var, object imm, PyType type) : base(IrOp.Store, ConvertObjToOperand(imm))
    {
        Variable = var;
        Type = type;
    }

    public Variable Variable;
    public PyType Type;

    //TODO: ?
    // public override bool ProducesValue { get; }
    
    public override string ToString()
    {
        return $"${Variable.Name} = store {Operand1}, {Type.ToString().ToLower()}";
    }
}

public class Add : IrInstruction
{
    public Add(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Add, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = add {Operand1}, {Operand2}";
    }
}

public class Fadd : IrInstruction
{
    public Fadd(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Fadd, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = fadd {Operand1}, {Operand2}";
    }
}

public class Sub : IrInstruction
{
    public Sub(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Sub, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = sub {Operand1}, {Operand2}";
    }
}

public class Fsub : IrInstruction
{
    public Fsub(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Fsub, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = fsub {Operand1}, {Operand2}";
    }
}

public class Mult : IrInstruction
{
    public Mult(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Mult, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = mult {Operand1}, {Operand2}";
    }
}

public class Fmult : IrInstruction
{
    public Fmult(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Fmult, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = fmult {Operand1}, {Operand2}";
    }
}

public class Div : IrInstruction
{
    public Div(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Div, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = div {Operand1}, {Operand2}";
    }
}

public class Fdiv : IrInstruction
{
    public Fdiv(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Fdiv, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = fdiv {Operand1}, {Operand2}";
    }
}

public class Mod : IrInstruction
{
    public Mod(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Mod, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = mod {Operand1}, {Operand2}";
    }
}

public class Fmod : IrInstruction
{
    public Fmod(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Fmod, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = fmod {Operand1}, {Operand2}";
    }
}

public class BitAnd : IrInstruction
{
    public BitAnd(IRegister result, IOperand op1, IOperand op2) : base(IrOp.BitAnd, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = bitand {Operand1}, {Operand2}";
    }
}

public class BitOr : IrInstruction
{
    public BitOr(IRegister result, IOperand op1, IOperand op2) : base(IrOp.BitOr, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = bitor {Operand1}, {Operand2}";
    }
}

public class BitXor : IrInstruction
{
    public BitXor(IRegister result, IOperand op1, IOperand op2) : base(IrOp.BitXor, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = bitxor {Operand1}, {Operand2}";
    }
}

public class Lshift : IrInstruction
{
    public Lshift(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Lshift, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = lshift {Operand1}, {Operand2}";
    }
}

public class Rshift : IrInstruction
{
    public Rshift(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Rshift, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = rshift {Operand1}, {Operand2}";
    }
}

public class And : IrInstruction
{
    public And(IRegister result, IOperand op1, IOperand op2) : base(IrOp.And, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = and {Operand1}, {Operand2}";
    }
}

public class Or : IrInstruction
{
    public Or(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Or, result, op1, op2)
    {
    }

    public override string ToString()
    {
        return $"{Result} = or {Operand1}, {Operand2}";
    }
}

public class Neg : IrInstruction
{
    public Neg(IRegister result, IOperand op) : base(IrOp.Neg, result, op)
    {
    }

    public override string ToString()
    {
        return $"{Result} = neg {Operand1}";
    }
}

public class FNeg : IrInstruction
{
    public FNeg(IRegister result, IOperand op) : base(IrOp.Fneg, result, op)
    {
    }

    public override string ToString()
    {
        return $"{Result} = fneg {Operand1}";
    }
}

public class Not : IrInstruction
{
    public Not(IRegister result, IOperand op) : base(IrOp.Not, result, op)
    {
    }

    public override string ToString()
    {
        return $"{Result} = not {Operand1}";
    }
}

public class Invert : IrInstruction
{
    public Invert(IRegister result, IOperand op) : base(IrOp.Invert, result, op)
    {
    }

    public override string ToString()
    {
        return $"{Result} = invert {Operand1}";
    }
}

public class Call : IrInstruction
{
    public Call(Label label, List<IRegister> args, List<PyType> argTypes) : base(IrOp.Call)
    {
        IsVoid = true;
        Label = label;
        Arguments = args;
        ArgumentTypes = argTypes;
    }

    //TODO: Maybe IOperand args?
    public Call(Label label, IRegister result, PyType resultType, List<IRegister> args, List<PyType> argTypes) : base(IrOp.Call, result)
    {
        IsVoid = false;
        ResultType = resultType;
        Label = label;
        Arguments = args;
        ArgumentTypes = argTypes;
    }

    public PyType? ResultType;

    public bool IsVoid;
    //TODO: Should it be a label?
    // public string FunctionName;
    public Label Label;
    public List<IRegister> Arguments;
    public List<PyType> ArgumentTypes;
    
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
    public Convert(IRegister result, PyType resultType, IOperand op, PyType opType) : base(IrOp.Convert, result, op)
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