using PythonCompiler.Assembly;
using PythonCompiler.Ir;
using ValueType = PythonCompiler.Assembly.ValueType;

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

    public Register GetRealRegister(IrInstruction ir, int pos)
    {
        var vreg = ir.GetOperandAt<RegisterOperand>(pos).Register;
        return _registerMap[vreg.Name];
    }
    
    public void Emit(Instruction instruction)
    {
        Lines.Add(instruction.ToString());
    }

    public void Emit(Label label)
    {
        Lines.Add(label.ToString());
    }
    
    public void MapNamesToAddresses()
    {
        foreach (var instr in _irInstructions)
        {
            foreach (var operand in instr.Operands)
            {
                if (operand is NameOperand n && !_memoryMap.ContainsKey(n.Name))
                {
                    var address = Context.SetVariable(n.Type, n.Name).Address;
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
        switch (ir.Operation)
        {
            case Operation.Load:
                GenLoad(ir);
                break;
            case Operation.Store:
                GenStore(ir);
                break;
            case Operation.Convert:
                GenConvert(ir);
                break;
            case Operation.Move:
                GenMove(ir);
                break;
            case Operation.Call:
                GenCall(ir);
                break;
            case Operation.Add:
                GenAdd(ir);
                break;
            case Operation.Sub:
                GenSub(ir);
                break;
            case Operation.Mult:
                GenMult(ir);
                break;
            case Operation.Div:
                GenDiv(ir);
                break;
            case Operation.Mod:
                GenMod(ir);
                break;
            case Operation.BitAnd:
                GenBitAnd(ir);
                break;
            case Operation.BitOr:
                GenBitOr(ir);
                break;
            case Operation.BitXor:
                GenBitXor(ir);
                break;
            case Operation.LShift:
                GenLshift(ir);
                break;
            case Operation.RShift:
                GenRshift(ir);
                break;
            case Operation.Neg:
                GenNeg(ir);
                break;
            case Operation.Not:
                GenNot(ir);
                break;
            case Operation.Invert:
                GenInvert(ir);
                break;
            case Operation.And:
                GenAnd(ir);
                break;
            case Operation.Or:
                GenOr(ir);
                break;
            case Operation.Compare:
                GenCompare(ir);
                break;
            case Operation.Jump:
                Emit(new Instructions.Jump(ir.GetOperandAt<LabelOperand>(0).Label));
                break;
            case Operation.JumpIfEqual:
                Emit(new Instructions.JumpIfEqual(ir.GetOperandAt<LabelOperand>(0).Label));
                break;
            case Operation.JumpIfNotEqual:
                Emit(new Instructions.JumpIfNotEqual(ir.GetOperandAt<LabelOperand>(0).Label));
                break;
            case Operation.JumpIfGreater:
                Emit(new Instructions.JumpIfGreater(ir.GetOperandAt<LabelOperand>(0).Label));
                break;
            case Operation.JumpIfGreaterOrEqual:
                Emit(new Instructions.JumpIfGreaterOrEqual(ir.GetOperandAt<LabelOperand>(0).Label));
                break;
            case Operation.JumpIfLess:
                Emit(new Instructions.JumpIfLess(ir.GetOperandAt<LabelOperand>(0).Label));
                break;
            case Operation.JumpIfLessOrEqual:
                Emit(new Instructions.JumpIfLessOrEqual(ir.GetOperandAt<LabelOperand>(0).Label));
                break;
            case Operation.Label:
                Emit(new Label(ir.GetOperandAt<LabelOperand>(0).Label));
                break;
            case Operation.Push:
            {
                var reg = GetRealRegister(ir, 0);
                Emit(new Instructions.Push(reg));
                break;
            }
            case Operation.Pop:
            {
                var reg = GetRealRegister(ir, 0);
                Emit(new Instructions.Pop(reg));
                break;
            }
            case Operation.Return:
                Emit(new Instructions.Ret());
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
    private void GenMove(IrInstruction ir)
    {
        var dst = GetRealRegister(ir, 0);
        var src = GetRealRegister(ir, 1);
        
        if (!dst.IsXmmRegister)
        { 
            Emit(new Instructions.Mov(dst, src));
        }
        else
        {
            Emit(new Instructions.Movss(dst, src));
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
                Emit(new Instructions.Cmp(leftReg, rightReg));
            }
            else if(ir.IsImmediateAt(1))
            {
                Emit(new Instructions.Cmp(leftReg, ir.GetOperandAt<ImmediateOperand<int>>(1).Value));
            }
            else
            {
                throw new NotImplementedException();
            }
        }
        else
        {
            //TODO: Immediate float value could be in IrCompare?
            var rightReg = GetRealRegister(ir, 1);
            Emit(new Instructions.Comiss(leftReg, rightReg));
        }
    }
    
    private void GenOr(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(new Instructions.Or(leftReg, rightReg));
        // TODO: Load map pointer and variable name pointer
        // Emit(new Instructions.Mov());
        // if (ir.Type == typeof(UnknownType))
        // {
        //     // Emit(new Instructions.Call(Generator.GetSymbolTypeLabel));
        //     // TODO: Compare and jump based on returned type value?
        // }
        Emit(new Instructions.Mov(destReg, leftReg));
    }
    
    private void GenAnd(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(new Instructions.And(leftReg, rightReg));
        Emit(new Instructions.Mov(destReg, leftReg));
    }

    private void GenRshift(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(new Instructions.Mov(Registers.RCX, rightReg));
        Emit(new Instructions.Sar(leftReg));
        Emit(new Instructions.Mov(destReg, leftReg));
    }

    private void GenLshift(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(new Instructions.Mov(Registers.RCX, rightReg));
        Emit(new Instructions.Sal(leftReg));
        Emit(new Instructions.Mov(destReg, leftReg));
    }

    private void GenBitXor(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(new Instructions.Xor(leftReg, rightReg));
        Emit(new Instructions.Mov(destReg, leftReg));
    }

    private void GenBitOr(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(new Instructions.Or(leftReg, rightReg));
        Emit(new Instructions.Mov(destReg, leftReg));
    }

    private void GenBitAnd(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);
        
        Emit(new Instructions.And(leftReg, rightReg));
        Emit(new Instructions.Mov(destReg, leftReg));
    }

    private void GenMod(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);

        if (!leftReg.IsXmmRegister)
        {
            Emit(new Instructions.Mov(Registers.RAX, leftReg));
            Emit(new Instructions.Cdq());
            Emit(new Instructions.Idiv(rightReg));
            Emit(new Instructions.Mov(destReg, Registers.RDX));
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
        Emit(new Instructions.Not(reg));
    }

    private void GenNot(IrInstruction ir)
    {
        var reg = GetRealRegister(ir, 0);
        var tempReg = GetRealRegister(ir, 1);

        // Mask
        Emit(new Instructions.Mov(tempReg, 1));
        Emit(new Instructions.Xor(reg, tempReg));
    }

    private void GenNeg(IrInstruction ir)
    {
        var reg = GetRealRegister(ir, 0);
        
        if (!reg.IsXmmRegister)
        {
            Emit(new Instructions.Neg(reg));
        }
        else
        {
            var tempReg = GetRealRegister(ir, 1);

            Emit(new Instructions.Movss(tempReg, Generator.SignBitMask32));
            Emit(new Instructions.Xorps(reg, tempReg));
        }
    }

    private void GenConvert(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);

        var leftType = ir.GetOperandAt<TypeOperand>(2).Type;
        var rightType = ir.GetOperandAt<TypeOperand>(3).Type;
        
        if (rightType == ValueType.Int && leftType == ValueType.Float)
        {
            Emit(new Instructions.Cvtsi2ss(leftReg, rightReg));
        }
        else if (rightType == ValueType.Int && leftType == ValueType.Double)
        {
            Emit(new Instructions.Cvtsi2sd(leftReg, rightReg));
        }
        else if (rightType == ValueType.Float && leftType == ValueType.Int)
        {
            Emit(new Instructions.Cvttss2si(leftReg, rightReg));
        }
        else if (rightType == ValueType.Float && leftType == ValueType.Double)
        {
            Emit(new Instructions.Cvtss2sd(leftReg, rightReg));
        }
        else if (rightType == ValueType.Double && leftType == ValueType.Int)
        {
            Emit(new Instructions.Cvtsd2si(leftReg, rightReg));
        }
        else if (rightType == ValueType.Double && leftType == ValueType.Float)
        {
            Emit(new Instructions.Cvtsd2ss(leftReg, rightReg));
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

        // var type = ir.GetTypeOperand(0);
        
        if (!leftReg.IsXmmRegister)
        {
            Emit(new Instructions.Add(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Mov(destReg, leftReg));
        }
        else
        {
            Emit(new Instructions.Addss(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Movss(destReg, leftReg));
        }
    }
    
    public void GenSub(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);

        // var type = ir.GetTypeOperand(0);
        
        if (!leftReg.IsXmmRegister)
        {
            if (ir.IsRegisterAt(1))
            {
                var rightReg = GetRealRegister(ir, 1);
                Emit(new Instructions.Sub(leftReg, rightReg));
                var destReg = GetRealRegister(ir, 2);
                if(!leftReg.Equals(destReg)) Emit(new Instructions.Mov(destReg, leftReg));
            }
            else if (ir.IsImmediateAt(1))
            {
                Emit(new Instructions.Sub(leftReg, ir.GetOperandAt<ImmediateOperand<int>>(1).Value));
                var destReg = GetRealRegister(ir, 2);
                if(!leftReg.Equals(destReg)) Emit(new Instructions.Mov(destReg, leftReg));
            }
        }
        else
        {
            var rightReg = GetRealRegister(ir, 1);
            var destReg = GetRealRegister(ir, 2);

            Emit(new Instructions.Subss(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Movss(destReg, leftReg));
        }
    }
    
    public void GenMult(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);

        // var type = ir.GetTypeOperand(0);
        
        if (!leftReg.IsXmmRegister)
        {
            Emit(new Instructions.Imul(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Mov(destReg, leftReg));
        }
        else
        {
            Emit(new Instructions.Mulss(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Movss(destReg, leftReg));
        }
    }
    
    public void GenDiv(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);
        var destReg = GetRealRegister(ir, 2);

        // var type = ir.GetTypeOperand(0);
        
        if (!leftReg.IsXmmRegister)
        {
            Emit(new Instructions.Mov(Registers.RAX, leftReg));
            Emit(new Instructions.Cdq());
            Emit(new Instructions.Idiv(rightReg));
            Emit(new Instructions.Mov(destReg, Registers.RAX));
        }
        else
        {
            Emit(new Instructions.Divss(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Movss(destReg, leftReg));
        }
    }
    
    public void GenLoad(IrInstruction ir)
    {
        var reg = GetRealRegister(ir, 0);
        var value = ir.Operands[1];
        var type = ir.GetOperandAt<TypeOperand>(2).Type;
        
        if (type == ValueType.Int)
        {
            if(value is ImmediateOperand<int> imm)
            {
                Emit(new Instructions.Mov(reg, Convert.ToInt32(imm.Value)));
            }
            else if(value is NameOperand n)
            {
                var address = _memoryMap[n.Name];
                Emit(new Instructions.Mov(reg, address));
            }
            else
            {
                throw new NotImplementedException();
            }
        }
        else if (type == ValueType.Float)
        {
            if (value is ImmediateOperand<float> imm)
            {
                var floatName = Generator.AddFloatConstant(imm.Value);
                Emit(new Instructions.Pxor(reg, reg));
                Emit(new Instructions.Movss(reg, new MemoryLocation(floatName)));
            }
            else if(value is NameOperand n)
            {
                var address = _memoryMap[n.Name];
                Emit(new Instructions.Pxor(reg, reg));
                Emit(new Instructions.Movss(reg, address));
            }
            else
            {
                throw new NotImplementedException();
            }
        }
        else if (type == ValueType.String)
        {
            if (value is ImmediateOperand<string> imm)
            {
                // var name = ir.GetName(0);
                var strName = Generator.AddStringConstant(imm.Value);
                var strAddr = new MemoryLocation(strName);
                Context.AddVariable(strName, ValueType.String, strAddr);
                Emit(new Instructions.Lea(reg, strAddr));
            }
            else
            {
                throw new NotImplementedException();
            }
        }
        else if (type == ValueType.Boolean)
        {
            if (value is ImmediateOperand<bool> imm)
            {
                var intVal = imm.Value ? 1 : 0;
                Emit(new Instructions.Mov(reg, intVal));
            }
            else if(value is NameOperand n)
            {
                var address = _memoryMap[n.Name];
                Emit(new Instructions.Mov(reg, address));
            }
        }
        else
        {
            throw new NotImplementedException();
        }
    }

    public void GenStore(IrInstruction ir)
    {
        var name = ir.GetOperandAt<NameOperand>(0).Name;
        var address = _memoryMap[name];
        var value = ir.Operands[1];
        var type = ir.GetOperandAt<TypeOperand>(2).Type;

        switch (type)
        {
            case ValueType.Int:
            {
                if (value is ImmediateOperand<int> imm)
                {
                    Emit(new Instructions.Mov(address, imm.Value));
                }
                else
                {
                    var reg = GetRealRegister(ir, 1);
                    Emit(new Instructions.Mov(address, reg));
                }
                break;
            }
            case ValueType.Boolean:
            {
                if (value is ImmediateOperand<bool> imm)
                {
                    var intVal = imm.Value ? 1 : 0;
                    Emit(new Instructions.Mov(address, intVal));
                }
                else
                {
                    var reg = GetRealRegister(ir, 1);
                    Emit(new Instructions.Mov(address, reg));
                }
                break;
            }
            case ValueType.Float:
            {
                if (value is ImmediateOperand<float> imm)
                {
                    var reg = GetRealRegister(ir, 3);
                    var floatName = Generator.AddFloatConstant(imm.Value);
                    //TODO: Is pxor really necessary?
                    Emit(new Instructions.Pxor(reg, reg));
                    Emit(new Instructions.Movss(reg, new MemoryLocation(floatName)));
                    Emit(new Instructions.Movss(address, reg));
                }
                else
                {
                    var reg = GetRealRegister(ir, 1);
                    Emit(new Instructions.Movss(address, reg));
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
    
    public void GenCall(IrInstruction ir)
    {
        var label = ir.GetOperandAt<LabelOperand>(0).Label;
        
        switch (label)
        {
            case "print":
            {
                var type = ir.GetOperandAt<TypeOperand>(2).Type;
                GenPrint(type);
                break;
            }
            default:
                Emit(new Instructions.Call(label));
                break;
                
        }
    }
    
    public void GenPrint(ValueType type)
    {
        switch (type)
        {
            case ValueType.Int:
                Emit(new Instructions.Call(Generator.PrintIntLabel));
                break;
            case ValueType.Float:
                Emit(new Instructions.Call(Generator.PrintFloatLabel));
                break;
            case ValueType.Boolean:
                Emit(new Instructions.Call(Generator.PrintBoolLabel));
                break;
            case ValueType.String:
                Emit(new Instructions.Call(Generator.PrintLabel));
                break;
            // case ValueType.Double:
            //     break;
            // case ValueType.List:
            //     break;
            // case ValueType.Unknown:
            //     break;
            default:
                throw new NotImplementedException();
        }
        
        // NOTE: Print newline
        Emit(new Instructions.Mov(Registers.RDI, 10));
        Emit(new Instructions.Call(Generator.PrintCharLabel));
    }
    
    public void GenExit()
    {
        Emit(new Instructions.Call(Generator.StopRuntimeLabel));
        
        //TODO: This approach seems safer, though check later
        Emit(new Instructions.Mov(Registers.RAX, 0));
        // Emit(new Instructions.Leave());
        Emit(new Instructions.Ret());
        
        // // System call for exit
        // Emit(new Instructions.Mov(Registers.RAX,0x2000001));
        // // Exit code 0
        // Emit(new Instructions.Xor(Registers.RDI, Registers.RDI));
        // // Invoke operating system to exit
        // Emit(new Instructions.SysCall());
    }
}