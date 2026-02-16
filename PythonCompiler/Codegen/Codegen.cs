using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

/// <summary>
/// Generates x86-64 instructions from a list of IR instructions.
/// </summary>

public class CodeGenerator
{
    private Dictionary<string, MemoryLocation> _memoryMap = new();

    public Context Context = new();

    private MachineBasicBlock _currentMachineBlock;
    private Dictionary<int, MachineBasicBlock> _machineBlocks = new();

    private List<BasicBlock> _irBlocks = [];
    private Dictionary<int, BasicBlock> _irBlockDict = new();
    private BasicBlock _currentIrBlock;
    private int _currentBlockIndex;

    private IrControlFlowGraph _irCfg;
    private MachineControlFlowGraph _machineCfg;

    public MachineControlFlowGraph GetMachineCfg()
    {
        return _machineCfg;
    }
    
    public void Emit(Instruction instruction)
    {
        // Instructions.Add(instruction);
        _currentMachineBlock.Emit(instruction);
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
            foreach (var variable in instr.GetVariableOperands())
            {
                if (!_memoryMap.ContainsKey(variable.Name))
                {
                    var address = Context.AllocateOnStack();
                    _memoryMap.Add(variable.Name, address);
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

    public void Lower(IrFunction function)
    {
        _irCfg = function.Cfg;
        var blocks = _irCfg.LayoutBlocks();
        _irBlocks.AddRange(blocks);

        foreach (var bb in blocks)
        {
            MapNamesToAddresses(bb.Instructions);
        }

        for (var i = 0; i < _irBlocks.Count; i++)
        {
            var bb = _irBlocks[i];
            _irBlockDict.Add(bb.Id, bb);
            _currentBlockIndex = i;
            Lower(bb);
        }

        var entryMBB = _machineBlocks[_irCfg.Entry.Id];
        _machineCfg = new MachineControlFlowGraph(entryMBB);

        foreach (var pair in _machineBlocks)
        {
            var bb = _irBlockDict[pair.Key];
            foreach (var successor in bb.Successors)
            {
                var mbb = _machineBlocks[successor.Id];
                pair.Value.AddSuccessor(mbb);
            }

            foreach (var predecessor in bb.Predecessors)
            {
                var mbb = _machineBlocks[predecessor.Id];
                pair.Value.AddPredecessor(mbb);
            }

            _machineCfg.AddBlock(pair.Value);
        }
    }

    public void Lower(BasicBlock bb)
    {
        if (!bb.IsClosed)
        {
            throw new Exception();
        }

        var mbb = new MachineBasicBlock(bb.Id, bb.Label)
        {
            Defs = bb.Defs,
            Uses = bb.Uses
        };

        _machineBlocks.Add(bb.Id, mbb);
        _currentMachineBlock = mbb;

        _currentIrBlock = bb;

        foreach (var instr in bb.Instructions)
        {
            Lower(instr);
        }
    }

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
            case IrOp.Add:
                GenAdd((Ir.Add) ir);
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
                GenAnd((Ir.And) ir);
                break;
            case IrOp.Or:
                GenOr((Ir.Or) ir);
                break;
            case IrOp.Load:
                GenLoad((Ir.Load) ir);
                break;
            case IrOp.Store:
                GenStore((Ir.Store) ir);
                break;
            case IrOp.Convert:
                GenConvert((Ir.Convert) ir);
                break;
            case IrOp.Call:
                GenCall((Ir.Call) ir);
                break;
            case IrOp.Sub:
                GenSub((Ir.Sub) ir);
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
                GenNeg((Ir.Neg) ir);
                break;
            case IrOp.Fneg:
                GenFneg((FNeg) ir);
                break;
            case IrOp.Not:
                GenNot((Ir.Not) ir);
                break;
            case IrOp.Invert:
                GenInvert((Invert) ir);
                break;
            case IrOp.Cmp:
                GenCmp((Ir.Cmp) ir);
                break;
            case IrOp.Fcmp:
                GenFcmp((Fcmp) ir);
                break;
            case IrOp.Return:
                GenReturn((Ir.Ret) ir);
                break;
            default:
                throw new NotImplementedException();
        }
    }

    private void GenReturn(Ir.Ret ret)
    {
        if (!ret.IsVoid)
        {
            if (ret.Type == PyType.Float)
            {
                Emit(new Movss(Registers.Xmm0, ret.Operand1));
            }
            else
            {
                Emit(new Mov(Registers.RAX, ret.Operand1));
            }
        }

        // Emit(AsmOp.Ret);
        Emit(new Assembly.Ret());
    }

    private void GenCall(Ir.Call call)
    {
        for (var i = 0; i < call.Arguments.Count; i++)
        {
            var arg = call.Arguments[i];
            var type = call.ArgumentTypes[i];
            var isFloat = type == PyType.Float || type == PyType.Double;
            var argReg = Registers.GetArgRegister(i, isFloat);
            var movOp = isFloat ? AsmOp.Movss : AsmOp.Mov;
            Emit(movOp, argReg, arg);
        }
        Emit(AsmOp.Call, call.Label);
        if (!call.IsVoid)
        {
            var isFloat = call.ResultType == PyType.Float || call.ResultType == PyType.Double;
            var retReg = Registers.GetRetRegister(isFloat);
            var movOp = isFloat ? AsmOp.Movss : AsmOp.Mov;
            Emit(movOp, call.Result, retReg);
        }
    }

    private void GenBr(Br br)
    {
        var label = br.Block.Label;
        Emit(AsmOp.Jmp, label);
    }

    private void GenBrif(Brif brif)
    {
        var fallThroughBlock = _irBlocks[_currentBlockIndex + 1];
        var invert = brif.FalseBlock == fallThroughBlock;
        var targetBlock = invert ? brif.TrueBlock : brif.FalseBlock;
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
    private void GenCmp(Ir.Cmp irCmp)
    {
        // Emit a comparison that sets flags
        Emit(new Assembly.Cmp(irCmp.Operand1, irCmp.Operand2));
        // Emit(AsmOp.Cmp, irCmp.Operand1, irCmp.Operand2);
        // Materialize a boolean value from those flags
        Emit(new Setcc(irCmp.Condition, irCmp.Result));
    }

    private void GenFcmp(Fcmp fcmp)
    {
        // Emit a comparison that sets flags
        // Emit(AsmOp.Comiss, fcmp.Operand1, fcmp.Operand2);
        Emit(new Comiss(fcmp.Operand1, fcmp.Operand2));
        // Materialize a boolean value from those flags
        Emit(new Setcc(fcmp.Condition, fcmp.Result));
    }
    
    private void GenOr(Ir.Or or)
    {
        // Emit(AsmOp.Or, or.Operand1, or.Operand2);
        Emit(new Assembly.Or(or.Operand1, or.Operand2));
        // Emit(AsmOp.Mov, or.Result, or.Operand1);
        Emit(new Mov(or.Result, or.Operand1));
    }
    
    private void GenAnd(Ir.And and)
    {
        // Emit(AsmOp.And, and.Operand1, and.Operand2);
        Emit(new Assembly.And(and.Operand1, and.Operand2));
        // Emit(AsmOp.Mov, and.Result, and.Operand1);
        Emit(new Mov(and.Result, and.Operand1));
    }

    private void GenRshift(Rshift rshift)
    {
        // Emit(AsmOp.Mov, Registers.RCX, rshift.Operand2);
        Emit(new Mov(Registers.RCX, rshift.Operand2));
        // Emit(AsmOp.Sar, rshift.Operand1, Registers.CL);
        Emit(new Sar(rshift.Operand1));
        // Emit(AsmOp.Mov, rshift.Result, rshift.Operand1);
        Emit(new Mov(rshift.Result, rshift.Operand1));
    }

    private void GenLshift(Lshift lshift)
    {
        // Emit(AsmOp.Mov, Registers.RCX, lshift.Operand2);
        Emit(new Mov(Registers.RCX, lshift.Operand2));
        // Emit(AsmOp.Sal, lshift.Operand1, Registers.CL);
        Emit(new Sal(lshift.Operand1));
        // Emit(AsmOp.Mov, lshift.Result, lshift.Operand1);
        Emit(new Mov(lshift.Result, lshift.Operand1));
    }
    
    private void GenBitXor(BitXor bitXor)
    {
        // Emit(AsmOp.Xor, bitXor.Operand1, bitXor.Operand2);
        Emit(new Xor(bitXor.Operand1, bitXor.Operand2));
        // Emit(AsmOp.Mov, bitXor.Result, bitXor.Operand1);
        Emit(new Mov(bitXor.Result, bitXor.Operand1));
    }

    private void GenBitOr(BitOr bitOr)
    {
        // Emit(AsmOp.Or, bitOr.Operand1, bitOr.Operand2);
        Emit(new Assembly.Or(bitOr.Operand1, bitOr.Operand2));
        // Emit(AsmOp.Mov, bitOr.Result, bitOr.Operand1);
        Emit(new Mov(bitOr.Result, bitOr.Operand1));
    }

    private void GenBitAnd(BitAnd bitAnd)
    {
        // Emit(AsmOp.And, bitAnd.Operand1, bitAnd.Operand2);
        Emit(new Assembly.And(bitAnd.Operand1, bitAnd.Operand2));
        // Emit(AsmOp.Mov, bitAnd.Result, bitAnd.Operand1);
        Emit(new Mov(bitAnd.Result, bitAnd.Operand1));
    }

    private void GenMod(Mod irMod)
    {
        // Emit(AsmOp.Mov, Registers.RAX, irMod.Operand1);
        Emit(new Mov(Registers.RAX, irMod.Operand1));
        // Emit(AsmOp.Cdq);
        Emit(new Cdq());
        // Emit(AsmOp.Idiv, irMod.Operand2);
        Emit(new Idiv(irMod.Operand2));
        // Emit(AsmOp.Mov, irMod.Result, Registers.RDX);
        Emit(new Mov(irMod.Result, Registers.RDX));
    }

    private void GenFMod(Fmod irFmod)
    {
        throw new NotImplementedException();
    }

    private void GenInvert(Invert invert)
    {
        // Emit(AsmOp.Not, invert.Operand1);
        Emit(new Assembly.Not(invert.Operand1));
        // Emit(AsmOp.Mov, invert.Result, invert.Operand1);
        Emit(new Mov(invert.Result, invert.Operand1));
    }

    private void GenNot(Ir.Not not)
    {
        var reg = new VirtualRegister();
        // Mask
        // Emit(AsmOp.Mov, reg, 1);
        Emit(new Mov(reg, 1));
        // Emit(AsmOp.Xor, not.Operand1, reg);
        Emit(new Xor(not.Operand1, reg));
        // Emit(AsmOp.Mov, not.Result, not.Operand1);
        Emit(new Mov(not.Result, not.Operand1));
    }

    private void GenNeg(Ir.Neg neg)
    {
        // Emit(AsmOp.Neg, neg.Operand1);
        Emit(new Assembly.Neg(neg.Operand1));
        // Emit(AsmOp.Mov, neg.Result, neg.Operand1);
        Emit(new Mov(neg.Result, neg.Operand1));
    }

    private void GenFneg(FNeg fneg)
    {
        var reg = new VirtualRegister(true);
        // Emit(AsmOp.Movss, reg, AssemblyEmitter.SignBitMask32);
        Emit(new Movss(reg, AssemblyEmitter.SignBitMask32));
        // Emit(AsmOp.Xorps, fneg.Operand1, reg);
        Emit(new Xorps(fneg.Operand1, reg));
        // Emit(AsmOp.Movss, fneg.Result, fneg.Operand1);
        Emit(new Movss(fneg.Result, fneg.Operand1));
    }

    private void GenConvert(Ir.Convert convert)
    {
        var op = GetConversionOp(convert.ResultType, convert.OperandType);
        //TODO?::
        Emit(op, convert.Result, convert.Operand1);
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
    
    public void GenAdd(Ir.Add irAdd)
    {
        // Emit(AsmOp.Add, irAdd.Operand1, irAdd.Operand2);
        Emit(new Assembly.Add(irAdd.Operand1, irAdd.Operand2));
        // Emit(AsmOp.Mov, irAdd.Result, irAdd.Operand1);
        Emit(new Mov(irAdd.Result, irAdd.Operand1));
    }

    public void GenFAdd(Fadd irFadd)
    {
        // Emit(AsmOp.Addss, irFadd.Operand1, irFadd.Operand2);
        Emit(new Addss(irFadd.Operand1, irFadd.Operand2));
        // Emit(AsmOp.Movss, irFadd.Result, irFadd.Operand1);
        Emit(new Movss(irFadd.Result, irFadd.Operand1));
    }
    
    public void GenSub(Ir.Sub irSub)
    {
        // Emit(AsmOp.Sub, irSub.Operand1, irSub.Operand2);
        Emit(new Assembly.Sub(irSub.Operand1, irSub.Operand2));
        // Emit(AsmOp.Mov, irSub.Result, irSub.Operand1);
        Emit(new Mov(irSub.Result, irSub.Operand1));
    }

    public void GenFSub(Fsub irFsub)
    {
        // Emit(AsmOp.Subss, irFsub.Operand1, irFsub.Operand2);
        Emit(new Subss(irFsub.Operand1, irFsub.Operand2));
        // Emit(AsmOp.Movss, irFsub.Result, irFsub.Operand1);
        Emit(new Movss(irFsub.Result, irFsub.Operand1));
    }

    public void GenMult(Mult irMult)
    {
        // Emit(AsmOp.Imul, irMult.Operand1, irMult.Operand2);
        Emit(new Imul(irMult.Operand1, irMult.Operand2));
        // Emit(AsmOp.Mov, irMult.Result, irMult.Operand1);
        Emit(new Mov(irMult.Result, irMult.Operand1));
    }

    public void GenFMult(Fmult irFmult)
    {
        // Emit(AsmOp.Mulss, irFmult.Operand1, irFmult.Operand2);
        Emit(new Mulss(irFmult.Operand1, irFmult.Operand2));
        // Emit(AsmOp.Movss, irFmult.Result, irFmult.Operand1);
        Emit(new Movss(irFmult.Result, irFmult.Operand1));
    }
    
    public void GenDiv(Div irDiv)
    {
        // Emit(AsmOp.Mov, Registers.RAX, irDiv.Operand1);
        Emit(new Mov(Registers.RAX, irDiv.Operand1));
        // Emit(AsmOp.Cdq);
        Emit(new Cdq());
        // Emit(AsmOp.Idiv, irDiv.Operand2);
        Emit(new Idiv(irDiv.Operand2));
        // Emit(AsmOp.Mov, irDiv.Result, Registers.RAX);
        Emit(new Mov(irDiv.Result, Registers.RAX));
    }

    public void GenFDiv(Fdiv irFdiv)
    {
        // Emit(AsmOp.Divss, irFdiv.Operand1, irFdiv.Operand2);
        Emit(new Divss(irFdiv.Operand1, irFdiv.Operand2));
        // Emit(AsmOp.Movss, irFdiv.Result, irFdiv.Operand1);
        Emit(new Movss(irFdiv.Result, irFdiv.Operand1));
    }
    
    public void GenLoad(Ir.Load load)
    {
        var reg = load.Result;

        switch (load.Type)
        {
            case PyType.Int:
            {
                if(load.Operand1 is ImmOperand<int> imm)
                {
                    // Emit(AsmOp.Mov, reg, imm.Value);
                    Emit(new Mov(reg, imm.Value));
                }
                else
                {
                    var variable = load.Operand1 as Variable;
                    var address = _memoryMap[variable.Name];
                    // Emit(AsmOp.Mov, reg, address);
                    Emit(new Mov(reg, address));
                }
                break;
            }
            case PyType.Float:
            {
                if(load.Operand1 is ImmOperand<float> imm)
                {
                    var floatName = AssemblyEmitter.AddFloatConstant(imm.Value);
                    // Emit(AsmOp.Pxor, reg, reg);
                    // Emit(AsmOp.Movss, reg, new MemoryLocation(floatName));
                    Emit(new Movss( reg, new MemoryLocation(floatName)));
                }
                else
                {
                    var variable = load.Operand1 as Variable;
                    var address = _memoryMap[variable.Name];
                    // Emit(AsmOp.Pxor, reg, reg);
                    // Emit(AsmOp.Movss, reg, address);
                    Emit(new Movss(reg, address));
                }
                break;
            }
            case PyType.String:
            {
                if(load.Operand1 is ImmOperand<string> imm)
                {
                    var strName = AssemblyEmitter.AddStringConstant(imm.Value);
                    var strAddr = new MemoryLocation(strName);
                    // Emit(AsmOp.Lea, reg, strAddr);
                    Emit(new Lea(reg, strAddr));
                }
                else
                {
                    throw new NotImplementedException();
                }
                break;
            }
            case PyType.Boolean:
            {
                if(load.Operand1 is ImmOperand<bool> imm)
                {
                    // Emit(AsmOp.Mov, reg, imm.Value ? 1 : 0);
                    Emit(new Mov(reg, imm.Value ? 1 : 0));
                }
                else
                {
                    var variable = load.Operand1 as Variable;
                    var address = _memoryMap[variable.Name];
                    // Emit(AsmOp.Mov, reg, address);
                    Emit(new Mov(reg, address));
                }
                break;
            }
            default:
                throw new NotImplementedException();
        }
    }

    //TODO: Simplify: immOperands can be used in Instruction class now.
    public void GenStore(Ir.Store store)
    {
        var address = _memoryMap[store.Variable.Name];

        switch (store.Type)
        {
            case PyType.Int:
            {
                if(store.Operand1 is ImmOperand<int> imm)
                {
                    // Emit(AsmOp.Mov, address, imm);
                    Emit(new Mov(address, imm));
                }
                else
                {
                    // Emit(AsmOp.Mov, address, store.Operand1);
                    Emit(new Mov(address, store.Operand1));
                }
                break;
            }
            case PyType.Boolean:
            {
                if(store.Operand1 is ImmOperand<bool> imm)
                {
                    // Emit(AsmOp.Mov, address, imm.Value ? 1 : 0);
                    Emit(new Mov(address, imm.Value ? 1 : 0));
                }
                else
                {
                    // Emit(AsmOp.Mov, address, store.Operand1);
                    Emit(new Mov(address, store.Operand1));
                }
                break;
            }
            case PyType.Float:
            {
                if(store.Operand1 is ImmOperand<float> imm)
                {
                    var reg = new VirtualRegister(true);
                    var floatName = AssemblyEmitter.AddFloatConstant(imm.Value);
                    //TODO: Is pxor really necessary?
                    // Emit(AsmOp.Pxor, reg, reg);
                    // Emit(AsmOp.Movss, reg, new MemoryLocation(floatName));
                    Emit(new Movss(reg, new MemoryLocation(floatName)));
                    // Emit(AsmOp.Movss, address, reg);
                    Emit(new Movss(address, reg));
                }
                else
                {
                    // Emit(AsmOp.Movss, address, store.Operand1);
                    Emit(new Movss(address, store.Operand1));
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