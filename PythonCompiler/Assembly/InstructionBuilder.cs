using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public class InstructionBuilder
{
    public Scope Scope = new();
    
    public List<Instruction> Instructions = [];

    public void AddInstructions(Assign assignNode)
    {
        //TODO: Handle multiple targets
        var targetName = (assignNode.Targets[0] as Name).Id;

        switch (assignNode.Value)
        {
            case Constant constant:
                //TODO: Other value types
                var value = ((IntConstant)constant.Value).IntValue;
                StoreLocalIntVariable(targetName, value);
                break;
            case Name name:
                var srcVariable = Scope.GetVariable(name.Id);
                StoreLocalIntVariable(targetName, srcVariable.Value);
                break;
            case BinOp binOp:
                AddInstructions(binOp, targetName);
                break;
            case Call call:
                AddInstructions(call);
                break;
            default:
                throw new NotImplementedException();
        }
    }

    public int GetNodeValue(Node node)
    {
        switch (node)
        {
            case Name name:
                return Scope.GetVariable(name.Id).Value;
            case Constant constant:
                var intConstant = constant.Value as IntConstant;
                return intConstant.IntValue;
            case BinOp binOp:
                return AddInstructions(binOp, Scope.NextTempVariableName);
            default:
                throw new NotImplementedException();
        }
    }

    public int AddInstructions(BinOp binOpNode, string targetName)
    {
        var resultValue = GetBinOpValue(binOpNode);
        StoreLocalIntVariable(targetName, resultValue);
        return resultValue;
    }

    public int GetBinOpValue(BinOp binOp)
    {
        var leftValue = GetNodeValue(binOp.Left);
        var rightValue = GetNodeValue(binOp.Right);
        switch (binOp.Operator)
        {
            case Add:
                return leftValue + rightValue;
            case Sub:
                return leftValue - rightValue;
            case Mult:
                return leftValue * rightValue;
            case Div:
                return leftValue / rightValue;
            case Mod:
                return leftValue % rightValue;
            default:
                throw new NotImplementedException();
        }
    }

    public void AddInstructions(Call callNode)
    {
        if (callNode.Func is Name name)
        {
            Instructions.Add(new Instructions.Call(name.Id));
        }
        else
        {
            throw new NotImplementedException();
        }
    }

    public void AddInstructions(Return returnNode)
    {
        if (returnNode.Value is IntConstant intConstant)
        {
            Instructions.Add(new Instructions.Mov(Registers.Return_RAX, intConstant.IntValue));
        }
        else if (returnNode.Value is BinOp binOp)
        {
            Instructions.Add(new Instructions.Mov(Registers.Return_RAX, GetBinOpValue(binOp)));
        }
        else if (returnNode.Value is not NoneConstant)
        {
            throw new NotImplementedException();
        }
    }
    
    public void StoreLocalIntVariable(string name, int value)
    {
        var int32Size = 4;
        
        //TODO: Check if needed for every stack addition
        // Make room for a 4-byte local variable
        // Instructions.Add(new Instructions.Sub(Registers.StackPointer_RSP, int32Size));
        
        var address = Scope.SetVariable(name, value);
        Instructions.Add(new Instructions.Mov(address, value));
    }

    public void LoadLocalIntVariable(Register destination, string name)
    {
        var address = Scope.GetVariable(name).Location;
        Instructions.Add(new Instructions.Mov(destination, address));
    }
    
    public void BeginStackFrame()
    {
        // Save the old base pointer
        Instructions.Add(new Instructions.Push(Registers.FramePointer_RBP));
        // Set the new base pointer
        Instructions.Add(new Instructions.Mov(Registers.FramePointer_RBP, Registers.StackPointer_RSP));
    }

    public void EndStackFrame()
    {
        // Clean up local variables
        Instructions.Add(new Instructions.Mov(Registers.StackPointer_RSP, Registers.FramePointer_RBP));
        // Restore the old base pointer
        Instructions.Add(new Instructions.Pop(Registers.FramePointer_RBP));
        // Return
        Instructions.Add(new Instructions.Ret());
    }
}