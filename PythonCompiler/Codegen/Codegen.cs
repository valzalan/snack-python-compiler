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
    
    public void Emit(Instruction instruction)
    {
        Lines.Add(instruction.ToString());
    }

    public void Emit(Label label)
    {
        Lines.Add(label.ToString());
    }
    
    public List<Subroutine> Subroutines = [];
    
    public List<Subroutine> ConvertToSubroutines()
    {
        var result = new List<Subroutine>();
        result.Add(new Subroutine(Label, Lines));
        result.AddRange(Subroutines);
        return result;
    }
    
    public void MapNamesToAddresses()
    {
        foreach (var instr in IrInstructions)
        {
            foreach (var name in instr.GetSymbolNames())
            {
                if (!_memoryMap.ContainsKey(name))
                {
                    var address = Context.SetVariable(instr.Type, name).Address;
                    _memoryMap.Add(name, address);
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
        
        // Emit(new Instructions.Call(Generator.RuntimeLabel));
        
        foreach (var instr in IrInstructions)
        {
            Generate(instr);
        }
    }

    public void Generate(IrInstruction irInstruction)
    {
        switch (irInstruction)
        {
            case IrLoad irLoad:
                GenLoad(irLoad);
                break;
            case IrStore irStore:
                GenStore(irStore);
                break;
            case IrConvert irConvert:
                GenConvert(irConvert);
                break;
            case IrCall irCall:
                GenCall(irCall);
                break;
            case IrAdd irAdd:
                GenAdd(irAdd);
                break;
            case IrSub irSub:
                GenSub(irSub);
                break;
            case IrMult irMult:
                GenMult(irMult);
                break;
            case IrDiv irDiv:
                GenDiv(irDiv);
                break;
            case IrMod irMod:
                GenMod(irMod);
                break;
            case IrBitAnd irBitAnd:
                GenBitAnd(irBitAnd);
                break;
            case IrBitOr irBitOr:
                GenBitOr(irBitOr);
                break;
            case IrBitXor irBitXor:
                GenBitXor(irBitXor);
                break;
            case IrLshift irLshift:
                GenLshift(irLshift);
                break;
            case IrRshift irRshift:
                GenRshift(irRshift);
                break;
            case IrNeg irNeg:
                GenNeg(irNeg);
                break;
            case IrNot irNot:
                GenNot(irNot);
                break;
            case IrInvert irInvert:
                GenInvert(irInvert);
                break;
            case IrAnd irAnd:
                GenAnd(irAnd);
                break;
            case IrOr irOr:
                GenOr(irOr);
                break;
            case IrCompare irCompare:
                GenCompare(irCompare);
                break;
            case IrJump irJump:
                GenJump(irJump);
                break;
            case IrJumpIfNotEqual irJne:
                GenJne(irJne);
                break;
            case IrJumpIfEqual irJe:
                GenJe(irJe);
                break;
            case IrJumpIfGreaterOrEqual irJge:
                GenJge(irJge);
                break;
            case IrJumpIfGreater irJg:
                GenJg(irJg);
                break;
            case IrJumpIfLessOrEqual irJle:
                GenJle(irJle);
                break;
            case IrJumpIfLess irJl:
                GenJl(irJl);
                break;
            case IrLabel irLabel:
                GenLabel(irLabel);
                break;
            default:
                throw new NotImplementedException();
        }
    }

    private void GenLabel(IrLabel irLabel)
    {
        Emit(new Label(irLabel.Name));
    }

    private void GenJl(IrJumpIfLess ir)
    {
        var label = ir.Label;
        Emit(new Instructions.JumpIfLess(new Label(label.Name)));
    }

    private void GenJle(IrJumpIfLessOrEqual ir)
    {
        var label = ir.Label;
        Emit(new Instructions.JumpIfLessOrEqual(new Label(label.Name)));
    }

    private void GenJg(IrJumpIfGreater ir)
    {
        var label = ir.Label;
        Emit(new Instructions.JumpIfGreater(new Label(label.Name)));
    }

    private void GenJge(IrJumpIfGreaterOrEqual ir)
    {
        var label = ir.Label;
        Emit(new Instructions.JumpIfGreaterOrEqual(new Label(label.Name)));
    }

    private void GenJe(IrJumpIfEqual ir)
    {
        var label = ir.Label;
        Emit(new Instructions.JumpIfEqual(new Label(label.Name)));
    }

    private void GenJne(IrJumpIfNotEqual ir)
    {
        var label = ir.Label;
        Emit(new Instructions.JumpIfNotEqual(new Label(label.Name)));
    }

    private void GenJump(IrJump ir)
    {
        var label = ir.Label;
        Emit(new Instructions.Jump(new Label(label.Name)));
    }

    private void GenCompare(IrCompare ir)
    {
        var leftReg = _registerMap[ir.LeftReg.Name];
        if (ir.Type == typeof(int))
        {
            if (ir.RightReg != null)
            {
                var rightReg = _registerMap[ir.RightReg.Name];
                Emit(new Instructions.Cmp(leftReg, rightReg));
            }
            else
            {
                Emit(new Instructions.Cmp(leftReg, ir.Immediate));
            }
        }
        else if (ir.Type == typeof(float))
        {
            //TODO: Immediate float value could be in IrCompare?
            var rightReg = _registerMap[ir.RightReg.Name];
            Emit(new Instructions.Comiss(leftReg, rightReg));
        }
    }

    private void GenOr(IrOr ir)
    {
        var leftReg = _registerMap[ir.LeftReg.Name];
        var rightReg = _registerMap[ir.RightReg.Name];
        var destReg = _registerMap[ir.DestReg.Name];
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
    
    private void GenAnd(IrAnd ir)
    {
        var leftReg = _registerMap[ir.LeftReg.Name];
        var rightReg = _registerMap[ir.RightReg.Name];
        var destReg = _registerMap[ir.DestReg.Name];
        Emit(new Instructions.And(leftReg, rightReg));
        Emit(new Instructions.Mov(destReg, leftReg));
    }

    private void GenRshift(IrRshift ir)
    {
        var leftReg = _registerMap[ir.LeftReg.Name];
        var rightReg = _registerMap[ir.RightReg.Name];
        var destReg = _registerMap[ir.DestReg.Name];
        Emit(new Instructions.Mov(Registers.RCX, rightReg));
        Emit(new Instructions.Sar(leftReg));
        Emit(new Instructions.Mov(destReg, leftReg));
    }

    private void GenLshift(IrLshift ir)
    {
        var leftReg = _registerMap[ir.LeftReg.Name];
        var rightReg = _registerMap[ir.RightReg.Name];
        var destReg = _registerMap[ir.DestReg.Name];
        Emit(new Instructions.Mov(Registers.RCX, rightReg));
        Emit(new Instructions.Sal(leftReg));
        Emit(new Instructions.Mov(destReg, leftReg));
    }

    private void GenBitXor(IrBitXor ir)
    {
        var leftReg = _registerMap[ir.LeftReg.Name];
        var rightReg = _registerMap[ir.RightReg.Name];
        var destReg = _registerMap[ir.DestReg.Name];
        Emit(new Instructions.Xor(leftReg, rightReg));
        Emit(new Instructions.Mov(destReg, leftReg));
    }

    private void GenBitOr(IrBitOr ir)
    {
        var leftReg = _registerMap[ir.LeftReg.Name];
        var rightReg = _registerMap[ir.RightReg.Name];
        var destReg = _registerMap[ir.DestReg.Name];
        Emit(new Instructions.Or(leftReg, rightReg));
        Emit(new Instructions.Mov(destReg, leftReg));
    }

    private void GenBitAnd(IrBitAnd ir)
    {
        var leftReg = _registerMap[ir.LeftReg.Name];
        var rightReg = _registerMap[ir.RightReg.Name];
        var destReg = _registerMap[ir.DestReg.Name];
        Emit(new Instructions.And(leftReg, rightReg));
        Emit(new Instructions.Mov(destReg, leftReg));
    }

    private void GenMod(IrMod ir)
    {
        var leftReg = _registerMap[ir.LeftReg.Name];
        var rightReg = _registerMap[ir.RightReg.Name];
        var destReg = _registerMap[ir.DestReg.Name];
        
        if (ir.Type == typeof(int))
        {
            Emit(new Instructions.Mov(Registers.RAX, leftReg));
            Emit(new Instructions.Cdq());
            Emit(new Instructions.Idiv(rightReg));
            Emit(new Instructions.Mov(destReg, Registers.RDX));
        }
        else if (ir.Type == typeof(float))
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

    private void GenInvert(IrInvert ir)
    {
        var reg = _registerMap[ir.Register.Name];
        Emit(new Instructions.Not(reg));
    }

    private void GenNot(IrNot ir)
    {
        var reg = _registerMap[ir.Register.Name];
        var tempReg = _registerMap[ir.TempReg.Name];
        // Mask
        Emit(new Instructions.Mov(tempReg, 1));
        Emit(new Instructions.Xor(reg, tempReg));
    }

    private void GenNeg(IrNeg ir)
    {
        var reg = _registerMap[ir.Register.Name];
        if (ir.Type == typeof(int))
        {
            Emit(new Instructions.Neg(reg));
        }
        else if (ir.Type == typeof(float))
        {
            var tempReg = _registerMap[ir.TempReg.Name];
            Emit(new Instructions.Movss(tempReg, Generator.SignBitMask32.Address));
            Emit(new Instructions.Xorps(reg, tempReg));
        }
    }

    private void GenConvert(IrConvert ir)
    {
        var dest = _registerMap[ir.DestReg.Name];
        var src = _registerMap[ir.SrcReg.Name];
        
        if (ir.SrcType == typeof(int) && ir.DestType == typeof(float))
        {
            Emit(new Instructions.Cvtsi2ss(dest, src));
        }
        else if (ir.SrcType == typeof(int) && ir.DestType == typeof(double))
        {
            Emit(new Instructions.Cvtsi2sd(dest, src));
        }
        else if (ir.SrcType == typeof(float) && ir.DestType == typeof(int))
        {
            Emit(new Instructions.Cvttss2si(dest, src));
        }
        else if (ir.SrcType == typeof(float) && ir.DestType == typeof(double))
        {
            Emit(new Instructions.Cvtss2sd(dest, src));
        }
        else if (ir.SrcType == typeof(double) && ir.DestType == typeof(int))
        {
            Emit(new Instructions.Cvtsd2si(dest, src));
        }
        else if (ir.SrcType == typeof(double) && ir.DestType == typeof(float))
        {
            Emit(new Instructions.Cvtsd2ss(dest, src));
        }
        else
        {
            throw new NotImplementedException();
        }
    }

    public void GenAdd(IrAdd ir)
    {
        var leftReg = _registerMap[ir.LeftReg.Name];
        var rightReg = _registerMap[ir.RightReg.Name];
        var destReg = _registerMap[ir.DestReg.Name];

        if (ir.Type == typeof(int))
        {
            Emit(new Instructions.Add(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Mov(destReg, leftReg));
        }
        else if (ir.Type == typeof(float))
        {
            Emit(new Instructions.Addss(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Movss(destReg, leftReg));
        }
    }
    
    public void GenSub(IrSub ir)
    {
        var leftReg = _registerMap[ir.LeftReg.Name];
        var rightReg = _registerMap[ir.RightReg.Name];
        var destReg = _registerMap[ir.DestReg.Name];

        if (ir.Type == typeof(int))
        {
            Emit(new Instructions.Sub(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Mov(destReg, leftReg));
        }
        else if (ir.Type == typeof(float))
        {
            Emit(new Instructions.Subss(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Movss(destReg, leftReg));
        }
    }
    
    public void GenMult(IrMult ir)
    {
        var leftReg = _registerMap[ir.LeftReg.Name];
        var rightReg = _registerMap[ir.RightReg.Name];
        var destReg = _registerMap[ir.DestReg.Name];
        
        if (ir.Type == typeof(int))
        {
            Emit(new Instructions.Imul(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Mov(destReg, leftReg));
        }
        else if (ir.Type == typeof(float))
        {
            Emit(new Instructions.Mulss(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Movss(destReg, leftReg));
        }
    }
    
    public void GenDiv(IrDiv ir)
    {
        var leftReg = _registerMap[ir.LeftReg.Name];
        var rightReg = _registerMap[ir.RightReg.Name];
        var destReg = _registerMap[ir.DestReg.Name];
        
        if (ir.Type == typeof(int))
        {
            Emit(new Instructions.Mov(Registers.RAX, leftReg));
            Emit(new Instructions.Cdq());
            Emit(new Instructions.Idiv(rightReg));
            Emit(new Instructions.Mov(destReg, Registers.RAX));
        }
        else if (ir.Type == typeof(float))
        {
            Emit(new Instructions.Divss(leftReg, rightReg));
            if(!leftReg.Equals(destReg)) Emit(new Instructions.Movss(destReg, leftReg));
        }
    }
    
    public void GenLoad(IrLoad ir)
    {
        var reg = _registerMap[ir.Destination.Name];
        if (ir.Type == typeof(int))
        {
            if (ir.IsImmediate)
            {
                Emit(new Instructions.Mov(reg, Convert.ToInt32(ir.Value)));
            }
            else
            {
                var address = _memoryMap[ir.Name];
                Emit(new Instructions.Mov(reg, address));
            }
        }
        else if (ir.Type == typeof(float))
        {
            if (ir.IsImmediate)
            {
                var name = Context.GetTempVariableName();
                var floatData = Generator.AddFloatData(Convert.ToSingle(ir.Value), $"{Label.Name}_{name}");
                Emit(new Instructions.Pxor(reg, reg));
                Emit(new Instructions.Movss(reg, floatData.Address));
            }
            else
            {
                var address = _memoryMap[ir.Name];
                Emit(new Instructions.Pxor(reg, reg));
                Emit(new Instructions.Movss(reg, address));
            }
        }
        else if (ir.Type == typeof(string))
        {
            if (ir.IsImmediate)
            {
                var strConst = Generator.AddStringData((string) ir.Value, ir.Name);
                Context.AddVariable(strConst.Name, typeof(string), strConst.Address);
                var strAddr = strConst.Address;
                Emit(new Instructions.Lea(reg, strAddr));
            }
            else
            {
                throw new NotImplementedException();
            }
        }
        else if (ir.Type == typeof(bool))
        {
            if (ir.IsImmediate)
            {
                var boolVal = (bool) ir.Value;
                Emit(new Instructions.Mov(reg, boolVal ? 1 : 0));
            }
            else
            {
                var address = _memoryMap[ir.Name];
                Emit(new Instructions.Mov(reg, address));
            }
        }
        else
        {
            throw new NotImplementedException();
        }
    }

    public void GenStore(IrStore ir)
    {
        var address = _memoryMap[ir.Name];
        
        if (ir.Type == typeof(int))
        {
            if (ir.IsImmediate)
            {
                Emit(new Instructions.Mov(address, (int) ir.Value));
            }
            else
            {
                var reg = _registerMap[ir.Source.Name];
                Emit(new Instructions.Mov(address, reg));
            }
        }
        else if (ir.Type == typeof(bool))
        {
            if (ir.IsImmediate)
            {
                var boolVal = (bool) ir.Value;
                Emit(new Instructions.Mov(address, boolVal ? 1 : 0));
            }
            else
            {
                var reg = _registerMap[ir.Source.Name];
                Emit(new Instructions.Mov(address, reg));
            }
        }
        else if (ir.Type == typeof(float))
        {
            if (ir.IsImmediate)
            {
                var name = Context.GetTempVariableName();
                var reg = _registerMap[ir.Temp.Name];
                var floatData = Generator.AddFloatData((float) ir.Value, $"{Label.Name}_{name}");
                //TODO: Is pxor really necessary?
                Emit(new Instructions.Pxor(reg, reg));
                Emit(new Instructions.Movss(reg, floatData.Address));
                Emit(new Instructions.Movss(address, reg));
            }
            else
            {
                var reg = _registerMap[ir.Source.Name];
                Emit(new Instructions.Movss(address, reg));
            }
        }
        else
        {
            throw new NotImplementedException();
        }
    }
    
    public void GenCall(IrCall call)
    {
        //TODO: Spill to stack
        for (var i = 0; i < call.Arguments.Count; i++)
        {
            var vreg = call.Arguments[i];
            //TODO: Should not get registers here, declare the usage in ir instead for reg alloc to work properly
            var argReg = Registers.GetArgRegister(i, vreg.IsFloat);
            if (vreg.IsFloat)
            {
                Emit(new Instructions.Movss(argReg, _registerMap[vreg.Name]));
            }
            else
            {
                Emit(new Instructions.Mov(argReg, _registerMap[vreg.Name]));
            }
        }
        
        switch (call.FunctionName)
        {
            case "print":
                GenPrint(call.Type);
                break;
            default:
                Emit(new Instructions.Call(call.FunctionName));
                break;
                
        }
    }
    
    public void GenPrint(Type type)
    {
        if (type == typeof(int))
        {
            Emit(new Instructions.Call(Generator.PrintIntLabel));
        }
        else if(type == typeof(bool))
        {
            Emit(new Instructions.Call(Generator.PrintBoolLabel));
        }
        else if (type == typeof(float))
        {
            Emit(new Instructions.Call(Generator.PrintFloatLabel));
        }
        else if (type == typeof(string))
        {
            Emit(new Instructions.Call(Generator.PrintLabel));
        }
        
        // NOTE: Print newline
        Emit(new Instructions.Mov(Registers.RDI, 10));
        Emit(new Instructions.Call(Generator.PrintCharLabel));
    }
    
    public void GenExit()
    {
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