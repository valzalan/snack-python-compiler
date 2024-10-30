using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public class InstructionBuilder
{
    public InstructionBuilder(Scope scope)
    {
        Scope = scope;
    }

    public Scope Scope;
    
    public List<Instruction> Instructions = [];

    public void AddInstructions(Assign assignNode)
    {
        //TODO: Handle multiple targets
        var targetName = assignNode.Targets[0] as Name;
            
        if (assignNode.Value is Constant constant)
        {
            //TODO: Other value types
            var valueNode = constant.Value as IntConstant;
            StoreLocalIntVariable(targetName.Id, valueNode.IntValue);
        }
        
        if (assignNode.Value is Name srcName)
        {
            var srcVariable = Scope.GetVariable(srcName.Id);
            StoreLocalIntVariable(targetName.Id, srcVariable.Value);
        }

        //TODO: Assume binOp is always +
        if (assignNode.Value is BinOp binOpNode)
        {
            AddInstructions(binOpNode, targetName.Id);
        }
        
        throw new NotImplementedException();
    }

    public void AddInstructions(BinOp binOpNode, string targetName)
    {
        if (binOpNode.Left is IntConstant left && binOpNode.Right is IntConstant right)
        {
            StoreLocalIntVariable(targetName, left.IntValue + right.IntValue);
        }
        
        if (binOpNode.Right is Name rightName)
        {
            // var src = Scope.LocalVariables[rightName.Id].Location;
            // Instructions.Add(new Instructions.Add(dest, src));
        }
        else if (binOpNode.Right is IntConstant rightConstant)
        {
            // Instructions.Add(new Instructions.Add(dest, rightConstant.IntValue));
        }
    }

    public void AddBinOpInstructions(Name nameNode, IntConstant constant)
    {
        //TODO: Check if available
        var destRegister = Registers.R12;
        LoadLocalIntVariable(destRegister, nameNode.Id);
        Instructions.Add(new Instructions.Add(destRegister, constant.IntValue));
    }
    
    public void AddBinOpInstructions(Name firstName, Name secondName)
    {
        //TODO: Check if available
        var destRegister1 = Registers.R12;
        var destRegister2 = Registers.R13;

        LoadLocalIntVariable(destRegister1, firstName.Id);
        LoadLocalIntVariable(destRegister2, secondName.Id);
        Instructions.Add(new Instructions.Add(destRegister1, destRegister2));
    }

    public void AddInstructions(Call callNode)
    {
        // Needed?: mov     eax, 0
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
        else
        {
            throw new NotImplementedException();
        }
        Instructions.Add(new Instructions.Ret());
    }
    
    public void StoreLocalIntVariable(string name, int value)
    {
        var int32Size = 4;
        
        // Make room for a 4-byte local variable
        Instructions.Add(new Instructions.Sub(Registers.StackPointer_RSP, int32Size));
        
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