using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public class InstructionBuilder
{
    public InstructionBuilder()
    {
        Scope = new Scope();
    }

    public InstructionBuilder(Scope scope)
    {
        Scope = scope;
    }

    public Scope Scope;
    
    public List<Instruction> Instructions = [];

    //TODO:
    public void AddInstructions(For forNode)
    {
        int rangeStart = 0;
        int rangeEnd = 0;
        
        if (forNode.Iter is Call call)
        {
            if (call.Func is Name funcName)
            {
                //TODO: implement other range configurations
                if (funcName.Id == "range")
                {
                    rangeStart = ((IntConstant) ((Constant) call.Args[0]).Value).IntValue; 
                    rangeEnd = ((IntConstant) ((Constant) call.Args[1]).Value).IntValue;
                    Instructions.Add(new Instructions.Mov(Registers.R15, 0));
                }
            }
        }
        
        if (forNode.Target is Name name)
        {
            // var loopVarAddr = StoreLocalIntVariable(name.Id, rangeStart);
            var builder = new InstructionBuilder(Scope);
            builder.AddInstructions(forNode.Body);
            var forLabel = AddNewLoopSubroutine(builder.Instructions/*, loopVarAddr*/);
            Instructions.Add(new Instructions.Jump(forLabel));
        }
    }
    
    //TODO:
    public string AddNewLoopSubroutine(List<Instruction> loopInstructions/*, Location loopVariableAddress*/)
    {
        var label = $".Loop{LoopSubroutines.Count}";
        var reg = Scope.ReserveNextRegister();
        // loopInstructions.Add(new Instructions.Mov(reg, loopVariableAddress));
        //TODO: Decrement for reverse order?
        // loopInstructions.Add(new Instructions.Add(reg, 1));
        // loopInstructions.Add(new Instructions.Mov(loopVariableAddress, reg));
        loopInstructions.Add(new Instructions.Compare(Registers.R15, 3));
        loopInstructions.Add(new Instructions.JumpIfEqual(Generator.ExitPointLabel));
        loopInstructions.Add(new Instructions.Add(Registers.R15, 1));
        loopInstructions.Add(new Instructions.Jump(label));
        var subroutine = new Subroutine(label, loopInstructions);
        LoopSubroutines.Add(subroutine);
        return label;
    }

    public void AddExitInstructions()
    {
        // System call for exit
        Instructions.Add(new Instructions.Mov(Registers.Return_RAX, 0x02000001));
        // Exit code 0
        Instructions.Add(new Instructions.Xor(Registers.RDI, Registers.RDI));
        // Invoke operating system to exit
        Instructions.Add(new Instructions.SysCall());
    }
    
    public void AddInstructions(If ifNode)
    {
        //TODO: Other Test node types?
        if (ifNode.Test is Compare compare)
        {
            var loadAddrs = LoadCompareValues(compare);
            Instructions.Add(new Instructions.Compare(loadAddrs.Item1, loadAddrs.Item2));
            
            var builder = new InstructionBuilder(Scope);
            builder.AddInstructions(ifNode.Body);
            var ifLabel = AddNewIfSubroutine(builder.Instructions);
            
            //TODO: Handle multiple operators
            switch (compare.Operators[0])
            {
                case Eq:
                    Instructions.Add(new Instructions.JumpIfEqual(ifLabel));
                    break;
                case NotEq:
                    Instructions.Add(new Instructions.JumpIfNotEqual(ifLabel));
                    break;
                case Lt:
                    Instructions.Add(new Instructions.JumpIfLess(ifLabel));
                    break;
                case LtE:
                    Instructions.Add(new Instructions.JumpIfLessOrEqual(ifLabel));
                    break;
                case Gt:
                    Instructions.Add(new Instructions.JumpIfGreater(ifLabel));
                    break;
                case GtE:
                    Instructions.Add(new Instructions.JumpIfGreaterOrEqual(ifLabel));
                    break;
                default:
                    throw new NotImplementedException();
            }
        }
    }
    
    public Tuple<Register, Register> LoadCompareValues(Compare compare)
    {
        var leftReg = LoadNodeValue(compare.Left);
        var rightReg = LoadNodeValue(compare.Comparators[0]);
        return new Tuple<Register, Register>(leftReg, rightReg);
    }

    public string AddNewIfSubroutine(List<Instruction> instructions)
    {
        var label = $".LocalIf{LocalIfSubroutines.Count}";
        var subroutine = new Subroutine(label, instructions);
        LocalIfSubroutines.Add(subroutine);
        return label;
    }

    public void AddInstructions(List<Node> nodes)
    {
        foreach (var node in nodes)
        {
            AddInstruction(node);
        }
    }

    public void AddInstruction(Node node)
    {
        switch (node)
        {
            case Call call:
                AddInstructions(call);
                break;
            case Assign assign:
                AddInstructions(assign);
                break;
            case If ifNode:
                AddInstructions(ifNode);
                break;
            case Return ret:
                AddInstructions(ret);
                break;
            default:
                throw new NotImplementedException();
        }
    }
    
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
                var srcAddress = Scope.GetVariableAddress(name.Id);
                StoreLocalIntVariable(targetName, srcAddress);
                break;
            case BinOp binOp:
                var resultReg = AddInstructions(binOp, targetName);
                Scope.FreeRegister(resultReg);
                break;
            case Call call:
                AddInstructions(call);
                break;
            default:
                throw new NotImplementedException();
        }
    }

    public Register AddInstructions(BinOp binOpNode, string targetName)
    {
        var resultReg = LoadBinOpValue(binOpNode);
        StoreLocalIntVariable(targetName, resultReg);
        return resultReg;
    }

    public Register LoadBinOpValue(BinOp binOp)
    {
        var leftReg = LoadNodeValue(binOp.Left);
        var rightReg = LoadNodeValue(binOp.Right);
        
        switch (binOp.Operator)
        {
            case Add:
                Instructions.Add(new Instructions.Add(leftReg, rightReg));
                Scope.FreeRegister(rightReg);
                break;
            case Sub:
                Instructions.Add(new Instructions.Sub(leftReg, rightReg));
                Scope.FreeRegister(rightReg);
                break;
            //TODO:
            // case Mult:
            //     return leftValue * rightValue;
            // case Div:
            //     return leftValue / rightValue;
            // case Mod:
            //     return leftValue % rightValue;
            default:
                throw new NotImplementedException();
        }

        return leftReg;
    }
    
    public Register LoadNodeValue(Node node)
    {
        //TODO: Dangling for BinOp case?
        var loadAddr = Scope.ReserveNextRegister();
        
        switch (node)
        {
            case Name name:
                LoadLocalIntVariable(loadAddr, name.Id);
                return loadAddr;
            case Constant constant:
                var intConstant = constant.Value as IntConstant;
                Instructions.Add(new Instructions.Mov(loadAddr, intConstant.IntValue));
                return loadAddr;
            case BinOp binOp:
                return AddInstructions(binOp, Scope.NextTempVariableName);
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
            Instructions.Add(new Instructions.Mov(Registers.Return_RAX, LoadBinOpValue(binOp)));
        }
        else if (returnNode.Value is not NoneConstant)
        {
            throw new NotImplementedException();
        }
    }
    
    public void StoreLocalIntVariable(string name, int value)
    {
        //TODO: Check if needed for every stack addition
        // var int32Size = 4;
        // Make room for a 4-byte local variable
        // Instructions.Add(new Instructions.Sub(Registers.StackPointer_RSP, int32Size));

        var address = Scope.StoreVariable(name);
        Instructions.Add(new Instructions.Mov(address, value));
    }
    
    public void StoreLocalIntVariable(string name, Location location)
    {
        //TODO: Check if needed for every stack addition
        // var int32Size = 4;
        // Make room for a 4-byte local variable
        // Instructions.Add(new Instructions.Sub(Registers.StackPointer_RSP, int32Size));

        var address = Scope.StoreVariable(name);
        //TODO: indirection?
        Instructions.Add(new Instructions.Mov(address, location));
    }

    public void LoadLocalIntVariable(Register destination, string name)
    {
        var address = Scope.GetVariableAddress(name);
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