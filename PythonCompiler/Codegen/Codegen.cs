using PythonCompiler.Assembly;
using PythonCompiler.Ir;
using Add = PythonCompiler.Assembly.Add;
using And = PythonCompiler.Assembly.And;
using Call = PythonCompiler.Assembly.Call;
using Cmp = PythonCompiler.Assembly.Cmp;
using Load = PythonCompiler.Ir.Load;
using Neg = PythonCompiler.Assembly.Neg;
using Not = PythonCompiler.Assembly.Not;
using Or = PythonCompiler.Assembly.Or;
using Store = PythonCompiler.Ir.Store;
using Sub = PythonCompiler.Assembly.Sub;

namespace PythonCompiler.Codegen;

/// <summary>
/// Generates x86-64 instructions from a list of IR instructions.
/// </summary>

//TODO: This should be called InstructionSelector! 
public class CodeGenerator
{
    public Context Context = new();
    public StackFrame StackFrame;

    private MachineBasicBlock _currentMachineBlock;
    private Dictionary<int, MachineBasicBlock> _machineBlocks = new();

    private List<BasicBlock> _irBlocks = [];
    private Dictionary<int, BasicBlock> _irBlockDict = new();

    private IrControlFlowGraph _irCfg;
    private MachineControlFlowGraph _machineCfg;

    public MachineControlFlowGraph GetMachineCfg()
    {
        return _machineCfg;
    }
    
    public void Emit(Instruction instruction)
    {
        _currentMachineBlock.Emit(instruction);
    }

    //TODO: Codegenerator should only be concerned with local labels?
    // global labels are the names of subroutines, which are processed in AssemblyEmitter?
    public void Emit(Label label)
    {
        var instr = new Instruction(label);
        Emit(instr);
    }
    
    public void Emit(AsmOp op)
    {
        var instr = Util.CreateInstruction(op);
        Emit(instr);
    }

    public void Emit(AsmOp op, IOperand operand)
    {
        var instr = Util.CreateInstruction(op, operand);
        Emit(instr);
    }

    public void Emit(AsmOp op, IOperand operand1, IOperand operand2)
    {
        var instr = Util.CreateInstruction(op, operand1, operand2);
        Emit(instr);
    }
    
    public void Emit(AsmOp op, IOperand operand1, int imm)
    {
        var instr = Util.CreateInstruction(op, operand1, new ValueOperand<int>(imm));
        Emit(instr);
    }

    public void Lower(IrControlFlowGraph cfg, StackFrame stackFrame)
    {
        _irCfg = cfg;
        StackFrame = stackFrame;

        var blocks = _irCfg.LayoutBlocks();
        _irBlocks.AddRange(blocks);

        foreach (var bb in _irBlocks)
        {
            _irBlockDict.Add(bb.Id, bb);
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

        var mbb = new MachineBasicBlock(bb.Id, bb.Label);

        _machineBlocks.Add(bb.Id, mbb);
        _currentMachineBlock = mbb;

        foreach (var instr in bb.Instructions)
        {
            Lower(instr);
        }
    }

    public void Lower(IrInstruction ir)
    {
        switch (ir)
        {
            case Ir.Add add:
                GenAdd(add);
                break;
            case Fadd fadd:
                GenFAdd(fadd);
                break;
            case Radd radd:
                GenRAdd(radd);
                break;
            case Ir.Sub sub:
                GenSub(sub);
                break;
            case Fsub fsub:
                GenFSub(fsub);
                break;
            case Rsub rsub:
                GenRSub(rsub);
                break;
            case Mult mult:
                GenMult(mult);
                break;
            case Fmult fmult:
                GenFMult(fmult);
                break;
            case Rmult rmult:
                GenRMult(rmult);
                break;
            case Div div:
                GenDiv(div);
                break;
            case Fdiv fdiv:
                GenFDiv(fdiv);
                break;
            case Rdiv rdiv:
                GenRDiv(rdiv);
                break;
            case FloorDiv floordiv:
                GenFloorDiv(floordiv);
                break;
            case Mod mod:
                GenMod(mod);
                break;
            case Fmod fmod:
                GenFMod(fmod);
                break;
            case Rmod rmod:
                GenRMod(rmod);
                break;
            case Pow pow:
                GenPow(pow);
                break;
            case BitAnd bitand:
                GenBitAnd(bitand);
                break;
            case RBitAnd rbitand:
                GenRBitAnd(rbitand);
                break;
            case BitOr bitor:
                GenBitOr(bitor);
                break;
            case RBitOr rbitor:
                GenRBitOr(rbitor);
                break;
            case BitXor bitxor:
                GenBitXor(bitxor);
                break;
            case RBitXor rbitxor:
                GenRBitXor(rbitxor);
                break;
            case Lshift lshift:
                GenLshift(lshift);
                break;
            case RLshift rlshift:
                GenRLshift(rlshift);
                break;
            case Rshift rshift:
                GenRshift(rshift);
                break;
            case RRshift rrshift:
                GenRRshift(rrshift);
                break;
            case Ir.Neg neg:
                GenNeg(neg);
                break;
            case FNeg fneg:
                GenFneg(fneg);
                break;
            case RNeg rneg:
                GenRNeg(rneg);
                break;
            case Ir.Not not:
                GenNot(not);
                break;
            case RNot rnot:
                GenRNot(rnot);
                break;
            case Invert invert:
                GenInvert(invert);
                break;
            case RInvert rinvert:
                GenRInvert(rinvert);
                break;
            case Ir.And and:
                GenAnd(and);
                break;
            case Rand rand:
                GenRAnd(rand);
                break;
            case Ir.Or or:
                GenOr(or);
                break;
            case Ror ror:
                GenROr(ror);
                break;
            case Load load:
                GenLoad(load);
                break;
            case LoadGlobal loadGlobal:
                GenLoadGlobal(loadGlobal);
                break;
            case Store store:
                GenStore(store);
                break;
            case StoreGlobal storeGlobal:
                GenStoreGlobal(storeGlobal);
                break;
            case Box box:
                GenBox(box);
                break;
            case Unbox unbox:
                GenUnbox(unbox);
                break;
            case Cast cast:
                GenCast(cast);
                break;
            case Ir.Convert convert:
                GenConvert(convert);
                break;
            case Ir.Call call:
                GenCall(call);
                break;
            case Ir.Cmp cmp:
                GenCmp(cmp);
                break;
            case Fcmp fcmp:
                GenFcmp(fcmp);
                break;
            case Rcmp rcmp:
                GenRcmp(rcmp);
                break;
            case Brif brif:
                GenBrif(brif);
                break;
            case Br br:
                GenBr(br);
                break;
            case Ir.Ret ret:
                GenReturn(ret);
                break;
            case Address addr:
                GenAddress(addr);
                break;
            default:
                throw new NotImplementedException();
        }
    }

    private void GenAddress(Address addr)
    {
        Emit(new Lea(addr.Result, addr.Operand1));
    }

    public void GenBox(Box ir)
    {
        switch (ir.Type)
        {
            case PyType.Int:
                Emit(new Mov(Registers.RDI, ir.Operand1));
                Emit(new Call(RuntimeFunctions.BoxInt));
                break;
            case PyType.Float:
                if (ir.Operand1 is ValueOperand<double> f)
                {
                    var floatData = AssemblyEmitter.GetOrCreateStaticFloatData(f.Value);
                    Emit(new Movsd(Registers.Xmm0, floatData));
                }
                else
                {
                    Emit(new Movsd(Registers.Xmm0, ir.Operand1));
                }
                Emit(new Call(RuntimeFunctions.BoxFloat));
                break;
            case PyType.Boolean:
                Emit(new Mov(Registers.RDI, ir.Operand1));
                Emit(new Call(RuntimeFunctions.BoxBool));
                break;
            case PyType.String:
                if (ir.Operand1 is ValueOperand<string> str)
                {
                    var strData = AssemblyEmitter.GetOrCreateStaticStringData(str.Value);
                    Emit(new Lea(Registers.RDI, strData));
                }
                else
                {
                    Emit(new Mov(Registers.RDI, ir.Operand1));
                }
                Emit(new Call(RuntimeFunctions.BoxString));
                break;
            case PyType.Function:
                Emit(new Mov(Registers.RDI, ir.Operand1));
                Emit(new Call(RuntimeFunctions.BoxPtr));
                break;
            default:
                throw new NotImplementedException();
        }

        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenUnbox(Unbox ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Call(RuntimeFunctions.Unbox));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenCast(Cast ir)
    {
        //TODO: Add other types
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Call(RuntimeFunctions.BoolCast));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    public void GenAdd(Ir.Add irAdd)
    {
        Emit(new Mov(irAdd.Result, irAdd.Operand1));
        Emit(new Add(irAdd.Result, irAdd.Operand2));
    }

    public void GenFAdd(Fadd fadd)
    {
        Emit(new Movsd(fadd.Result, fadd.Operand1));
        Emit(new Addsd(fadd.Result, fadd.Operand2));
    }

    public void GenRAdd(Radd ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.Add));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    public void GenSub(Ir.Sub irSub)
    {
        Emit(new Mov(irSub.Result, irSub.Operand1));
        Emit(new Sub(irSub.Result, irSub.Operand2));
    }

    public void GenFSub(Fsub irFsub)
    {
        Emit(new Movsd(irFsub.Result, irFsub.Operand1));
        Emit(new Subsd(irFsub.Result, irFsub.Operand2));
    }

    public void GenRSub(Rsub ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.Sub));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    public void GenMult(Mult irMult)
    {
        Emit(new Mov(irMult.Result, irMult.Operand1));
        Emit(new Imul(irMult.Result, irMult.Operand2));
    }

    public void GenFMult(Fmult irFmult)
    {
        Emit(new Movsd(irFmult.Result, irFmult.Operand1));
        Emit(new Mulsd(irFmult.Result, irFmult.Operand2));
    }

    public void GenRMult(Rmult ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.Mult));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    //TODO: How to collapse to two address?
    public void GenDiv(Div irDiv)
    {
        Emit(new Mov(Registers.RAX, irDiv.Operand1));
        Emit(new Cdq());
        Emit(new Idiv(irDiv.Operand2));
        Emit(new Mov(irDiv.Result, Registers.RAX));
    }

    public void GenFDiv(Fdiv irFdiv)
    {
        Emit(new Movsd(irFdiv.Result, irFdiv.Operand1));
        Emit(new Divsd(irFdiv.Result, irFdiv.Operand2));
    }

    private void GenRDiv(Rdiv ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.Div));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    public void GenFloorDiv(FloorDiv ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.FloorDiv));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenMod(Mod irMod)
    {
        Emit(new Mov(Registers.RAX, irMod.Operand1));
        Emit(new Cdq());
        Emit(new Idiv(irMod.Operand2));
        Emit(new Mov(irMod.Result, Registers.RDX));
    }

    private void GenFMod(Fmod irFmod)
    {
        //TODO: Can implement using fmod() from math.h
        throw new NotImplementedException();
    }

    private void GenRMod(Rmod ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.Mod));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenPow(Pow ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.Pow));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenBitAnd(BitAnd bitAnd)
    {
        Emit(new Mov(bitAnd.Result, bitAnd.Operand1));
        Emit(new And(bitAnd.Result, bitAnd.Operand2));
    }

    private void GenRBitAnd(RBitAnd ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.BitAnd));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenBitOr(BitOr bitOr)
    {
        Emit(new Mov(bitOr.Result, bitOr.Operand1));
        Emit(new Or(bitOr.Result, bitOr.Operand2));
    }

    private void GenRBitOr(RBitOr ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.BitOr));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenBitXor(BitXor bitXor)
    {
        Emit(new Mov(bitXor.Result, bitXor.Operand1));
        Emit(new Xor(bitXor.Result, bitXor.Operand2));
    }

    private void GenRBitXor(RBitXor ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.BitXor));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenLshift(Lshift lshift)
    {
        Emit(new Mov(Registers.RCX, lshift.Operand2));
        Emit(new Mov(lshift.Result, lshift.Operand1));
        Emit(new Sal(lshift.Result));
    }

    private void GenRLshift(RLshift ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.Lshift));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenRshift(Rshift rshift)
    {
        Emit(new Mov(Registers.RCX, rshift.Operand2));
        Emit(new Mov(rshift.Result, rshift.Operand1));
        Emit(new Sar(rshift.Result));
    }

    private void GenRRshift(RRshift ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.Rshift));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenNeg(Ir.Neg neg)
    {
        Emit(new Mov(neg.Result, neg.Operand1));
        //TODO: Or just sub value from 0?
        Emit(new Neg(neg.Result));
    }

    private void GenFneg(FNeg fneg)
    {
        //TODO: Revert to older version, using a STORED sign bit mask, and XORPS-ing in place is actually more efficient.
        var reg = new VirtualRegister(PyType.Float);
        Emit(new Movd(reg, fneg.Operand1));
        Emit(new Xor(reg, AssemblyEmitter.SignBitMask32));
        Emit(new Movd(fneg.Result, reg));
    }

    private void GenRNeg(RNeg ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Call(RuntimeFunctions.Neg));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenNot(Ir.Not not)
    {
        Emit(new Mov(not.Result, not.Operand1));
        // 1: Mask
        Emit(new Xor(not.Result, 1));
    }

    private void GenRNot(RNot ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Call(RuntimeFunctions.Not));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenInvert(Invert invert)
    {
        Emit(new Mov(invert.Result, invert.Operand1));
        Emit(new Not(invert.Result));
    }

    private void GenRInvert(RInvert ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Call(RuntimeFunctions.Invert));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenAnd(Ir.And and)
    {
        Emit(new Mov(and.Result, and.Operand1));
        Emit(new And(and.Result, and.Operand2));
    }

    private void GenRAnd(Rand ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.And));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenOr(Ir.Or or)
    {
        Emit(new Mov(or.Result, or.Operand1));
        Emit(new Or(or.Result, or.Operand2));
    }

    private void GenROr(Ror ir)
    {
        Emit(new Mov(Registers.RDI, ir.Operand1));
        Emit(new Mov(Registers.RSI, ir.Operand2));
        Emit(new Call(RuntimeFunctions.Or));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private Dictionary<string, ExternFunction> _builtinFunctions = new()
    {
        {"print", RuntimeFunctions.Print},
        {"range", RuntimeFunctions.Range},
        {"len", RuntimeFunctions.Len},
        {"zip", RuntimeFunctions.Zip},
        {"list", RuntimeFunctions.List},
        {"abs", RuntimeFunctions.Abs},
        {"all", RuntimeFunctions.All},
        {"any", RuntimeFunctions.Any},
        {"sum", RuntimeFunctions.Sum},
        {"tuple", RuntimeFunctions.Tuple},
        {"set", RuntimeFunctions.Set},
        {"dict", RuntimeFunctions.Dict},
        {"globals", RuntimeFunctions.Globals},
        {"super", RuntimeFunctions.Super},
    };

    private void GenCall(Ir.Call call)
    {
        if (_builtinFunctions.TryGetValue(call.FunctionName, out var builtin))
        {
            LoadArguments(call.Arguments, builtin.ArgCount, builtin.IsVariadic);
            Emit(new Call(builtin.Label));
        }
        else
        {
            LoadArguments(call.Arguments, call.ExpectedArgCount, call.IsVariadic);
            if (call.IsFunctionPtr)
            {
                Emit(new Call(call.FunctionPtr));
            }
            else
            {
                Emit(new Call(call.FunctionName));
            }
        }

        if (!call.IsVoid)
        {
            Emit(new Mov(call.Result!, Registers.RAX));
        }
    }

    private void LoadArguments(List<IRegister> args, int argCount, bool isVariadic)
    {
        var offset = isVariadic ? 1 : 0;

        if (isVariadic)
        {
            argCount = args.Count;
            Emit(new Mov(Registers.RDI, args.Count));
        }

        var regArgCount = Math.Min(argCount, 6 - offset);

        for (var i = 0; i < regArgCount; i++)
        {
            var argReg = Registers.GetArgRegister(i + offset, RegisterClass.Gpr);
            //TODO: This might still not be correct
            if (args.Count > i)
            {
                Emit(new Mov(argReg, args[i]));
            }
            else
            {
                // NOTE: If no argument given, default to 0. (eg. to simulate NULL)
                Emit(new Mov(argReg, 0));
            }
        }

        var spillCount = argCount - regArgCount;
        for (var i = 0; i < spillCount; i++)
        {
            var slot = new MemoryAddress(Registers.RSP, 8, i * 8);
            if (args.Count >= i)
            {
                Emit(new Mov(slot, args[i + regArgCount]));
            }
            else
            {
                // NOTE: If no argument given, default to 0. (eg. to simulate NULL)
                Emit(new Mov(slot, 0));
            }
        }
    }

    private void GenBr(Br br)
    {
        var label = br.Block.Label;
        Emit(new Jmp(label));
    }

    private void GenBrif(Brif brif)
    {
        Emit(AsmOp.Cmp, brif.Value, 0);
        Emit(AsmOp.Je, brif.FalseBlock.Label);
        Emit(AsmOp.Jmp, brif.TrueBlock.Label);
    }

    private void GenReturn(Ir.Ret ret)
    {
        //TODO: Do not emit anything?
        // if (!ret.IsVoid)
        // {
        //     if (ret.Type == PyType.Float)
        //     {
        //         Emit(new Movss(Registers.Xmm0, ret.Operand1));
        //     }
        //     else
        //     {
        //         Emit(new Mov(Registers.RAX, ret.Operand1));
        //     }
        // }

        // Emit(new Assembly.Ret());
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
    private void GenCmp(Ir.Cmp ir)
    {
        // Emit a comparison that sets flags
        Emit(new Cmp(ir.Operand1, ir.Operand2));
        // Materialize a boolean value from those flags
        var condition = ir.Comparison.ToConditionCode(false, false);
        Emit(new Setcc(condition, ir.Result));
    }

    private void GenFcmp(Fcmp ir)
    {
        // Emit a comparison that sets flags
        Emit(new Comisd(ir.Operand1, ir.Operand2));
        // Materialize a boolean value from those flags
        var condition = ir.Comparison.ToConditionCode(true, false);
        Emit(new Setcc(condition, ir.Result));
    }

    private void GenRcmp(Rcmp ir)
    {
        Emit(new Mov(Registers.RDI, (int) ir.Comparison));
        Emit(new Mov(Registers.RSI, ir.Operand1));
        Emit(new Mov(Registers.RDX, ir.Operand2));
        Emit(new Call(RuntimeFunctions.Compare));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenConvert(Ir.Convert convert)
    {
        var op = GetConversionOp(convert.ResultType.ToAsmType(), convert.OperandType.ToAsmType());
        //TODO?::
        Emit(op, convert.Result, convert.Operand1);
    }

    private AsmOp GetConversionOp(AsmType toType, AsmType fromType)
    {
        if (fromType == AsmType.Int64 && toType == AsmType.Single) return AsmOp.Cvtsi2ss;
        if (fromType == AsmType.Int64 && toType == AsmType.Double) return AsmOp.Cvtsi2sd;
        if (fromType == AsmType.Single && toType == AsmType.Int64) return AsmOp.Cvttss2si;
        if (fromType == AsmType.Single && toType == AsmType.Double) return AsmOp.Cvtss2sd;
        if (fromType == AsmType.Double && toType == AsmType.Int64) return AsmOp.Cvtsd2si;
        if (fromType == AsmType.Double && toType == AsmType.Single) return AsmOp.Cvtsd2ss;
        throw new NotImplementedException();
    }

    //TODO: For primitive unknowns do we just load the ptr or do we dynamically load the actual value?
    public void GenLoad(Load load)
    {
        var reg = load.Result;

        if (load.Operand1 is ValueOperand imm)
        {
            switch (imm)
            {
                case ValueOperand<int> immInt:
                    Emit(new Mov(reg, immInt));
                    break;
                case ValueOperand<double> floatImm:
                    var floatData = AssemblyEmitter.GetOrCreateStaticFloatData(floatImm.Value);
                    Emit(new Movsd(reg, floatData));
                    break;
                case ValueOperand<bool> boolImm:
                    Emit(new Mov(reg, boolImm));
                    break;
                case ValueOperand<string> strImm:
                    var strData = AssemblyEmitter.GetOrCreateStaticStringData(strImm.Value);
                    Emit(new Lea(reg, strData));
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        else if (load.Operand1 is Symbol symbol)
        {
            var slot = StackFrame.GetSlot(symbol.Name);
            if (slot.Owner.Id != StackFrame.Id)
            {
                //TODO: Emit runtime call to get cell var? We only have the name here, though, we'd need an index?
                // mov rax, [rbp] (Now rax is the Parent's rbp)
                // mov rdx, [rax + offset] (Access data in the parent's frame)
                // var frameReg = new VirtualRegister();
                // Emit(new Mov(frameReg, StackFrame.GetSlot("__staticLink")));
                // var movOp = Util.GetMoveOp(load.Type);
                // var slotAddr = new MemoryAddress(frameReg, 8, slot.Offset);
                // Emit(movOp, reg, slotAddr);
                
                //TODO:?
                // var envReg = new VirtualRegister();
                // Emit(new Mov(envReg, StackFrame.GetSlot("__env")));
                // var slotAddr = new MemoryAddress(envReg, 8, 0);
                // Emit(new Mov(reg, slotAddr));
            }
            else
            {
                var movOp = Util.GetMoveOp(load.Type);
                Emit(movOp, reg, slot);
            }
        }
        else
        {
            throw new Exception();
        }
    }

    public void GenLoadGlobal(LoadGlobal ir)
    {
        var nameStr = AssemblyEmitter.GetOrCreateStaticStringData(ir.Name);
        Emit(new Lea(Registers.RDI, nameStr));
        Emit(new Call(RuntimeFunctions.GetGlobal));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    public void GenStore(Store store)
    {
        var name = store.Name;
        var slot = StackFrame.GetSlot(name);

        IOperand target;

        switch (store.Type)
        {
            case PyType.Int:
                Emit(new Mov(Registers.RDI, store.Operand1));
                Emit(new Call(RuntimeFunctions.BoxInt));
                // Emit(new Mov(slot, Registers.RAX));
                target = Registers.RAX;
                break;
            case PyType.Float:
                if (store.Operand1 is ValueOperand<double> floatImm)
                {
                    var floatData = AssemblyEmitter.GetOrCreateStaticFloatData(floatImm.Value);
                    Emit(new Movsd(Registers.Xmm0, floatData));
                }
                else
                {
                    Emit(new Movsd(Registers.Xmm0, store.Operand1));
                }
                Emit(new Call(RuntimeFunctions.BoxFloat));
                // Emit(new Mov(slot, Registers.RAX));
                target = Registers.RAX;
                break;
            case PyType.Boolean:
                Emit(new Mov(Registers.RDI, store.Operand1));
                Emit(new Call(RuntimeFunctions.BoxBool));
                // Emit(new Mov(slot, Registers.RAX));
                target = Registers.RAX;
                break;
            case PyType.String:
                if (store.Operand1 is ValueOperand<string> strImm)
                {
                    var strData = AssemblyEmitter.GetOrCreateStaticStringData(strImm.Value);
                    Emit(new Lea(Registers.RDI, strData));
                }
                else
                {
                    Emit(new Mov(Registers.RDI, store.Operand1));
                }
                Emit(new Call(RuntimeFunctions.BoxString));
                // Emit(new Mov(slot, Registers.RAX));
                target = Registers.RAX;
                break;
            case PyType.Unknown:
            case PyType.Dict:
            case PyType.List:
            case PyType.Set:
                target = store.Operand1;
                //TODO: Maybe this is actually the default case, but keep the exception for now so we can check
                // Emit(new Mov(slot, store.Operand1));
                break;
            default:
                throw new NotImplementedException();
        }

        if (slot.Owner.Id == StackFrame.Id)
        {
            Emit(new Mov(slot, target));
        }
        else
        {
            //TODO: Currently it can only be the parent frame.

            // mov rax, [rbp] (Now rax is the Parent's rbp)
            // mov rdx, [rax + offset] (Access data in the parent's frame)
            
            var frameReg = new VirtualRegister();
            Emit(new Mov(frameReg, StackFrame.GetSlot("__staticLink")));
            var slotAddr = new MemoryAddress(frameReg, 8, slot.Offset);
            Emit(new Mov(slotAddr, target));
        }
    }

    public void GenStoreGlobal(StoreGlobal ir)
    {
        var nameStr = AssemblyEmitter.GetOrCreateStaticStringData(ir.Name);
        Emit(new Lea(Registers.RDI, nameStr));
        Emit(new Mov(Registers.RSI, ir.Operand1));
        Emit(new Call(RuntimeFunctions.SetGlobal));
    }
}