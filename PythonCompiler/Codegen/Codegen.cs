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
        var vreg = ir.GetRegister(pos);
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
        foreach (var instr in IrInstructions)
        {
            foreach (var operand in instr.Operands)
            {
                if (operand is NameOperand n && !_memoryMap.ContainsKey(n.Name))
                {
                    var type = instr.GetTypeOperand(0);
                    var address = Context.SetVariable(type, n.Name).Address;
                    _memoryMap.Add(n.Name, address);
                }
            }
        }
    }

    private List<IrInstruction> IrInstructions = [];

    public void ProcessIr(List<IrInstruction> irInstructions)
    {
        IrInstructions = irInstructions;
        _registerMap = RegisterAllocator.Allocate(Context, irInstructions);
        MapNamesToAddresses();
        
        Emit(new Instructions.Call(Generator.StartRuntimeLabel));
        
        foreach (var instr in IrInstructions)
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
                Emit(new Instructions.Jump(ir.GetLabel()));
                break;
            case Operation.JumpIfEqual:
                Emit(new Instructions.JumpIfEqual(ir.GetLabel()));
                break;
            case Operation.JumpIfNotEqual:
                Emit(new Instructions.JumpIfNotEqual(ir.GetLabel()));
                break;
            case Operation.JumpIfGreater:
                Emit(new Instructions.JumpIfGreater(ir.GetLabel()));
                break;
            case Operation.JumpIfGreaterOrEqual:
                Emit(new Instructions.JumpIfGreaterOrEqual(ir.GetLabel()));
                break;
            case Operation.JumpIfLess:
                Emit(new Instructions.JumpIfLess(ir.GetLabel()));
                break;
            case Operation.JumpIfLessOrEqual:
                Emit(new Instructions.JumpIfLessOrEqual(ir.GetLabel()));
                break;
            case Operation.Label:
                Emit(new Label(ir.GetLabel()));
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
        var dest = GetRealRegister(ir, 0);
        var src = GetRealRegister(ir, 1);
        var type = ir.GetTypeOperand();

        if (type == ValueType.Int)
        { 
            Emit(new Instructions.Mov(dest, src));
        }
        else if (type == ValueType.Float)
        {
            Emit(new Instructions.Movss(dest, src));
        }
    }

    private void GenCompare(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var type = ir.GetTypeOperand();
        
        if (type == ValueType.Int)
        {
            if(ir.IsRegisterAt(1))
            {
                var rightReg = GetRealRegister(ir, 1);
                Emit(new Instructions.Cmp(leftReg, rightReg));
            }
            else if(ir.IsImmediateAt(1))
            {
                Emit(new Instructions.Cmp(leftReg, ir.GetImmediateAt<int>(0)));
            }
            else
            {
                throw new NotImplementedException();
            }
        }
        else if (type == ValueType.Float)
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

        var type = ir.GetTypeOperand();
        
        if (type == ValueType.Int)
        {
            Emit(new Instructions.Mov(Registers.RAX, leftReg));
            Emit(new Instructions.Cdq());
            Emit(new Instructions.Idiv(rightReg));
            Emit(new Instructions.Mov(destReg, Registers.RDX));
        }
        else if (type == ValueType.Float)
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
        var type = ir.GetTypeOperand();
        
        if (type == ValueType.Int)
        {
            Emit(new Instructions.Neg(reg));
        }
        else if (type == ValueType.Float)
        {
            var tempReg = GetRealRegister(ir, 1);

            Emit(new Instructions.Movss(tempReg, Generator.SignBitMask32.Address));
            Emit(new Instructions.Xorps(reg, tempReg));
        }
    }

    private void GenConvert(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);
        var rightReg = GetRealRegister(ir, 1);

        //TODO: ABSOLUTE POSITIONS!
        var leftType = ir.GetTypeOperand(0);
        var rightType = ir.GetTypeOperand(1);
        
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

        var type = ir.GetTypeOperand(0);
        
        if (type == ValueType.Int)
        {
            Emit(new Instructions.Add(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Mov(destReg, leftReg));
        }
        else if (type == ValueType.Float)
        {
            Emit(new Instructions.Addss(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Movss(destReg, leftReg));
        }
    }
    
    public void GenSub(IrInstruction ir)
    {
        var leftReg = GetRealRegister(ir, 0);

        var type = ir.GetTypeOperand(0);
        
        if (type == ValueType.Int)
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
                Emit(new Instructions.Sub(leftReg, ir.GetImmediateAt<int>(0)));
                var destReg = GetRealRegister(ir, 1);
                if(!leftReg.Equals(destReg)) Emit(new Instructions.Mov(destReg, leftReg));
            }
        }
        else if (type == ValueType.Float)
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

        var type = ir.GetTypeOperand(0);
        
        if (type == ValueType.Int)
        {
            Emit(new Instructions.Imul(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Mov(destReg, leftReg));
        }
        else if (type == ValueType.Float)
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

        var type = ir.GetTypeOperand(0);
        
        if (type == ValueType.Int)
        {
            Emit(new Instructions.Mov(Registers.RAX, leftReg));
            Emit(new Instructions.Cdq());
            Emit(new Instructions.Idiv(rightReg));
            Emit(new Instructions.Mov(destReg, Registers.RAX));
        }
        else if (type == ValueType.Float)
        {
            Emit(new Instructions.Divss(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Movss(destReg, leftReg));
        }
    }
    
    public void GenLoad(IrInstruction ir)
    {
        var reg = GetRealRegister(ir, 0);
        var value = ir.Operands[1];
        var type = ir.GetTypeOperand(0);
        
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
                var name = Context.GetTempVariableName();
                var floatData = Generator.AddFloatData(imm.Value, $"{Label.Name}_{name}");
                Emit(new Instructions.Pxor(reg, reg));
                Emit(new Instructions.Movss(reg, floatData.Address));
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
                var strConst = Generator.AddStringData(imm.Value);
                Context.AddVariable(strConst.Name, ValueType.String, strConst.Address);
                var strAddr = strConst.Address;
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
            else
            {
                var name = ir.GetName(0);
                var address = _memoryMap[name];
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
        var address = _memoryMap[ir.GetName(0)];
        var type = ir.GetTypeOperand(0);
        var value = ir.Operands[1];
        
        if (type == ValueType.Int)
        {
            if (value is ImmediateOperand<int> imm)
            {
                Emit(new Instructions.Mov(address, imm.Value));
            }
            else
            {
                var reg = GetRealRegister(ir, 0);
                Emit(new Instructions.Mov(address, reg));
            }
        }
        else if (type == ValueType.Boolean)
        {
            if (value is ImmediateOperand<bool> imm)
            {
                var intVal = imm.Value ? 1 : 0;
                Emit(new Instructions.Mov(address, intVal));
            }
            else
            {
                var reg = GetRealRegister(ir, 0);
                Emit(new Instructions.Mov(address, reg));
            }
        }
        else if (type == ValueType.Float)
        {
            if (value is ImmediateOperand<float> imm)
            {
                var name = Context.GetTempVariableName();
                var reg = GetRealRegister(ir, 0);
                var floatData = Generator.AddFloatData(imm.Value, $"{Label.Name}_{name}");
                //TODO: Is pxor really necessary?
                Emit(new Instructions.Pxor(reg, reg));
                Emit(new Instructions.Movss(reg, floatData.Address));
                Emit(new Instructions.Movss(address, reg));
            }
            else
            {
                var reg = GetRealRegister(ir, 0);
                Emit(new Instructions.Movss(address, reg));
            }
        }
        else
        {
            throw new NotImplementedException();
        }
    }
    
    public void GenCall(IrInstruction ir)
    {
        var type = ir.GetTypeOperand(0);
        var name = ir.GetName();
        
        switch (name)
        {
            case "print":
                GenPrint(type);
                break;
            default:
                Emit(new Instructions.Call(name));
                break;
                
        }
    }
    
    public void GenPrint(ValueType type)
    {
        if (type == ValueType.Int)
        {
            Emit(new Instructions.Call(Generator.PrintIntLabel));
        }
        else if(type == ValueType.Boolean)
        {
            Emit(new Instructions.Call(Generator.PrintBoolLabel));
        }
        else if (type == ValueType.Float)
        {
            Emit(new Instructions.Call(Generator.PrintFloatLabel));
        }
        else if (type == ValueType.String)
        {
            Emit(new Instructions.Call(Generator.PrintLabel));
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