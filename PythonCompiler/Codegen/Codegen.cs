using PythonCompiler.Assembly;
using PythonCompiler.Ir;
using PythonCompiler.PythonAst;
using Call = PythonCompiler.Ir.Call;
using Convert = PythonCompiler.Ir.Convert;

namespace PythonCompiler.Codegen;

/// <summary>
/// Generates x86-64 instructions from a list of IR instructions.
/// </summary>

//TODO:
// Compilers lower from IR blocks to machine blocks, preserving CFG structure but changing everything else.

public class CodeGenerator
{
    private Dictionary<string, Register> _registerMap = new();
    private Dictionary<string, MemoryLocation> _memoryMap = new();

    public Context Context = new();

    // private MachineBasicBlock _currentBasicBlock;
    // public List<MachineBasicBlock> Blocks = [];
    private List<BasicBlock> _blocks;
    private BasicBlock _currentBlock;
    private int _currentBlockIndex;

    public List<Instruction> Instructions = [];
    
    public void Emit(Instruction instruction)
    {
        Instructions.Add(instruction);
        // _currentBasicBlock.AddInstruction(instruction);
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
        var instr = new Instruction(op, operand1, new ImmOperand<int>(imm));
        Emit(instr);
    }
    
    public void MapNamesToAddresses(List<IrInstruction> irInstructions)
    {
        foreach (var instr in irInstructions)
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

    //TODO: Should be called on function objects?
    // public void SetupStackFrame()
    // {
    //     // On x86-64 system V the stack is aligned to 8 bytes on every function entry.
    //     var alignment = 8;
    //
    //     // Prologue
    //     Instructions.Insert(0, new Instruction(AsmOp.Push, Registers.RBP));
    //     alignment += 8;
    //     Instructions.Insert(1, new Instruction(AsmOp.Mov, Registers.RBP, Registers.RSP));
    //     var offset = Math.Abs(Context.CurrentOffset);
    //     alignment += offset;
    //     // Align to 16 byte boundary
    //     if (alignment % 16 == 8) offset += 8;
    //     Instructions.Insert(2, new Instruction(AsmOp.Sub, Registers.RSP, offset));
    //
    //     // Epilogue
    //     var index = Instructions.Count - 1;
    //     Instructions.Insert(index, new Instruction(AsmOp.Mov, Registers.RSP, Registers.RBP));
    //     // Emit(AsmOp.Mov, Registers.RSP, Registers.RBP);
    //     Instructions.Insert(index + 1, new Instruction(AsmOp.Pop, Registers.RBP));
    //     // Emit(AsmOp.Pop, Registers.RBP);
    //     // TODO: Ret shouldn't be added here?
    //     // Emit(AsmOp.Ret);
    // }

    // public void Lower(ControlFlowGraph cfg)
    // {
    //     foreach (var block in cfg.Blocks)
    //     {
    //         LowerIr(block.Instructions);
    //     }
    // }

    public void Lower(List<BasicBlock> bbs)
    {
        _blocks = bbs;

        //TODO: Block layout?
        //TODO: Simplify bbs?

        for (var i = 0; i < bbs.Count; i++)
        {
            var bb = bbs[i];
            _currentBlockIndex = i;
            Lower(bb);
        }
    }

    public void Lower(BasicBlock bb)
    {
        if (!bb.IsClosed)
        {
            throw new Exception();
        }

        _currentBlock = bb;

        MapNamesToAddresses(bb.Instructions);

        // _currentBasicBlock = new MachineBasicBlock(bb.Name)
        // {
        //     Label = bb.Label
        // };
        // Blocks.Add(_currentBasicBlock);

        if (bb.Label != null)
        {
            Emit(AsmOp.Label, bb.Label);
        }
        foreach (var instr in bb.Instructions)
        {
            Lower(instr);
        }
    }

    // public List<Instruction> GetLinearInstructionList()
    // {
    //     var result = new List<Instruction>();
    //     foreach (var bb in Blocks)
    //     {
    //         if (bb.Label != null)
    //         {
    //             result.Add(new Instruction(AsmOp.Label, bb.Label));
    //         }
    //         result.AddRange(bb.Instructions);
    //     }
    //     return result;
    // }

    // public void LowerIr(List<IrInstruction> irInstructions)
    // {
    //     MapNamesToAddresses(irInstructions);
    //     var allocatedIr = RegisterAllocator.Allocate(Context, irInstructions);
    //
    //     foreach (var instr in irInstructions)
    //     {
    //         Lower(instr);
    //     }
    //
    //     //TODO:
    //     // var allocatedIr = RegisterAllocator.Allocate(Context, irInstructions);
    // }

    public void Lower(IrInstruction ir)
    {
        //TODO: Switch on type later?
        switch (ir.Op)
        {
            case IrOp.Brif:
                GenBrif((Brif) ir);
                break;
            case IrOp.Br:
                GenBr((Br) ir);
                break;
            case IrOp.Move:
                // GenMove(ir);
                break;
            case IrOp.Add:
                GenAdd((Add) ir);
                break;
            case IrOp.Fadd:
                GenFAdd((Fadd) ir);
                break;
            case IrOp.Mult:
                GenMult((Mult) ir);
                break;
            case IrOp.Fmult:
                GenFMult((Fmult) ir);
                break;
            case IrOp.BitAnd:
                GenBitAnd((BitAnd) ir);
                break;
            case IrOp.BitOr:
                GenBitOr((BitOr) ir);
                break;
            case IrOp.BitXor:
                GenBitXor((BitXor) ir);
                break;
            case IrOp.And:
                GenAnd((And) ir);
                break;
            case IrOp.Or:
                GenOr((Or) ir);
                break;
            case IrOp.Load:
                GenLoad(ir);
                break;
            case IrOp.Store:
                GenStore(ir);
                break;
            case IrOp.Convert:
                GenConvert((Convert) ir);
                break;
            case IrOp.Call:
                GenCall((Call) ir);
                break;
            case IrOp.Sub:
                GenSub((Sub) ir);
                break;
            case IrOp.Fsub:
                GenFSub((Fsub) ir);
                break;
            case IrOp.Div:
                GenDiv((Div) ir);
                break;
            case IrOp.Fdiv:
                GenFDiv((Fdiv) ir);
                break;
            case IrOp.Mod:
                GenMod((Mod) ir);
                break;
            case IrOp.Fmod:
                GenFMod((Fmod) ir);
                break;
            case IrOp.Lshift:
                GenLshift((Lshift) ir);
                break;
            case IrOp.Rshift:
                GenRshift((Rshift) ir);
                break;
            case IrOp.Neg:
                GenNeg((Neg) ir);
                break;
            case IrOp.Fneg:
                GenFneg((FNeg) ir);
                break;
            case IrOp.Not:
                GenNot((Not) ir);
                break;
            case IrOp.Invert:
                GenInvert((Invert) ir);
                break;
            case IrOp.Cmp:
                GenCmp((Cmp) ir);
                break;
            case IrOp.Fcmp:
                GenFcmp((Fcmp) ir);
                break;
            case IrOp.Push:
            {
                Emit(AsmOp.Push, ir.Operands[0]);
                break;
            }
            case IrOp.Pop:
            {
                Emit(AsmOp.Pop, ir.Operands[0]);
                break;
            }
            case IrOp.Return:
                GenReturn((Ret) ir);
                break;
            default:
                throw new NotImplementedException();
        }
    }

    private void GenReturn(Ret ret)
    {
        if (!ret.IsVoid)
        {
            var isFloat = ret.Type == PyType.Float;
            var op = isFloat ? AsmOp.Movss : AsmOp.Mov;
            var retReg = Registers.GetRetRegister(isFloat);
            Emit(op, retReg, ret.Value);
        }

        Emit(AsmOp.Ret);
    }

    private void GenCall(Call call)
    {
        for (var i = 0; i < call.Arguments.Count; i++)
        {
            var arg = call.Arguments[i];
            var argReg = Registers.GetArgRegister(i);
            Emit(AsmOp.Mov, argReg, arg);
        }
        Emit(AsmOp.Call, call.Label);
        if (!call.IsVoid)
        {
            Emit(AsmOp.Mov, call.Result, Registers.RAX);
        }
    }

    private void GenBr(Br br)
    {
        var label = br.Block.Label;
        Emit(AsmOp.Jmp, label);
    }

    private void GenBrif(Brif brif)
    {
        var fallThroughBlock = _blocks[_currentBlockIndex + 1];
        var invert = brif.ElseBlock == fallThroughBlock;
        var targetBlock = invert ? brif.ThenBlock : brif.ElseBlock;
        var op = invert ? AsmOp.Je : AsmOp.Jne;
        Emit(AsmOp.Cmp, brif.Value, 1);
        Emit(op, targetBlock.Label);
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
    private void GenCmp(Cmp cmp)
    {
        // Emit a comparison that sets flags
        Emit(AsmOp.Cmp, cmp.Operand1, cmp.Operand2);
        // Materialize a boolean value from those flags
        Emit(new Setcc(cmp.Condition, cmp.Result));
    }

    private void GenFcmp(Fcmp fcmp)
    {
        // Emit a comparison that sets flags
        Emit(AsmOp.Comiss, fcmp.Operand1, fcmp.Operand2);
        // Materialize a boolean value from those flags
        Emit(new Setcc(fcmp.Condition, fcmp.Result));
    }

    private void GenMove(IrInstruction ir)
    {
        //TODO: Not needed anymore?
        var dst = ir.Operands[0] as IRegister;
        IOperand src;
        if(ir.IsRegisterAt(1))
        {
            src = ir.Operands[1];
        }
        else if(ir.TryGetIntImm(1, out var imm))
        {
            //TODO: Redundant?
            src = new ImmOperand<int>(imm);
        }
        else
        {
            throw new NotImplementedException();
        }
        //--------

        var op = IrOp.Move.ToAsmOp(dst is XmmRegister);
        Emit(op, dst, src);
    }
    
    private void GenOr(Or or)
    {
        Emit(AsmOp.Or, or.Operand1, or.Operand2);
        Emit(AsmOp.Mov, or.Result, or.Operand1);
    }
    
    private void GenAnd(And and)
    {
        Emit(AsmOp.And, and.Operand1, and.Operand2);
        Emit(AsmOp.Mov, and.Result, and.Operand1);
    }

    private void GenRshift(Rshift rshift)
    {
        Emit(AsmOp.Mov, Registers.RCX, rshift.Operand2);
        Emit(AsmOp.Sar, rshift.Operand1, Registers.CL);
        Emit(AsmOp.Mov, rshift.Result, rshift.Operand1);
    }

    private void GenLshift(Lshift lshift)
    {
        Emit(AsmOp.Mov, Registers.RCX, lshift.Operand2);
        Emit(AsmOp.Sal, lshift.Operand1, Registers.CL);
        Emit(AsmOp.Mov, lshift.Result, lshift.Operand1);
    }
    
    private void GenBitXor(BitXor bitXor)
    {
        Emit(AsmOp.Xor, bitXor.Operand1, bitXor.Operand2);
        Emit(AsmOp.Mov, bitXor.Result, bitXor.Operand1);
    }

    private void GenBitOr(BitOr bitOr)
    {
        Emit(AsmOp.Or, bitOr.Operand1, bitOr.Operand2);
        Emit(AsmOp.Mov, bitOr.Result, bitOr.Operand1);
    }

    private void GenBitAnd(BitAnd bitAnd)
    {
        Emit(AsmOp.And, bitAnd.Operand1, bitAnd.Operand2);
        Emit(AsmOp.Mov, bitAnd.Result, bitAnd.Operand1);
    }

    private void GenMod(Mod irMod)
    {
        Emit(AsmOp.Mov, Registers.RAX, irMod.Operand1);
        Emit(AsmOp.Cdq);
        Emit(AsmOp.Idiv, irMod.Operand2);
        Emit(AsmOp.Mov, irMod.Result, Registers.RDX);
    }

    private void GenFMod(Fmod irFmod)
    {
        throw new NotImplementedException();
    }

    private void GenInvert(Invert invert)
    {
        Emit(AsmOp.Not, invert.Operand);
        Emit(AsmOp.Mov, invert.Result, invert.Operand);
    }

    private void GenNot(Not not)
    {
        var reg = new VirtualRegister();
        // Mask
        Emit(AsmOp.Mov, reg, 1);
        Emit(AsmOp.Xor, not.Operand, reg);
        Emit(AsmOp.Mov, not.Result, not.Operand);
    }

    private void GenNeg(Neg neg)
    {
        Emit(AsmOp.Neg, neg.Operand);
        Emit(AsmOp.Mov, neg.Result, neg.Operand);
    }

    private void GenFneg(FNeg fneg)
    {
        var reg = new VirtualRegister(true);
        Emit(AsmOp.Movss, reg, AssemblyEmitter.SignBitMask32);
        Emit(AsmOp.Xorps, fneg.Operand, reg);
        Emit(AsmOp.Movss, fneg.Result, fneg.Operand);
    }

    private void GenConvert(Convert convert)
    {
        var op = GetConversionOp(convert.ResultType, convert.OperandType);
        Emit(op, convert.Result, convert.Operand);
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
    
    public void GenAdd(Add irAdd)
    {
        Emit(AsmOp.Add, irAdd.Operand1, irAdd.Operand2);
        Emit(AsmOp.Mov, irAdd.Result, irAdd.Operand1);
    }

    public void GenFAdd(Fadd irFadd)
    {
        Emit(AsmOp.Addss, irFadd.Operand1, irFadd.Operand2);
        Emit(AsmOp.Movss, irFadd.Result, irFadd.Operand1);
    }
    
    public void GenSub(Sub irSub)
    {
        Emit(AsmOp.Sub, irSub.Operand1, irSub.Operand2);
        Emit(AsmOp.Mov, irSub.Result, irSub.Operand1);
    }

    public void GenFSub(Fsub irFsub)
    {
        Emit(AsmOp.Subss, irFsub.Operand1, irFsub.Operand2);
        Emit(AsmOp.Movss, irFsub.Result, irFsub.Operand1);
    }

    public void GenMult(Mult irMult)
    {
        Emit(AsmOp.Imul, irMult.Operand1, irMult.Operand2);
        Emit(AsmOp.Mov, irMult.Result, irMult.Operand1);
    }

    public void GenFMult(Fmult irFmult)
    {
        Emit(AsmOp.Mulss, irFmult.Operand1, irFmult.Operand2);
        Emit(AsmOp.Movss, irFmult.Result, irFmult.Operand1);
    }
    
    public void GenDiv(Div irDiv)
    {
        Emit(AsmOp.Mov, Registers.RAX, irDiv.Operand1);
        Emit(AsmOp.Cdq);
        Emit(AsmOp.Idiv, irDiv.Operand2);
        Emit(AsmOp.Mov, irDiv.Result, Registers.RAX);
    }

    public void GenFDiv(Fdiv irFdiv)
    {
        Emit(AsmOp.Divss, irFdiv.Operand1, irFdiv.Operand2);
        Emit(AsmOp.Movss, irFdiv.Result, irFdiv.Operand1);
    }
    
    public void GenLoad(IrInstruction ir)
    {
        var reg = ir.Operands[0];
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
                    // Emit(AsmOp.Pxor, reg, reg);
                    Emit(AsmOp.Movss, reg, new MemoryLocation(floatName));
                }
                else
                {
                    var name = ir.GetName(1);
                    var address = _memoryMap[name];
                    // Emit(AsmOp.Pxor, reg, reg);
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
                    var reg = ir.Operands[1];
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
                    var reg = ir.Operands[1];
                    Emit(AsmOp.Mov, address, reg);
                }
                break;
            }
            case PyType.Float:
            {
                if (ir.TryGetFloatImm(1, out var imm))
                {
                    var reg = new VirtualRegister(true);
                    var floatName = AssemblyEmitter.AddFloatConstant(imm);
                    //TODO: Is pxor really necessary?
                    // Emit(AsmOp.Pxor, reg, reg);
                    Emit(AsmOp.Movss, reg, new MemoryLocation(floatName));
                    Emit(AsmOp.Movss, address, reg);
                }
                else
                {
                    var reg = ir.Operands[1];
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

    // public void PrintBlocks()
    // {
    //     foreach (var block in Blocks)
    //     {
    //         block.Print();
    //         Console.WriteLine();
    //     }
    // }
}