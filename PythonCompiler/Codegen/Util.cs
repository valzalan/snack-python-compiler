using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

public static class Util
{
    public static AsmOp GetMoveOp(PyType type)
    {
        switch (type)
        {
            case PyType.Int:
            case PyType.Boolean:
            case PyType.String:
            case PyType.List:
            case PyType.Unknown:
                return AsmOp.Mov;
            case PyType.Float:
                return AsmOp.Movsd;
            default:
                throw new NotImplementedException();
        }
    }

    public static Instruction CreateInstruction(AsmOp op, IOperand? operand1 = null, IOperand? operand2 = null)
    {
        switch (op)
        {
            case AsmOp.Label:
                return new Instruction(operand1 as Label);
            case AsmOp.Call:
                return new Assembly.Call(operand1 as Label);
            case AsmOp.Push:
                return new Push(operand1 as IRegister);
            case AsmOp.Pop:
                return new Pop(operand1 as IRegister);
            // case AsmOp.Leave:
            //     break;
            case AsmOp.Ret:
                return new Assembly.Ret();
            case AsmOp.Lea:
                return new Lea(operand1 as IRegister, operand2);
            // case AsmOp.Syscall:
            //     break;
            case AsmOp.Neg:
                return new Assembly.Neg(operand1);
            case AsmOp.Cdq:
                return new Cdq();
            case AsmOp.Mov:
                return new Mov(operand1, operand2);
            // case AsmOp.Cmovns:
            //     break;
            case AsmOp.Movss:
                return new Movss(operand1, operand2);
            case AsmOp.Movsd:
                return new Movsd(operand1, operand2);
            // case AsmOp.Fld:
            //     break;
            // case AsmOp.Fstp:
            //     break;
            case AsmOp.Cvtss2sd:
                return new Cvtss2sd(operand1, operand2);
            case AsmOp.Cvtsd2ss:
                return new Cvtsd2ss(operand1, operand2);
            case AsmOp.Cvtsi2ss:
                return new Cvtsi2ss(operand1, operand2);
            case AsmOp.Cvtsi2sd:
                return new Cvtsi2sd(operand1, operand2);
            case AsmOp.Cvtsd2si:
                return new Cvtsd2si(operand1, operand2);
            case AsmOp.Cvttss2si:
                return new Cvttss2si(operand1, operand2);
            case AsmOp.Add:
                return new Assembly.Add(operand1, operand2);
            case AsmOp.Addss:
                return new Addss(operand1, operand2);
            case AsmOp.Addsd:
                return new Addsd(operand1, operand2);
            case AsmOp.Sub:
                return new Assembly.Sub(operand1, operand2);
            case AsmOp.Subss:
                return new Subss(operand1, operand2);
            case AsmOp.Subsd:
                return new Subsd(operand1, operand2);
            case AsmOp.Imul:
                return new Imul(operand1, operand2);
            case AsmOp.Mulss:
                return new Mulss(operand1, operand2);
            case AsmOp.Mulsd:
                return new Mulsd(operand1, operand2);
            case AsmOp.Idiv:
                return new Idiv(operand1);
            case AsmOp.Divss:
                return new Divss(operand1, operand2);
            case AsmOp.Divsd:
                return new Divsd(operand1, operand2);
            // case AsmOp.Fprem:
            //     break;
            case AsmOp.Cmp:
                return new Assembly.Cmp(operand1, operand2);
            case AsmOp.Comiss:
                return new Comiss(operand1, operand2);
            case AsmOp.Comisd:
                return new Comisd(operand1, operand2);
            case AsmOp.Jmp:
                return new Jmp(operand1 as Label);
            case AsmOp.Je:
                return new Jmpcc(Condition.Equal, operand1 as Label);
            case AsmOp.Jne:
                return new Jmpcc(Condition.NotEqual, operand1 as Label);
            case AsmOp.Jg:
                return new Jmpcc(Condition.Greater, operand1 as Label);
            case AsmOp.Jge:
                return new Jmpcc(Condition.GreaterOrEqual, operand1 as Label);
            case AsmOp.Jl:
                return new Jmpcc(Condition.Less, operand1 as Label);
            case AsmOp.Jle:
                return new Jmpcc(Condition.LessOrEqual, operand1 as Label);
            case AsmOp.Jbe:
                return new Jmpcc(Condition.BelowOrEqual, operand1 as Label);
            case AsmOp.Jb:
                return new Jmpcc(Condition.Below, operand1 as Label);
            case AsmOp.Ja:
                return new Jmpcc(Condition.Above, operand1 as Label);
            case AsmOp.Jae:
                return new Jmpcc(Condition.AboveOrEqual, operand1 as Label);
            case AsmOp.Jp:
                return new Jmpcc(Condition.Parity, operand1 as Label);
            case AsmOp.Jnp:
                return new Jmpcc(Condition.NotParity, operand1 as Label);
            case AsmOp.And:
                return new Assembly.And(operand1, operand2);
            case AsmOp.Or:
                return new Assembly.Or(operand1, operand2);
            case AsmOp.Xor:
                return new Xor(operand1, operand2);
            case AsmOp.Pxor:
                return new Pxor(operand1, operand2);
            case AsmOp.Xorps:
                return new Xorps(operand1, operand2);
            case AsmOp.Not:
                return new Assembly.Not(operand1);
            case AsmOp.Sal:
                return new Sal(operand1);
            case AsmOp.Sar:
                return new Sar(operand1);
            case AsmOp.Seta:
                return new Setcc(Condition.Above, operand1);
            case AsmOp.Setae:
                return new Setcc(Condition.AboveOrEqual, operand1);
            case AsmOp.Setb:
                return new Setcc(Condition.Below, operand1);
            case AsmOp.Setbe:
                return new Setcc(Condition.BelowOrEqual, operand1);
            case AsmOp.Setc:
                return new Setcc(Condition.Carry, operand1);
            case AsmOp.Sete:
                return new Setcc(Condition.Equal, operand1);
            case AsmOp.Setg:
                return new Setcc(Condition.Greater, operand1);
            case AsmOp.Setge:
                return new Setcc(Condition.GreaterOrEqual, operand1);
            case AsmOp.Setl:
                return new Setcc(Condition.Less, operand1);
            case AsmOp.Setle:
                return new Setcc(Condition.LessOrEqual, operand1);
            case AsmOp.Setna:
                return new Setcc(Condition.NotAbove, operand1);
            case AsmOp.Setnae:
                return new Setcc(Condition.NotAboveOrEqual, operand1);
            case AsmOp.Setnb:
                return new Setcc(Condition.NotBelow, operand1);
            case AsmOp.Setnbe:
                return new Setcc(Condition.NotBelowOrEqual, operand1);
            case AsmOp.Setnc:
                return new Setcc(Condition.NotCarry, operand1);
            case AsmOp.Setne:
                return new Setcc(Condition.NotEqual, operand1);
            case AsmOp.Setng:
                return new Setcc(Condition.NotGreater, operand1);
            case AsmOp.Setnge:
                return new Setcc(Condition.NotGreaterOrEqual, operand1);
            case AsmOp.Setnl:
                return new Setcc(Condition.NotLess, operand1);
            case AsmOp.Setnle:
                return new Setcc(Condition.NotLessOrEqual, operand1);
            case AsmOp.Setno:
                return new Setcc(Condition.NotOverflow, operand1);
            case AsmOp.Setnp:
                return new Setcc(Condition.NotParity, operand1);
            case AsmOp.Setns:
                return new Setcc(Condition.NotSign, operand1);
            case AsmOp.Setnz:
                return new Setcc(Condition.NotZero, operand1);
            case AsmOp.Seto:
                return new Setcc(Condition.Overflow, operand1);
            case AsmOp.Setp:
                return new Setcc(Condition.Parity, operand1);
            case AsmOp.Setpe:
                return new Setcc(Condition.ParityEven, operand1);
            case AsmOp.Setpo:
                return new Setcc(Condition.ParityOdd, operand1);
            case AsmOp.Sets:
                return new Setcc(Condition.Sign, operand1);
            case AsmOp.Setz:
                return new Setcc(Condition.Zero, operand1);
            default:
                throw new ArgumentOutOfRangeException(nameof(op), op, null);
        }
    }
}