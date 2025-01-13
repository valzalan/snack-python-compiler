using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public partial class InstructionBuilder
{
    public void Print(string value)
    {
        var label = $"strConst{Generator.StringConstants.Count}";
        Generator.StringConstants.Add(label, value);
        var constAddr = new MemoryLocation(label);
        Instructions.Add(new Instructions.Lea(Registers.RDI, constAddr));
        AddPrintInstructions();
    }

    public void Print(int value)
    {
        var addr = StoreVariable(value + 48);
        Instructions.Add(new Instructions.Lea(Registers.RDI, addr));
        AddPrintInstructions();
    }
    
    public void Print(MemoryLocation location, bool isInteger)
    {
        var register = LoadVariable(location);
        if (isInteger) Instructions.Add(new Instructions.Add(register, 48));
        var addr = StoreVariable(register);
        Instructions.Add(new Instructions.Lea(Registers.RDI, addr));
        AddPrintInstructions();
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
    
    public void AddPrintInstructions()
    {
        Instructions.Add(new Instructions.Sub(Registers.StackPointer_RSP, 8));
        // NOTE: Prints value stored in address stored in RDI register
        Instructions.Add(new Instructions.Call("_puts"));
        Instructions.Add(new Instructions.Add(Registers.StackPointer_RSP, 8));
    }
}