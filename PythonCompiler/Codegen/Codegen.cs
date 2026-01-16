using PythonCompiler.Assembly;
using PythonCompiler.Ir;
using PythonCompiler.PythonAst;

namespace PythonCompiler.Codegen;

/// <summary>
/// Generates x86-64 instructions from a list of IR instructions.
/// </summary>

public class CodeGenerator
{
    private Dictionary<string, Register> _registerMap = new();
    private Dictionary<string, MemoryLocation> _memoryMap = new();

    public Context Context = new();
    public List<Instruction> Instructions = [];
    
    public Register GetRealRegister(IrInstruction ir, int pos)
    {
        var vreg = ir.GetRegister(pos);
        return _registerMap[vreg.Name];
    }
    
    public void Emit(Instruction instruction)
    {
        Instructions.Add(instruction);
    }

    //TODO: Codegenerator should only be concerned with local labels?
    // global labels are the names of subroutines, which are processed in AssemblyEmitter?
    public void Emit(Label label)
    {
        var instr = new Instruction(AsmOp.Label, label);
        Emit(instr);
    }
    
    public void Emit(AsmOp op)
    {
        var instr = new Instruction(op);
        Emit(instr);
    }

    public void Emit(AsmOp op, IOperand operand)
    {
        var instr = new Instruction(op, operand);
        Emit(instr);
    }

    public void Emit(AsmOp op, IOperand operand1, IOperand operand2)
    {
        var instr = new Instruction(op, operand1, operand2);
        Emit(instr);
    }
    
    public void Emit(AsmOp op, IOperand operand1, int imm)
    {
        var instr = new Instruction(op, operand1, new ImmOperand(imm));
        Emit(instr);
    }
    
    public void MapNamesToAddresses()
    {
        foreach (var instr in _irInstructions)
        {
            foreach (var operand in instr.Operands)
            {
                if (operand is Variable v && !_memoryMap.ContainsKey(v.Name))
                {
                    var address = Context.AllocateOnStack();
                    _memoryMap.Add(v.Name, address);
                }
            }
        }
    }

    public void SetupStackFrame()
    {
        var result = new List<Instruction>();
        // On x86-64 system V the stack is aligned to 8 bytes on every function entry.
        var alignment = 8;

        // Prologue
        result.Add(new Instruction(AsmOp.Push, Registers.RBP));
        alignment += 8;
        result.Add(new Instruction(AsmOp.Mov, Registers.RBP, Registers.RSP));
        var imm = new ImmOperand(Math.Abs(Context.CurrentOffset));
        result.Add(new Instruction(AsmOp.Sub, Registers.RSP, imm));
        alignment += imm.Value;

        for (var i = 0; i < Instructions.Count; i++)
        {
            var instr = Instructions[i];
            if (instr.Op == AsmOp.Push) alignment += 8;
            if (instr.Op == AsmOp.Call && alignment % 16 == 8)
            {
                result.Add(new Instruction(AsmOp.Sub, Registers.RSP, new ImmOperand(8)));
                alignment += 8;
            }
            result.Add(instr);
        }

        // Epilogue
        result.Add(new Instruction(AsmOp.Mov, Registers.RSP, Registers.RBP));
        result.Add(new Instruction(AsmOp.Pop, Registers.RBP));
        result.Add(new Instruction(AsmOp.Ret));

        Instructions = result;
    }

    private List<IrInstruction> _irInstructions = [];

    public void LowerIr(List<IrInstruction> irInstructions)
    {
        _irInstructions = irInstructions;
        _registerMap = RegisterAllocator.Allocate(Context, irInstructions);
        MapNamesToAddresses();
        
        foreach (var instr in _irInstructions)
        {
            Lower(instr);
        }
    }

    public void Lower(IrInstruction ir)
    {
        switch (ir.Op)
        {
            case IrOp.Move:
                GenMove(ir);
                break;
            case IrOp.Add:
                GenAdd(ir);
                break;
            case IrOp.Mult:
                GenMult(ir);
                break;
            case IrOp.BitAnd:
                GenBitAnd(ir);
                break;
            case IrOp.BitOr:
                GenBitOr(ir);
                break;
            case IrOp.BitXor:
                GenBitXor(ir);
                break;
            case IrOp.And:
                GenAnd(ir);
                break;
            case IrOp.Or:
                GenOr(ir);
                break;
            case IrOp.Load:
                GenLoad(ir);
                break;
            case IrOp.Store:
                GenStore(ir);
                break;
            case IrOp.Convert:
                GenConvert(ir);
                break;
            case IrOp.Call:
                //TODO: Add volatile register saving here? What about basic blocks. Im so confused.
                // Have to check which registers are LIVE here & save the volatile ones.
                Emit(AsmOp.Call, ir.GetLabel(0));
                break;
            case IrOp.Sub:
                GenSub(ir);
                break;
            case IrOp.Div:
                GenDiv(ir);
                break;
            case IrOp.Mod:
                GenMod(ir);
                break;
            case IrOp.LShift:
                GenLshift(ir);
                break;
            case IrOp.RShift:
                GenRshift(ir);
                break;
            case IrOp.Neg:
                GenNeg(ir);
                break;
            case IrOp.Not:
                GenNot(ir);
                break;
            case IrOp.Invert:
                GenInvert(ir);
                break;
            case IrOp.Compare:
                GenCompare(ir);
                break;
            case IrOp.Jump:
            case IrOp.JmpEq:
            case IrOp.JmpNotEq:
            case IrOp.JmpGreater:
            case IrOp.JmpAbove:
            case IrOp.JmpGreaterEq:
            case IrOp.JmpAboveEq:
            case IrOp.JmpLess:
            case IrOp.JmpBelow:
            case IrOp.JmpLessEq:
            case IrOp.JmpBelowEq:
                Emit(ir.Op.ToAsmOp(), ir.GetLabel(0));
                break;
            case IrOp.Label:
                Emit(ir.GetLabel(0));
                break;
            case IrOp.Push:
            {
                var reg = GetRealRegister(ir, 0);
                Emit(AsmOp.Push, reg);
                break;
            }
            case IrOp.Pop:
            {
                var reg = GetRealRegister(ir, 0);
                Emit(AsmOp.Pop, reg);
                break;
            }
            case IrOp.Return:
                Emit(AsmOp.Ret);
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    private void GenMove(IrInstruction ir)
    {
        var dst = GetRealRegister(ir, 0);
        IOperand src;
        if(ir.IsRegisterAt(1))
        {
            src = GetRealRegister(ir, 1);
        }
        else if(ir.TryGetIntImm(1, out var imm))
        {
            src = new ImmOperand(imm);
        }
        else
        {
            throw new NotImplementedException();
        }

        var op = IrOp.Move.ToAsmOp(dst.IsXmmRegister);
        Emit(op, dst, src);
    }
    
    //TODO: Floating point == and != is done in 2 steps in gcc, with ucomiss and parity jumps.
    // Investigate why. It is currently working fine (simple examples) with comiss and je, jne
    // Example:
    // movss   xmm0, DWORD PTR [rbp-16]
    // ucomiss xmm0, DWORD PTR [rbp-12]
    // jp      .L8
    // movss   xmm0, DWORD PTR [rbp-16]
    // ucomiss xmm0, DWORD PTR [rbp-12]
    // je      .L4
    private void GenCompare(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        
        if (!leftReg.IsXmmRegister)
        {
            if(ir.IsRegisterAt(1))
            {
                var rightReg = GetRealRegister(ir, 1);
                Emit(AsmOp.Cmp, leftReg, rightReg);
            }
            else if(ir.TryGetIntImm(1, out var imm))
            {
                Emit(AsmOp.Cmp, leftReg, imm);
            }
            else
            {
                throw new NotImplementedException();
            }
        }
        else
        {
            //TODO: Can immediate float value be in IrCompare?
            var rightReg = GetRealRegister(ir, 1);
            Emit(AsmOp.Comiss, leftReg, rightReg);
        }
    }
    
    private void GenOr(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(AsmOp.Or, leftReg, rightReg);
       
        if(!leftReg.Equals(destReg)) Emit(AsmOp.Mov, destReg, leftReg);
    }
    
    private void GenAnd(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(AsmOp.And, leftReg, rightReg);
        if(!leftReg.Equals(destReg)) Emit(AsmOp.Mov, destReg, leftReg);
    }

    private void GenRshift(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(AsmOp.Mov, Registers.RCX, rightReg);
        Emit(AsmOp.Sar, leftReg, Registers.CL);
        if(!leftReg.Equals(destReg)) Emit(AsmOp.Mov, destReg, leftReg);
    }

    private void GenLshift(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(AsmOp.Mov, Registers.RCX, rightReg);
        Emit(AsmOp.Sal, leftReg, Registers.CL);
        if(!leftReg.Equals(destReg)) Emit(AsmOp.Mov, destReg, leftReg);
    }
    
    private void GenBitXor(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(AsmOp.Xor, leftReg, rightReg);
        if(!leftReg.Equals(destReg)) Emit(AsmOp.Mov, destReg, leftReg);
    }

    private void GenBitOr(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(AsmOp.Or, leftReg, rightReg);
        if(!leftReg.Equals(destReg)) Emit(AsmOp.Mov, destReg, leftReg);
    }

    private void GenBitAnd(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(AsmOp.And, leftReg, rightReg);
        if(!leftReg.Equals(destReg)) Emit(AsmOp.Mov, destReg, leftReg);
    }

    private void GenMod(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);

        if (!leftReg.IsXmmRegister)
        {
            Emit(AsmOp.Mov, Registers.RAX, leftReg);
            Emit(AsmOp.Cdq);
            Emit(AsmOp.Idiv, rightReg);
            Emit(AsmOp.Mov, destReg, Registers.RDX);
        }
        else
        {
            //TODO: Float mod
            // var argReg1 = Registers.GetArgRegister(0, true);
            // var argReg2 = Registers.GetArgRegister(1, true);
            // Emit(new Instructions.Movss(argReg1, leftReg));
            // Emit(new Instructions.Movss(argReg2, rightReg));
            // Emit(new Instructions.Call("fmod"));
            // Emit(new Instructions.Movss(destReg, argReg1));
        }
    }

    private void GenInvert(IrInstruction ir)
    {
        var reg = GetRealRegister(ir, 0);
        Emit(AsmOp.Not, reg);
    }

    private void GenNot(IrInstruction ir)
    {
        var reg = GetRealRegister(ir, 0);
        var tempReg = GetRealRegister(ir, 1);

        // Mask
        Emit(AsmOp.Mov, tempReg, 1);
        Emit(AsmOp.Xor, reg, tempReg);
    }

    private void GenNeg(IrInstruction ir)
    {
        var reg = GetRealRegister(ir, 0);
        
        if (!reg.IsXmmRegister)
        {
            Emit(AsmOp.Neg, reg);
        }
        else
        {
            var tempReg = GetRealRegister(ir, 1);
            Emit(AsmOp.Movss, tempReg, AssemblyEmitter.SignBitMask32);
            Emit(AsmOp.Xorps, reg, tempReg);
        }
    }

    private void GenConvert(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);

        var toType = ir.GetType(2);
        var fromType = ir.GetType(3);

        var op = GetConversionOp(toType, fromType);
        Emit(op, leftReg, rightReg);
    }

    private AsmOp GetConversionOp(PyType toType, PyType fromType)
    {
        if (fromType == PyType.Int && toType == PyType.Float) return AsmOp.Cvtsi2ss;
        if (fromType == PyType.Int && toType == PyType.Double) return AsmOp.Cvtsi2sd;
        if (fromType == PyType.Float && toType == PyType.Int) return AsmOp.Cvttss2si;
        if (fromType == PyType.Float && toType == PyType.Double) return AsmOp.Cvtss2sd;
        if (fromType == PyType.Double && toType == PyType.Int) return AsmOp.Cvtsd2si;
        if (fromType == PyType.Double && toType == PyType.Float) return AsmOp.Cvtsd2ss;
        throw new NotImplementedException();
    }
    
    public void GenAdd(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);

        var op = IrOp.Add.ToAsmOp(leftReg.IsXmmRegister);
        
        if (ir.IsRegisterAt(1))
        {
            var rightReg = GetRealRegister(ir, 1);
            Emit(op, leftReg, rightReg);
        }
        else
        {
            Emit(op, leftReg, ir.GetIntImm(1));
        }
        
        var destReg = GetRealRegister(ir, 2);
        var movOp = IrOp.Move.ToAsmOp(destReg.IsXmmRegister);
        if(!leftReg.Equals(destReg)) Emit(movOp, destReg, leftReg);
    }
    
    public void GenSub(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);

        var op = IrOp.Sub.ToAsmOp(leftReg.IsXmmRegister);
        
        if (ir.IsRegisterAt(1))
        {
            var rightReg = GetRealRegister(ir, 1);
            Emit(op, leftReg, rightReg);
        }
        else
        {
            Emit(op, leftReg, ir.GetIntImm(1));
        }
        
        var destReg = GetRealRegister(ir, 2);
        var movOp = IrOp.Move.ToAsmOp(destReg.IsXmmRegister);
        if(!leftReg.Equals(destReg)) Emit(movOp, destReg, leftReg);
    }
    
    //TODO: Immediate 2. operand?
    public void GenMult(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        if (!leftReg.IsXmmRegister)
        {
            Emit(AsmOp.Imul, leftReg, rightReg);
            if(!leftReg.Equals(destReg)) Emit(AsmOp.Mov, destReg, leftReg);
        }
        else
        {
            Emit(AsmOp.Mulss, leftReg, rightReg);
            if(!leftReg.Equals(destReg)) Emit(AsmOp.Movss, destReg, leftReg);
        }
    }
    
    public void GenDiv(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        if (!leftReg.IsXmmRegister)
        {
            Emit(AsmOp.Mov, Registers.RAX, leftReg);
            Emit(AsmOp.Cdq);
            Emit(AsmOp.Idiv, rightReg);
            Emit(AsmOp.Mov, destReg, Registers.RAX);
        }
        else
        {
            Emit(AsmOp.Divss, leftReg, rightReg);
            if(!leftReg.Equals(destReg)) Emit(AsmOp.Movss, destReg, leftReg);
        }
    }
    
    public void GenLoad(IrInstruction ir)
    {
        var reg = GetRealRegister(ir, 0);
        var type = ir.GetType(2);

        switch (type)
        {
            case PyType.Int:
            {
                if(ir.TryGetIntImm(1, out var imm))
                {
                    Emit(AsmOp.Mov, reg, imm);
                }
                else
                {
                    var name = ir.GetName(1);
                    var address = _memoryMap[name];
                    Emit(AsmOp.Mov, reg, address);
                }
                break;
            }
            case PyType.Float:
            {
                if (ir.TryGetFloatImm(1, out var imm))
                {
                    var floatName = AssemblyEmitter.AddFloatConstant(imm);
                    Emit(AsmOp.Pxor, reg, reg);
                    Emit(AsmOp.Movss, reg, new MemoryLocation(floatName));
                }
                else
                {
                    var name = ir.GetName(1);
                    var address = _memoryMap[name];
                    Emit(AsmOp.Pxor, reg, reg);
                    Emit(AsmOp.Movss, reg, address);
                }
                break;
            }
            case PyType.String:
            {
                if (ir.TryGetStringImm(1, out var imm))
                {
                    var strName = AssemblyEmitter.AddStringConstant(imm);
                    var strAddr = new MemoryLocation(strName);
                    Emit(AsmOp.Lea, reg, strAddr);
                }
                else
                {
                    throw new NotImplementedException();
                }
                break;
            }
            case PyType.Boolean:
            {
                if (ir.TryGetBoolImm(1, out var imm))
                {
                    Emit(AsmOp.Mov, reg, imm ? 1 : 0);
                }
                else
                {
                    var name = ir.GetName(1);
                    var address = _memoryMap[name];
                    Emit(AsmOp.Mov, reg, address);
                }
                break;
            }
            default:
                throw new NotImplementedException();
        }
    }

    public void GenStore(IrInstruction ir)
    {
        var name = ir.GetName(0);
        var address = _memoryMap[name];
        var type = ir.GetType(2);

        switch (type)
        {
            case PyType.Int:
            {
                if (ir.TryGetIntImm(1, out var imm))
                {
                    Emit(AsmOp.Mov, address, imm);
                }
                else
                {
                    var reg = GetRealRegister(ir, 1);
                    Emit(AsmOp.Mov, address, reg);
                }
                break;
            }
            case PyType.Boolean:
            {
                if (ir.TryGetBoolImm(1, out var imm))
                {
                    Emit(AsmOp.Mov, address, imm ? 1 : 0);
                }
                else
                {
                    var reg = GetRealRegister(ir, 1);
                    Emit(AsmOp.Mov, address, reg);
                }
                break;
            }
            case PyType.Float:
            {
                if (ir.TryGetFloatImm(1, out var imm))
                {
                    var reg = GetRealRegister(ir, 3);
                    var floatName = AssemblyEmitter.AddFloatConstant(imm);
                    //TODO: Is pxor really necessary?
                    Emit(AsmOp.Pxor, reg, reg);
                    Emit(AsmOp.Movss, reg, new MemoryLocation(floatName));
                    Emit(AsmOp.Movss, address, reg);
                }
                else
                {
                    var reg = GetRealRegister(ir, 1);
                    Emit(AsmOp.Movss, address, reg);
                }
                break;
            }
            // case ValueType.String:
            //     //TODO:??
            //     break;
            // case ValueType.List:
            //     //TODO:??
            //     break;
            default:
                throw new NotImplementedException();
        }
    }
}