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
    
    private Dictionary<VirtualRegister, Register> _registerMap = new();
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
            foreach (var name in instr.GetNames())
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
            default:
                throw new NotImplementedException();
        }
    }
    
    private void GenConvert(IrConvert ir)
    {
        var dest = _registerMap[ir.DestReg];
        var src = _registerMap[ir.SrcReg];
        
        if (ir.DestReg.IsFloat)
        {
            Emit(new Instructions.Cvtsi2ss(dest, src));
        }
        else if (ir.SrcReg.IsFloat)
        {
            Emit(new Instructions.Cvttss2si(dest, src));
        }
    }

    public void GenAdd(IrAdd ir)
    {
        var leftReg = _registerMap[ir.LeftReg];
        var rightReg = _registerMap[ir.RightReg];
        var destReg = _registerMap[ir.DestReg];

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
        var leftReg = _registerMap[ir.LeftReg];
        var rightReg = _registerMap[ir.RightReg];
        var destReg = _registerMap[ir.DestReg];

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
        var leftReg = _registerMap[ir.LeftReg];
        var rightReg = _registerMap[ir.RightReg];
        var destReg = _registerMap[ir.DestReg];
        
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
        var leftReg = _registerMap[ir.LeftReg];
        var rightReg = _registerMap[ir.RightReg];
        var destReg = _registerMap[ir.DestReg];
        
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
    
    public void GenLoad(IrLoad irLoad)
    {
        var reg = _registerMap[irLoad.Destination];
        if (irLoad.Type == typeof(int))
        {
            if (irLoad.IsImmediate)
            {
                Emit(new Instructions.Mov(reg, Convert.ToInt32(irLoad.Value)));
            }
            else
            {
                var address = _memoryMap[irLoad.Name];
                Emit(new Instructions.Mov(reg, address));
            }
        }
        else if (irLoad.Type == typeof(float))
        {
            if (irLoad.IsImmediate)
            {
                var name = Context.GetTempVariableName();
                var floatData = Generator.AddFloatData(Convert.ToSingle(irLoad.Value), $"{Label.Name}_{name}");
                Emit(new Instructions.Pxor(reg, reg));
                Emit(new Instructions.Movss(reg, floatData.Address));
            }
            else
            {
                var address = _memoryMap[irLoad.Name];
                Emit(new Instructions.Pxor(reg, reg));
                Emit(new Instructions.Movss(reg, address));
            }
        }
        else if (irLoad.Type == typeof(string))
        {
            if (irLoad.IsImmediate)
            {
                var strConst = Generator.AddStringData((string) irLoad.Value, irLoad.Name);
                Context.AddVariable(strConst.Name, typeof(string), strConst.Address);
                var strAddr = strConst.Address;
                Emit(new Instructions.Lea(reg, strAddr));
            }
            else
            {
                throw new NotImplementedException();
            }
        }
        else if (irLoad.Type == typeof(bool))
        {
            if (irLoad.IsImmediate)
            {
                var boolVal = (bool) irLoad.Value;
                Emit(new Instructions.Mov(reg, boolVal ? 1 : 0));
            }
            else
            {
                var address = _memoryMap[irLoad.Name];
                Emit(new Instructions.Mov(reg, address));
            }
        }
    }

    public void GenStore(IrStore irStore)
    {
        var address = _memoryMap[irStore.Name];
        
        if (irStore.Type == typeof(int))
        {
            if (irStore.IsImmediate)
            {
                Emit(new Instructions.Mov(address, (int) irStore.Value));
            }
            else
            {
                var reg = _registerMap[irStore.Source];
                Emit(new Instructions.Mov(address, reg));
            }
        }
        else if (irStore.Type == typeof(float))
        {
            if (irStore.IsImmediate)
            {
                var name = Context.GetTempVariableName();
                var reg = _registerMap[irStore.Temp];
                var floatData = Generator.AddFloatData((float) irStore.Value, $"{Label.Name}_{name}");
                Emit(new Instructions.Pxor(reg, reg));
                Emit(new Instructions.Movss(reg, floatData.Address));
                Emit(new Instructions.Movss(address, reg));
            }
            else
            {
                var reg = _registerMap[irStore.Source];
                Emit(new Instructions.Movss(address, reg));
            }
        }
    }
    
    public void GenCall(IrCall call)
    {
        //TODO: Spill to stack
        for (var i = 0; i < call.Arguments.Count; i++)
        {
            var vreg = call.Arguments[i];
            var argReg = Registers.GetArgRegister(i, vreg.IsFloat);
            if (vreg.IsFloat)
            {
                Emit(new Instructions.Movss(argReg, _registerMap[vreg]));
            }
            else
            {
                Emit(new Instructions.Mov(argReg, _registerMap[vreg]));
            }
        }
        
        switch (call.FunctionName)
        {
            case "print":
            {
                GenPrint(call.Type);
                break;
            }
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