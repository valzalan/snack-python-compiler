using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public partial class InstructionBuilder
{
    public void Print(string value)
    {
        var label = $"strConst{Generator.StringConstants.Count}";
        Generator.StringConstants.Add(label, value);
        var constAddr = new MemoryLocation(label);
        AddPrintInstructions(constAddr);
    }

    public void Print(int value)
    {
        var addr = Scope.StoreIntVariable(Instructions, value + 48);
        AddPrintInstructions(addr);
    }
    
    public void Print(MemoryLocation location, bool isInteger)
    {
        var register = Scope.LoadIntVariable(Instructions, location);
        if (isInteger) Instructions.Add(new Instructions.Add(register, 48));
        AddPrintInstructions(register);
        Scope.FreeRegister(register);
    }

    public void Print(Call callNode)
    {
        var printArgNode = callNode.Args[0];
        if (printArgNode is Constant constNode)
        {
            if (constNode.Value is StringConstant strConst)
            {
                Print(strConst.StringValue);
            }
            else if (constNode.Value is IntConstant intConst)
            {
                Print(intConst.IntValue);
            }
        }
        else if (printArgNode is Name argName)
        {
            Print(Scope.GetVariableAddress(argName.Id), true);
        }
    }
    
    public void AddPrintInstructions(Location address)
    {
        Instructions.Add(new Instructions.Sub(Registers.StackPointer_RSP, 8));
        //TODO: Print stored value
        // if (address is MemoryLocation memoryLocation)
        // {
        //     Instructions.Add(new Instructions.Lea(Registers.RDI, memoryLocation));
        // }
        // else if (address is Register register)
        // {
        //     Instructions.Add(new Instructions.Mov(Registers.RDI, register));
        // }
        Instructions.Add(new Instructions.Lea(Registers.RDI, address));
        Instructions.Add(new Instructions.Call("_puts"));
        Instructions.Add(new Instructions.Add(Registers.StackPointer_RSP, 8));
    }
}