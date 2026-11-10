using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Ir;
using PythonCompiler.Runtime;
using PythonCompiler.SemanticAnalysis;
using Call = PythonCompiler.Codegen.Assembly.Call;
using Cmp = PythonCompiler.Codegen.Assembly.Cmp;
using Load = PythonCompiler.Ir.Load;
using Store = PythonCompiler.Ir.Store;

namespace PythonCompiler.Codegen;

/// <summary>
/// Generates x86-64 instructions from a list of IR instructions.
/// </summary>

public class CodeGenerator
{
    public CodeGenerator(AssemblyEmitter assemblyEmitter, StackFrame stackFrame, IrControlFlowGraph cfg)
    {
        _assemblyEmitter = assemblyEmitter;
        StackFrame = stackFrame;
        _irCfg = cfg;
        
        var blocks = cfg.LayoutBlocks();
        _irBlocks.AddRange(blocks);

        foreach (var bb in _irBlocks)
        {
            _irBlockDict.Add(bb.Id, bb);
        }
    }

    public Context Context = new();
    
    private AssemblyEmitter _assemblyEmitter;
    public StackFrame StackFrame { get; private set; }
    private IrControlFlowGraph _irCfg;

    private MachineBasicBlock _currentMachineBlock;
    private Dictionary<int, MachineBasicBlock> _machineBlocks = new();

    private List<BasicBlock> _irBlocks = [];
    private Dictionary<int, BasicBlock> _irBlockDict = new();
    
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

    public void Run()
    {
        foreach (var bb in _irBlocks)
        {
            Lower(bb);
        }
    }

    public MachineControlFlowGraph GetMachineCfg()
    {
        var entryMBB = _machineBlocks[_irCfg.Entry.Id];
        var machineCfg = new MachineControlFlowGraph(entryMBB);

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

            machineCfg.AddBlock(pair.Value);
        }
        return machineCfg;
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
            case Ir.Sub sub:
                GenSub(sub);
                break;
            case Mult mult:
                GenMult(mult);
                break;
            case Div div:
                GenDiv(div);
                break;
            case FloorDiv floordiv:
                GenFloorDiv(floordiv);
                break;
            case Mod mod:
                GenMod(mod);
                break;
            case Pow pow:
                GenPow(pow);
                break;
            case BitAnd bitand:
                GenBitAnd(bitand);
                break;
            case BitOr bitor:
                GenBitOr(bitor);
                break;
            case BitXor bitxor:
                GenBitXor(bitxor);
                break;
            case Lshift lshift:
                GenLshift(lshift);
                break;
            case Rshift rshift:
                GenRshift(rshift);
                break;
            case Ir.Neg neg:
                GenNeg(neg);
                break;
            case Ir.Not not:
                GenNot(not);
                break;
            case Invert invert:
                GenInvert(invert);
                break;
            case Load load:
                GenLoad(load);
                break;
            case LoadCell loadCell:
                GenLoadCell(loadCell);
                break;
            case LoadGlobal loadGlobal:
                GenLoadGlobal(loadGlobal);
                break;
            case LoadClassAttr loadClassAttr:
                GenLoadClassAttr(loadClassAttr);
                break;
            case Store store:
                GenStore(store);
                break;
            case StoreCell storeCell:
                GenStoreCell(storeCell);
                break;
            case StoreGlobal storeGlobal:
                GenStoreGlobal(storeGlobal);
                break;
            case StoreClassAttr storeClassAttr:
                GenStoreClassAttr(storeClassAttr);
                break;
            case Box box:
                GenBox(box);
                break;
            case Unbox unbox:
                GenUnbox(unbox);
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
            case Error error:
                GenError(error);
                break;
            default:
                throw new NotImplementedException();
        }
    }

    private void GenError(Error error)
    {
        var strData = _assemblyEmitter.DeclareStringData(error.Message);
        Emit(new Lea(Registers.GetGprArgReg(0), strData));
        Emit(new Call(RuntimeFunctions.Error));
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
                Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
                Emit(new Call(RuntimeFunctions.BoxInt));
                Emit(new Mov(ir.Result, Registers.RAX));
                break;
            case PyType.Float:
                if (ir.Operand1 is ValueOperand<double> f)
                {
                    var floatData = _assemblyEmitter.DeclareFloatData(f.Value);
                    Emit(new Movsd(Registers.Xmm0, floatData));
                }
                else
                {
                    Emit(new Movsd(Registers.Xmm0, ir.Operand1));
                }
                Emit(new Call(RuntimeFunctions.BoxFloat));
                Emit(new Mov(ir.Result, Registers.RAX));
                break;
            case PyType.Boolean:
                if (ir.Operand1 is ValueOperand<bool> boolVal)
                {
                    Emit(new Mov(ir.Result, boolVal.Value ? AssemblyEmitter.TrueObject : AssemblyEmitter.FalseObject));
                }
                else
                {
                    Emit(new Cmp(ir.Operand1, new ValueOperand<int>(0)));
                    Emit(new Cmovcc(Condition.Equal, ir.Result, AssemblyEmitter.FalseObject));
                    Emit(new Cmovcc(Condition.NotEqual, ir.Result, AssemblyEmitter.TrueObject));
                }
                break;
            case PyType.String:
                if (ir.Operand1 is ValueOperand<string> str)
                {
                    var strData = _assemblyEmitter.DeclareStringData(str.Value);
                    Emit(new Lea(Registers.GetGprArgReg(0), strData));
                }
                else
                {
                    Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
                }
                Emit(new Call(RuntimeFunctions.CreateString));
                Emit(new Mov(ir.Result, Registers.RAX));
                break;
            default:
                throw new NotImplementedException();
        }
    }

    private void GenUnbox(Unbox ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Call(RuntimeFunctions.Unbox));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    public void GenAdd(Ir.Add ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand2));
        Emit(new Call(RuntimeFunctions.Add));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    public void GenSub(Ir.Sub ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand2));
        Emit(new Call(RuntimeFunctions.Sub));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    public void GenMult(Mult ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand2));
        Emit(new Call(RuntimeFunctions.Mult));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenDiv(Ir.Div ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand2));
        Emit(new Call(RuntimeFunctions.Div));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    public void GenFloorDiv(FloorDiv ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand2));
        Emit(new Call(RuntimeFunctions.FloorDiv));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenMod(Mod ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand2));
        Emit(new Call(RuntimeFunctions.Mod));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenPow(Pow ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand2));
        Emit(new Call(RuntimeFunctions.Pow));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenBitAnd(BitAnd ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand2));
        Emit(new Call(RuntimeFunctions.BitAnd));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenBitOr(BitOr ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand2));
        Emit(new Call(RuntimeFunctions.BitOr));
        Emit(new Mov(ir.Result, Registers.RAX));
    }
    
    private void GenBitXor(BitXor ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand2));
        Emit(new Call(RuntimeFunctions.BitXor));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenLshift(Lshift ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand2));
        Emit(new Call(RuntimeFunctions.Lshift));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenRshift(Rshift ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand2));
        Emit(new Call(RuntimeFunctions.Rshift));
        Emit(new Mov(ir.Result, Registers.RAX));
    }
    
    //
    // private void GenFneg(FNeg fneg)
    // {
    //     //TODO: Revert to older version, using a STORED sign bit mask, and XORPS-ing in place is actually more efficient.
    //     var reg = new VirtualRegister(PyType.Float);
    //     Emit(new Movd(reg, fneg.Operand1));
    //     Emit(new Xor(reg, AssemblyEmitter.SignBitMask32));
    //     Emit(new Movd(fneg.Result, reg));
    // }

    private void GenNeg(Ir.Neg ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Call(RuntimeFunctions.Neg));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    // private void GenNot(Ir.Not not)
    // {
    //     Emit(new Mov(not.Result, not.Operand1));
    //     // 1: Mask
    //     Emit(new Xor(not.Result, 1));
    // }

    private void GenNot(Ir.Not ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Call(RuntimeFunctions.Not));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenInvert(Invert ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Call(RuntimeFunctions.Invert));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenCall(Ir.Call call)
    {
        LoadArguments(call.Arguments, call.ExpectedArgCount, call.VariadicArguments, call.IsVariadic);
        if (call.IsFunctionPtr)
        {
            Emit(new Call(call.FunctionPtr));
        }
        else
        {
            Emit(new Call(call.FunctionName, call.IsExtern));
        }

        if (!call.IsVoid)
        {
            Emit(new Mov(call.Result!, Registers.RAX));
        }
    }
    
    private void LoadArguments(List<IRegister> args, int expectedArgCount, List<IRegister> varargs, bool isVariadic)
    {
        var pos = 0;
        
        // Fixed positional args
        for (var i = 0; i < expectedArgCount; i++)
        {
            // Pad fixed positional args with 0
            LoadArgument(pos++, i < args.Count ? args[i] : new ValueOperand<int>(0));
        }

        // Inject vararg count
        if (isVariadic)
        {
            LoadArgument(pos++, new ValueOperand<int>(varargs.Count));
        }
        
        foreach (var arg in varargs)
        {
            LoadArgument(pos++, arg);
        }
    }

    private void LoadArgument(int pos, IOperand arg)
    {
        var argRegCount = Settings.CallingConvention.ArgRegisterCount;
        if (pos < argRegCount)
        {
            Emit(new Mov(Registers.GetArgRegister(pos, RegisterClass.Gpr), arg));
        }
        else
        {
            var slotIndex = pos - argRegCount;
            StackFrame.ReserveOutgoingArgSlots(slotIndex + 1);
            var shadowSpace = Settings.CallingConvention.ShadowSpace;
            var addr = new MemoryAddress(Registers.RSP, 8, shadowSpace + slotIndex * 8);
            Emit(new Mov(addr, arg));
        }
    }

    private void LoadBasicBlockArguments(BasicBlockOperand operand)
    {
        var paramList = operand.BasicBlock.Parameters;
        for (var i = 0; i < paramList.Count; i++)
        {
            var param = paramList[i];
            var arg = operand.Arguments[i];
            Emit(new Mov(param, arg));
        }
    }
    
    private void GenBr(Br br)
    {
        var label = br.Target.BasicBlock.Label;
        LoadBasicBlockArguments(br.Target);
        Emit(new Jmp(label));
    }

    private void GenBrif(Brif brif)
    {
        LoadBasicBlockArguments(brif.FalseTarget);
        Emit(AsmOp.Cmp, brif.Value, 0);
        Emit(AsmOp.Je, brif.FalseTarget.BasicBlock.Label);
        LoadBasicBlockArguments(brif.TrueTarget);
        Emit(AsmOp.Jmp, brif.TrueTarget.BasicBlock.Label);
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
    // private void GenCmp(Ir.Cmp ir)
    // {
    //     // Emit a comparison that sets flags
    //     Emit(new Cmp(ir.Operand1, ir.Operand2));
    //     // Materialize a boolean value from those flags
    //     var condition = ir.Comparison.ToConditionCode(false, false);
    //     Emit(new Setcc(condition, ir.Result));
    // }
    //
    // private void GenFcmp(Fcmp ir)
    // {
    //     // Emit a comparison that sets flags
    //     Emit(new Comisd(ir.Operand1, ir.Operand2));
    //     // Materialize a boolean value from those flags
    //     var condition = ir.Comparison.ToConditionCode(true, false);
    //     Emit(new Setcc(condition, ir.Result));
    // }

    private void GenCmp(Ir.Cmp ir)
    {
        Emit(new Mov(Registers.GetGprArgReg(0), (int) ir.Comparison));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(2), ir.Operand2));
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
                    var floatData = _assemblyEmitter.DeclareFloatData(floatImm.Value);
                    Emit(new Movsd(reg, floatData));
                    break;
                case ValueOperand<bool> boolImm:
                    Emit(new Mov(reg, boolImm));
                    break;
                case ValueOperand<string> strImm:
                    var strData = _assemblyEmitter.DeclareStringData(strImm.Value);
                    Emit(new Lea(reg, strData));
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        else if (load.Operand1 is Symbol symbol)
        {
            var slot = StackFrame.GetSlot(symbol.Name);
            var movOp = Util.GetMoveOp(load.Type);
            Emit(movOp, reg, slot);
        }
        else if (load.Operand1 is MemoryAddress addr)
        {
            var movOp = Util.GetMoveOp(load.Type);
            Emit(movOp, reg, addr);
        }
        else if(load.Operand1 is Label label)
        {
            Emit(new Mov(reg, label));
        }
        else
        {
            throw new NotImplementedException();
        }
    }
    
    private void GenLoadCell(LoadCell loadCell)
    {
        var slot = StackFrame.GetSlot(loadCell.Name);
        var cellReg = new VirtualRegister();
        Emit(new Mov(cellReg, slot));
        // Offset 0 means cell->value
        Emit(new Mov(loadCell.Result, new MemoryAddress(cellReg, 8, 0)));
    }

    public void GenLoadGlobal(LoadGlobal ir)
    {
        var nameStr = _assemblyEmitter.DeclareStringData(ir.Name);
        Emit(new Lea(Registers.GetGprArgReg(0), nameStr));
        Emit(new Call(RuntimeFunctions.GetGlobal));
        Emit(new Mov(ir.Result, Registers.RAX));
    }

    private void GenLoadClassAttr(LoadClassAttr ir)
    {
        var nameStr = _assemblyEmitter.DeclareStringData(ir.Name);
        Emit(new Lea(Registers.GetGprArgReg(0), nameStr));
        Emit(new Call(RuntimeFunctions.CreateString));
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), Registers.RAX));
        Emit(new Call(RuntimeFunctions.GetAttribute));
        Emit(new Mov(ir.Result, Registers.RAX));
    }
    
    public void GenStore(Store store)
    {
        var name = store.Name;
        var slot = StackFrame.GetSlot(name);

        switch (store.Type)
        {
            case PyType.Int:
                Emit(new Mov(Registers.GetGprArgReg(0), store.Operand1));
                Emit(new Call(RuntimeFunctions.BoxInt));
                Emit(new Mov(slot, Registers.RAX));
                break;
            case PyType.Float:
                if (store.Operand1 is ValueOperand<double> floatImm)
                {
                    var floatData = _assemblyEmitter.DeclareFloatData(floatImm.Value);
                    Emit(new Movsd(Registers.Xmm0, floatData));
                }
                else
                {
                    Emit(new Movsd(Registers.Xmm0, store.Operand1));
                }
                Emit(new Call(RuntimeFunctions.BoxFloat));
                Emit(new Mov(slot, Registers.RAX));
                break;
            case PyType.Boolean:
                if (store.Operand1 is ValueOperand<bool> boolVal)
                {
                    Emit(new Mov(store.Result, boolVal.Value ? AssemblyEmitter.TrueObject : AssemblyEmitter.FalseObject));
                }
                else
                {
                    //TODO: Can this case even happen???
                    Emit(new Cmp(store.Operand1, new ValueOperand<int>(0)));
                    Emit(new Cmovcc(Condition.Equal, store.Result, AssemblyEmitter.FalseObject));
                    Emit(new Cmovcc(Condition.NotEqual, store.Result, AssemblyEmitter.TrueObject));
                }
                break;
            case PyType.String:
                if (store.Operand1 is ValueOperand<string> strImm)
                {
                    var strData = _assemblyEmitter.DeclareStringData(strImm.Value);
                    Emit(new Lea(Registers.GetGprArgReg(0), strData));
                }
                else
                {
                    Emit(new Mov(Registers.GetGprArgReg(0), store.Operand1));
                }
                Emit(new Call(RuntimeFunctions.CreateString));
                Emit(new Mov(slot, Registers.RAX));
                break;
            case PyType.Unknown:
            case PyType.Dict:
            case PyType.List:
            case PyType.Set:
                //TODO: Maybe this is actually the default case, but keep the exception for now so we can check
                Emit(new Mov(slot, store.Operand1));
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    private void GenStoreCell(StoreCell storeCell)
    {
        var slot = StackFrame.GetSlot(storeCell.Name);
        var cellReg = new VirtualRegister();
        Emit(new Mov(cellReg, slot));
        // Offset 0 means cell->value
        Emit(new Mov(new MemoryAddress(cellReg, 8, 0), storeCell.Operand1));
    }

    public void GenStoreGlobal(StoreGlobal ir)
    {
        var nameStr = _assemblyEmitter.DeclareStringData(ir.Name);
        Emit(new Lea(Registers.GetGprArgReg(0), nameStr));
        Emit(new Mov(Registers.GetGprArgReg(1), ir.Operand1));
        Emit(new Call(RuntimeFunctions.SetGlobal));
    }
    
    private void GenStoreClassAttr(StoreClassAttr ir)
    {
        var nameStr = _assemblyEmitter.DeclareStringData(ir.Name);
        Emit(new Lea(Registers.GetGprArgReg(0), nameStr));
        Emit(new Call(RuntimeFunctions.CreateString));
        Emit(new Mov(Registers.GetGprArgReg(0), ir.Operand1));
        Emit(new Mov(Registers.GetGprArgReg(1), Registers.RAX));
        Emit(new Mov(Registers.GetGprArgReg(2), ir.Operand2));
        Emit(new Call(RuntimeFunctions.SetAttribute));
    }
}