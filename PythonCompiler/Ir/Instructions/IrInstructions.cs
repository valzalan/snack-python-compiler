using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Ir;

public class Address : IrInstruction
{
    public Address(IRegister result, IOperand op) : base(IrOp.Address, op, result)
    {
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

public class Box : IrInstruction
{
    public Box(IRegister result, IOperand op1, PyType type) : base(IrOp.Box, op1, result)
    {
        Type = type;
    }

    public Box(IRegister result, object op1) : base(IrOp.Box, ConvertObjToOperand(op1), result)
    {
        Type = Util.GetPyType(op1);
    }

    public Box(IRegister result, int imm) : base(IrOp.Box, new ValueOperand<int>(imm), result)
    {
        Type = PyType.Int;
    }

    public Box(IRegister result, double imm) : base(IrOp.Box, new ValueOperand<double>(imm), result)
    {
        Type = PyType.Float;
    }

    public Box(IRegister result, bool imm) : base(IrOp.Box, new ValueOperand<bool>(imm), result)
    {
        Type = PyType.Boolean;
    }

    public Box(IRegister result, string str) : base(IrOp.Box, new ValueOperand<string>(str), result)
    {
        Type = PyType.String;
    }

    public PyType Type;

    public override string ToString()
    {
        return $"{Result} = box {Type.ToString().ToLower()} {Operand1}";
    }
}

public class Unbox : IrInstruction
{
    public Unbox(IRegister result, IRegister op) : base(IrOp.Unbox, op, result)
    {
    }
}

//TODO: We also have a convert!
public class Cast : IrInstruction
{
    public Cast(IRegister result, PyType type, IOperand op) : base(IrOp.Cast, op, result)
    {
        Type = type;
    }

    public PyType Type;

    public override string ToString()
    {
        return $"{Result} = cast {Type.ToString().ToLower()} {Operand1}";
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

//TODO: We have to rename these to something else!! "R" means "reflected" in python: __radd__ is a specific thing, and it's a real dunder method.
public class Radd : IrInstruction
{
    public Radd(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Radd, op1, op2, result)
    {
    }
}

// public class Radd : IrInstruction
// {
//     public Radd(IRegister result, IOperand op1, PyType type1, IOperand op2, PyType type2) : base(IrOp.Radd, op1, op2, result)
//     {
//         Type1 = type1;
//         Type2 = type2;
//     }
//
//     public PyType Type1;
//     public PyType Type2;
//
//     public override string ToString()
//     {
//         return $"{Result} = radd {Operand1} ({Type1}), {Operand2} ({Type2})";
//     }
// }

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

public class Rsub : IrInstruction
{
    public Rsub(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Rsub, op1, op2, result)
    {
    }
}

// public class Rsub : IrInstruction
// {
//     public Rsub(IRegister result, IOperand op1, PyType type1, IOperand op2, PyType type2) : base(IrOp.Rsub, op1, op2, result)
//     {
//         Type1 = type1;
//         Type2 = type2;
//     }
//
//     public PyType Type1;
//     public PyType Type2;
//
//     public override string ToString()
//     {
//         return $"{Result} = rsub {Operand1} ({Type1}), {Operand2} ({Type2})";
//     }
// }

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

public class Rmult : IrInstruction
{
    public Rmult(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Rmult, op1, op2, result)
    {
    }
}

// public class Rmult : IrInstruction
// {
//     public Rmult(IRegister result, IOperand op1, PyType type1, IOperand op2, PyType type2) : base(IrOp.Rmult, op1, op2, result)
//     {
//         Type1 = type1;
//         Type2 = type2;
//     }
//
//     public PyType Type1;
//     public PyType Type2;
//
//     public override string ToString()
//     {
//         return $"{Result} = rmult {Operand1} ({Type1}), {Operand2} ({Type2})";
//     }
// }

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

public class Rdiv : IrInstruction
{
    public Rdiv(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Rdiv, op1, op2, result)
    {
    }
}

public class FloorDiv : IrInstruction
{
    public FloorDiv(IRegister result, IOperand op1, IOperand op2) : base(IrOp.FloorDiv, op1, op2, result)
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

public class Rmod : IrInstruction
{
    public Rmod(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Rmod, op1, op2, result)
    {
    }
}

public class Pow : IrInstruction
{
    public Pow(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Pow, op1, op2, result)
    {
    }
}

public class BitAnd : IrInstruction
{
    public BitAnd(IRegister result, IOperand op1, IOperand op2) : base(IrOp.BitAnd, op1, op2, result)
    {
    }
}

public class RBitAnd : IrInstruction
{
    public RBitAnd(IRegister result, IOperand op1, IOperand op2) : base(IrOp.RBitAnd, op1, op2, result)
    {
    }
}

public class BitOr : IrInstruction
{
    public BitOr(IRegister result, IOperand op1, IOperand op2) : base(IrOp.BitOr, op1, op2, result)
    {
    }
}

public class RBitOr : IrInstruction
{
    public RBitOr(IRegister result, IOperand op1, IOperand op2) : base(IrOp.RBitOr, op1, op2, result)
    {
    }
}

public class BitXor : IrInstruction
{
    public BitXor(IRegister result, IOperand op1, IOperand op2) : base(IrOp.BitXor, op1, op2, result)
    {
    }
}

public class RBitXor : IrInstruction
{
    public RBitXor(IRegister result, IOperand op1, IOperand op2) : base(IrOp.RBitXor, op1, op2, result)
    {
    }
}

public class Lshift : IrInstruction
{
    public Lshift(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Lshift, op1, op2, result)
    {
    }
}

public class RLshift : IrInstruction
{
    public RLshift(IRegister result, IOperand op1, IOperand op2) : base(IrOp.RLshift, op1, op2, result)
    {
    }
}

public class Rshift : IrInstruction
{
    public Rshift(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Rshift, op1, op2, result)
    {
    }
}

public class RRshift : IrInstruction
{
    public RRshift(IRegister result, IOperand op1, IOperand op2) : base(IrOp.RRshift, op1, op2, result)
    {
    }
}

public class And : IrInstruction
{
    public And(IRegister result, IOperand op1, IOperand op2) : base(IrOp.And, op1, op2, result)
    {
    }
}

// TODO: Might be confused with "random"
public class Rand : IrInstruction
{
    public Rand(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Rand, op1, op2, result)
    {
    }
}

public class Or : IrInstruction
{
    public Or(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Or, op1, op2, result)
    {
    }
}

public class Ror : IrInstruction
{
    public Ror(IRegister result, IOperand op1, IOperand op2) : base(IrOp.Ror, op1, op2, result)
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

public class RNeg : IrInstruction
{
    public RNeg(IRegister result, IOperand op) : base(IrOp.Rneg, op, result)
    {
    }
}

public class Not : IrInstruction
{
    public Not(IRegister result, IOperand op) : base(IrOp.Not, op, result)
    {
    }
}

public class RNot : IrInstruction
{
    public RNot(IRegister result, IOperand op) : base(IrOp.RNot, op, result)
    {
    }
}

public class Invert : IrInstruction
{
    public Invert(IRegister result, IOperand op) : base(IrOp.Invert, op, result)
    {
    }
}

public class RInvert : IrInstruction
{
    public RInvert(IRegister result, IOperand op) : base(IrOp.RInvert, op, result)
    {
    }
}