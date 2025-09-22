using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

public class CodeGenerator
{
    public CodeGenerator(Label label, Context? context = null)
    {
        Label = label;
        Context = context ?? new Context();
    }

    public CodeGenerator(string name, Context? context = null)
    {
        Label = new Label(name);
        Context = context ?? new Context();
    }
    
    private Dictionary<string, Register> _registerMap = new();
    private Dictionary<string, MemoryLocation> _memoryMap = new();

    public Label Label;
    public Context Context;
    public List<string> Lines = [];
    // TODO: Might be better later for peepholing and other stuff
    // public List<Instruction> Instructions = [];
    
    public Register GetRealRegister(IrInstruction ir, int pos)
    {
        var vreg = ir.GetRegister(pos);
        return _registerMap[vreg.Name];
    }
    
    public void Emit(Instruction instruction)
    {
        // Instructions.Add(instruction);
        Lines.Add(instruction.ToString());
    }

    public void Emit(Label label)
    {
        Lines.Add($"{label.Name}:\n");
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
                if (operand is NameOperand n && !_memoryMap.ContainsKey(n.Name))
                {
                    var address = Context.AllocateOnStack();
                    _memoryMap.Add(n.Name, address);
                }
            }
        }
    }

    private List<IrInstruction> _irInstructions = [];

    public void ProcessIr(List<IrInstruction> irInstructions)
    {
        _irInstructions = irInstructions;
        _registerMap = RegisterAllocator.Allocate(Context, irInstructions);
        MapNamesToAddresses();
        
        foreach (var instr in _irInstructions)
        {
            Generate(instr);
        }
    }

    public void Generate(IrInstruction ir)
    {
        switch (ir.Op)
        {
            case IrOp.Load:
                GenLoad(ir);
                break;
            case IrOp.Store:
                GenStore(ir);
                break;
            case IrOp.Convert:
                GenConvert(ir);
                break;
            case IrOp.Move:
                GenMove(ir);
                break;
            case IrOp.Call:
                Emit(AsmOp.Call, ir.GetLabel(0));
                break;
            case IrOp.Add:
                GenAdd(ir);
                break;
            case IrOp.Sub:
                GenSub(ir);
                break;
            case IrOp.Mult:
                GenMult(ir);
                break;
            case IrOp.Div:
                GenDiv(ir);
                break;
            case IrOp.Mod:
                GenMod(ir);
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
            case IrOp.And:
                GenAnd(ir);
                break;
            case IrOp.Or:
                GenOr(ir);
                break;
            case IrOp.Compare:
                GenCompare(ir);
                break;
            case IrOp.Jump:
                Emit(AsmOp.Jmp, ir.GetLabel(0));
                break;
            case IrOp.JmpEq:
                Emit(AsmOp.Je, ir.GetLabel(0));
                break;
            case IrOp.JmpNotEq:
                Emit(AsmOp.Jne, ir.GetLabel(0));
                break;
            case IrOp.JmpGreater:
                Emit(AsmOp.Jg, ir.GetLabel(0));
                break;
            case IrOp.JmpGreaterEq:
                Emit(AsmOp.Jge, ir.GetLabel(0));
                break;
            case IrOp.JmpLess:
                Emit(AsmOp.Jl, ir.GetLabel(0));
                break;
            case IrOp.JmpLessEq:
                Emit(AsmOp.Jle, ir.GetLabel(0));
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

    private void GenJump(IrInstruction ir)
    {
        var label = ir.GetLabel(0);

        switch (ir.Op)
        {
            case IrOp.Jump:
            Emit(AsmOp.Jmp, ir.GetLabel(0));
            break;
            case IrOp.JmpEq:
            Emit(AsmOp.Je, ir.GetLabel(0));
            break;
            case IrOp.JmpNotEq:
            Emit(AsmOp.Jne, ir.GetLabel(0));
            break;
            case IrOp.JmpGreater:
            Emit(AsmOp.Jg, ir.GetLabel(0));
            break;
            case IrOp.JmpGreaterEq:
            Emit(AsmOp.Jge, ir.GetLabel(0));
            break;
            case IrOp.JmpLess:
            Emit(AsmOp.Jl, ir.GetLabel(0));
            break;
            case IrOp.JmpLessEq:
            Emit(AsmOp.Jle, ir.GetLabel(0));
            break;
        }
    }
    
    private void GenMove(IrInstruction ir)
    {
        var dst = GetRealRegister(ir, 0);
        var src = GetRealRegister(ir, 1);
        
        if (!dst.IsXmmRegister)
        { 
            Emit(AsmOp.Mov, dst, src);
        }
        else
        {
            Emit(AsmOp.Movss, dst, src);
        }
    }
    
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
            //TODO: Can immediate float value could in IrCompare?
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
        // TODO: Load map pointer and variable name pointer
        // Emit(new Instructions.Mov());
        // if (ir.Type == typeof(UnknownType))
        // {
        //     // Emit(new Instructions.Call(Generator.GetSymbolTypeLabel));
        //     // TODO: Compare and jump based on returned type value?
        // }
        Emit(AsmOp.Mov, destReg, leftReg);
    }
    
    private void GenAnd(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(AsmOp.And, leftReg, rightReg);
        Emit(AsmOp.Mov, destReg, leftReg);
    }

    private void GenRshift(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(AsmOp.Mov, Registers.RCX, rightReg);
        Emit(AsmOp.Sar, leftReg, Registers.CL);
        Emit(AsmOp.Mov, destReg, leftReg);
    }

    private void GenLshift(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(AsmOp.Mov, Registers.RCX, rightReg);
        Emit(AsmOp.Sal, leftReg, Registers.CL);
        Emit(AsmOp.Mov, destReg, leftReg);
    }

    private void GenBitXor(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(AsmOp.Xor, leftReg, rightReg);
        Emit(AsmOp.Mov, destReg, leftReg);
    }

    private void GenBitOr(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(AsmOp.Or, leftReg, rightReg);
        Emit(AsmOp.Mov, destReg, leftReg);
    }

    private void GenBitAnd(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(AsmOp.And, leftReg, rightReg);
        Emit(AsmOp.Mov, destReg, leftReg);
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

            Emit(AsmOp.Movss, tempReg, Generator.SignBitMask32);
            Emit(AsmOp.Xorps, reg, tempReg);
        }
    }

    private void GenConvert(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);

        var leftType = ir.GetType(2);
        var rightType = ir.GetType(3);
        
        if (rightType == PyType.Int && leftType == PyType.Float)
        {
            Emit(AsmOp.Cvtsi2ss, leftReg, rightReg);
        }
        else if (rightType == PyType.Int && leftType == PyType.Double)
        {
            Emit(AsmOp.Cvtsi2sd, leftReg, rightReg);
        }
        else if (rightType == PyType.Float && leftType == PyType.Int)
        {
            Emit(AsmOp.Cvttss2si, leftReg, rightReg);
        }
        else if (rightType == PyType.Float && leftType == PyType.Double)
        {
            Emit(AsmOp.Cvtss2sd, leftReg, rightReg);
        }
        else if (rightType == PyType.Double && leftType == PyType.Int)
        {
            Emit(AsmOp.Cvtsd2si, leftReg, rightReg);
        }
        else if (rightType == PyType.Double && leftType == PyType.Float)
        {
            Emit(AsmOp.Cvtsd2ss, leftReg, rightReg);
        }
        else
        {
            throw new NotImplementedException();
        }
    }

    public void GenAdd(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        if (!leftReg.IsXmmRegister)
        {
            Emit(AsmOp.Add, leftReg, rightReg);
            //TODO: Remove check, remove redundant instrs in later step
            if(!leftReg.Equals(destReg)) Emit(AsmOp.Mov, destReg, leftReg);
        }
        else
        {
            Emit(AsmOp.Addss, leftReg, rightReg);
            //TODO: Remove check, remove redundant instrs in later step
            if(!leftReg.Equals(destReg)) Emit(AsmOp.Movss, destReg, leftReg);
        }
    }
    
    public void GenSub(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        
        if (!leftReg.IsXmmRegister)
        {
            if (ir.IsRegisterAt(1))
            {
                var rightReg = GetRealRegister(ir, 1);
                Emit(AsmOp.Sub, leftReg, rightReg);
                var destReg = GetRealRegister(ir, 2);
                //TODO: Remove check, remove redundant instrs in later step
                if(!leftReg.Equals(destReg)) Emit(AsmOp.Mov, destReg, leftReg);
            }
            else
            {
                Emit(AsmOp.Sub, leftReg, ir.GetIntImm(1));
                var destReg = GetRealRegister(ir, 2);
                //TODO: Remove check, remove redundant instrs in later step
                if(!leftReg.Equals(destReg)) Emit(AsmOp.Mov, destReg, leftReg);
            }
        }
        else
        {
            var rightReg = GetRealRegister(ir, 1);
            var destReg = GetRealRegister(ir, 2);

            Emit(AsmOp.Subss, leftReg, rightReg);
            //TODO: Remove check, remove redundant instrs in later step
            if(!leftReg.Equals(destReg)) Emit(AsmOp.Movss, destReg, leftReg);
        }
    }
    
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
                    var floatName = Generator.AddFloatConstant(imm);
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
                    var strName = Generator.AddStringConstant(imm);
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
                    var floatName = Generator.AddFloatConstant(imm);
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
    
    public void GenExit()
    {
        Emit(AsmOp.Call, Generator.StopRuntimeLabel);
        
        //TODO: This approach seems safer, though check later
        Emit(AsmOp.Mov, Registers.RAX, 0);
        // Emit(new Instructions.Leave());
        Emit(AsmOp.Ret);
        
        // // System call for exit
        // Emit(new Instructions.Mov(Registers.RAX,0x2000001));
        // // Exit code 0
        // Emit(new Instructions.Xor(Registers.RDI, Registers.RDI));
        // // Invoke operating system to exit
        // Emit(new Instructions.SysCall());
    }
}