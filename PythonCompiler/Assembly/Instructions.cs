using PythonCompiler.Codegen;

namespace PythonCompiler.Assembly;

public class Call : Instruction
{
    public Call(string label) : base(AsmOp.Call, new Label(label))
    {
    }

    public Call(Label label) : base(AsmOp.Call, label)
    {
    }
}

public class Push : Instruction
{
    public Push(IRegister operand) : base(AsmOp.Push, operand)
    {
    }

    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }
}

public class Pop : Instruction
{
    public Pop(IRegister operand) : base(AsmOp.Pop, operand)
    {
    }

    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }
}

public class Ret : Instruction
{
    public Ret() : base(AsmOp.Ret)
    {
    }
}

public class Lea : Instruction
{
    public Lea(IRegister op1, StaticData op2) : base(AsmOp.Lea, op1, op2)
    {
    }

    public Lea(IRegister op1, StackSlot op2) : base(AsmOp.Lea, op1, op2)
    {
    }

    public Lea(IRegister op1, IOperand op2) : base(AsmOp.Lea, op1, op2)
    {
    }

    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }
}

public class Neg : Instruction
{
    public Neg(IOperand operand) : base(AsmOp.Neg, operand)
    {
    }

    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Cdq : Instruction
{
    public Cdq() : base(AsmOp.Cdq)
    {
    }
}

// Moves
// Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html

// Memory - Register
// Memory - Immediate
// Register - Memory
// Register - Immediate
// Register - Register
public class Mov : Instruction
{
    public Mov(IOperand op1, IOperand op2) : base(AsmOp.Mov, op1, op2)
    {
    }

    public Mov(IOperand op1, int imm) : this(op1, new ImmOperand<int>(imm))
    {
    }

    public Mov(IOperand op1, ImmOperand<bool> imm) : this(op1, imm.Value ? 1 : 0)
    {
    }

    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Movd : Instruction
{
    public Movd(IOperand op1, IOperand op2) : base(AsmOp.Movd, op1, op2)
    {
    }

    public Movd(IOperand op1, int imm) : base(AsmOp.Movd, op1, imm)
    {
    }

    [Defines]
    [OperandConstraint(Size.Dword)]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    [OperandConstraint(Size.Dword)]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

// XmmRegister - XmmRegister
// XmmRegister - Memory
// Memory - XmmRegister
public class Movss : Instruction
{
    public Movss(IOperand op1, IOperand op2) : base(AsmOp.Movss, op1, op2)
    {
    }

    public Movss(IOperand op1, int imm) : base(AsmOp.Movss, op1, imm)
    {
    }

    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Movsd : Instruction
{
    public Movsd(IOperand op1, IOperand op2) : base(AsmOp.Movsd, op1, op2)
    {
    }

    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

// Convert float to double
// XmmRegister - Memory
// XmmRegister - XmmRegister
public class Cvtss2sd : Instruction
{
    public Cvtss2sd(IOperand op1, IOperand op2) : base(AsmOp.Cvtss2sd, op1, op2)
    {
    }

    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

// Convert double to float
// XmmRegister - Memory
// XmmRegister - XmmRegister
public class Cvtsd2ss : Instruction
{
    public Cvtsd2ss(IOperand op1, IOperand op2) : base(AsmOp.Cvtsd2ss, op1, op2)
    {
    }

    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

// Convert int to float
// XmmRegister - Memory
// XmmRegister - Register
public class Cvtsi2ss : Instruction
{
    public Cvtsi2ss(IOperand op1, IOperand op2) : base(AsmOp.Cvtsi2ss, op1, op2)
    {
    }

    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

// Convert int to double
// XmmRegister - Memory
// XmmRegister - Register
public class Cvtsi2sd : Instruction
{
    public Cvtsi2sd(IOperand op1, IOperand op2) : base(AsmOp.Cvtsi2sd, op1, op2)
    {
    }

    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

// Convert double to int
// Register - Memory
// Register - XmmRegister
public class Cvtsd2si : Instruction
{
    public Cvtsd2si(IOperand op1, IOperand op2) : base(AsmOp.Cvtsd2si, op1, op2)
    {
    }

    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

// Convert float to int with truncation
// Register - Memory
// Register - XmmRegister
public class Cvttss2si : Instruction
{
    public Cvttss2si(IOperand op1, IOperand op2) : base(AsmOp.Cvttss2si, op1, op2)
    {
    }

    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Add : Instruction
{
    public Add(IOperand op1, IOperand op2) : base(AsmOp.Add, op1, op2)
    {
    }

    public Add(IOperand op1, int imm) : base(AsmOp.Add, op1, imm)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Addss : Instruction
{
    public Addss(IOperand op1, IOperand op2) : base(AsmOp.Addss, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Addsd : Instruction
{
    public Addsd(IOperand op1, IOperand op2) : base(AsmOp.Addsd, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Sub : Instruction
{
    public Sub(IOperand op1, IOperand op2) : base(AsmOp.Sub, op1, op2)
    {
    }

    public Sub(IOperand op1, int op2) : base(AsmOp.Sub, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Subss : Instruction
{
    public Subss(IOperand op1, IOperand op2) : base(AsmOp.Subss, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Subsd : Instruction
{
    public Subsd(IOperand op1, IOperand op2) : base(AsmOp.Subsd, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Imul : Instruction
{
    public Imul(IOperand op1, IOperand op2) : base(AsmOp.Imul, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Mulss : Instruction
{
    public Mulss(IOperand op1, IOperand op2) : base(AsmOp.Mulss, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Mulsd : Instruction
{
    public Mulsd(IOperand op1, IOperand op2) : base(AsmOp.Mulsd, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Idiv : Instruction
{
    public Idiv(IOperand op1) : base(AsmOp.Idiv, op1)
    {
    }

    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }
}

public class Divss : Instruction
{
    public Divss(IOperand op1, IOperand op2) : base(AsmOp.Divss, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Divsd : Instruction
{
    public Divsd(IOperand op1, IOperand op2) : base(AsmOp.Divsd, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Cmp : Instruction
{
    public Cmp(IOperand op1, IOperand op2) : base(AsmOp.Cmp, op1, op2)
    {
    }

    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Comiss : Instruction
{
    public Comiss(IOperand op1, IOperand op2) : base(AsmOp.Comiss, op1, op2)
    {
    }

    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Comisd : Instruction
{
    public Comisd(IOperand op1, IOperand op2) : base(AsmOp.Comisd, op1, op2)
    {
    }

    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

public class Jmp : Instruction
{
    public Jmp(Label label) : base(AsmOp.Jmp, label)
    {
    }
}

public class Je : Instruction
{
    public Je(Label label) : base(AsmOp.Je, label)
    {
    }
}

public class Jne : Instruction
{
    public Jne(Label label) : base(AsmOp.Jne, label)
    {
    }
}

public class Jg : Instruction
{
    public Jg(Label label) : base(AsmOp.Jg, label)
    {
    }
}

public class Jge : Instruction
{
    public Jge(Label label) : base(AsmOp.Jge, label)
    {
    }
}

public class Jl : Instruction
{
    public Jl(Label label) : base(AsmOp.Jl, label)
    {
    }
}

public class Jle : Instruction
{
    public Jle(Label label) : base(AsmOp.Jle, label)
    {
    }
}

public class Jbe : Instruction
{
    public Jbe(Label label) : base(AsmOp.Jbe, label)
    {
    }
}

public class Jb : Instruction
{
    public Jb(Label label) : base(AsmOp.Jb, label)
    {
    }
}

public class Ja : Instruction
{
    public Ja(Label label) : base(AsmOp.Ja, label)
    {
    }
}

public class Jae : Instruction
{
    public Jae(Label label) : base(AsmOp.Jae, label)
    {
    }
}

public class Jp : Instruction
{
    public Jp(Label label) : base(AsmOp.Jp, label)
    {
    }
}

public class Jnp : Instruction
{
    public Jnp(Label label) : base(AsmOp.Jnp, label)
    {
    }
}

// https://www.felixcloutier.com/x86/and
public class And : Instruction
{
    public And(IOperand op1, IOperand op2) : base(AsmOp.And, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

// https://www.felixcloutier.com/x86/or
public class Or : Instruction
{
    public Or(IOperand op1, IOperand op2) : base(AsmOp.Or, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

// https://www.felixcloutier.com/x86/xor
public class Xor : Instruction
{
    public Xor(IOperand op1, IOperand op2) : base(AsmOp.Xor, op1, op2)
    {
    }

    public Xor(IOperand op1, int imm) : base(AsmOp.Xor, op1, imm)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

// https://www.felixcloutier.com/x86/pxor
public class Pxor : Instruction
{
    public Pxor(IOperand op1, IOperand op2) : base(AsmOp.Pxor, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

// https://www.felixcloutier.com/x86/xorps
public class Xorps : Instruction
{
    public Xorps(IOperand op1, IOperand op2) : base(AsmOp.Xorps, op1, op2)
    {
    }

    [Defines]
    [Uses]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }

    [Uses]
    public override IOperand? Operand2
    {
        get => base.Operand2!;
        set => base.Operand2 = value;
    }
}

// https://www.felixcloutier.com/x86/not
public class Not : Instruction
{
    public Not(IOperand op1) : base(AsmOp.Not, op1)
    {
    }

    [Uses]
    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }
}

// https://www.felixcloutier.com/x86/sal:sar:shl:shr
public class Sal : Instruction
{
    public Sal(IOperand op1) : base(AsmOp.Sal, op1, Registers.CL)
    {
    }

    [Uses]
    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }
}

// https://www.felixcloutier.com/x86/sal:sar:shl:shr
public class Sar : Instruction
{
    public Sar(IOperand op1) : base(AsmOp.Sar, op1, Registers.CL)
    {
    }

    [Uses]
    [Defines]
    public override IOperand? Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }
}

// https://www.felixcloutier.com/x86/setcc

public class Setcc : Instruction
{
    public Setcc(Condition condition, IOperand operand) : base(Util.GetAsmOpForSetcc(condition), operand)
    {
    }

    // r/m8
    [OperandConstraint(Size.Byte)]
    [Defines]
    public override IOperand Operand1
    {
        get => base.Operand1!;
        set => base.Operand1 = value;
    }
}
