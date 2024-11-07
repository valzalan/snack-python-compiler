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
    public List<Subroutine> IfSubroutines = [];
    public List<Subroutine> LoopSubroutines = [];

    public List<Subroutine> GetAllLocalSubroutines()
    {
        var result = new List<Subroutine>();
        result.AddRange(IfSubroutines);
        result.AddRange(LoopSubroutines);
        return result;
    }

    //TODO:
    public void AddInstructions(For forNode)
    {
        if (forNode.Iter is Call call)
        {
            if (call.Func is Name funcName)
            {
                //TODO: implement other range configurations
                if (funcName.Id == "range")
                {
                    var range = GetRangeValues(call);
                    if (forNode.Target is Name name)
                    {
                        var forLabel = AddNewLoopSubroutine(forNode.Body, name.Id, range);
                        Instructions.Add(new Instructions.Jump(forLabel));
                    }
                }
            }
        }
    }
    
    public class RangeValues
    {
        public Operand Start = new ImmediateOperand(0);
        public Operand End;
        public Operand Increment = new ImmediateOperand(1);
    }
    
    public RangeValues GetRangeValues(Call rangeFuncCall)
    {
        var args = rangeFuncCall.Args;

        if (args.Count == 1)
        {
            return new RangeValues
            {
                End = new ImmediateOperand(args[0].ToInt() - 1)
            };
        }

        if (args.Count == 2)
        {
            return new RangeValues
            {
                Start = new ImmediateOperand(args[0].ToInt()),
                End = new ImmediateOperand(args[1].ToInt() - 1)
            };
        }

        if (args.Count == 3)
        {
            return new RangeValues
            {
                Start = new ImmediateOperand(args[0].ToInt()),
                End = new ImmediateOperand(args[1].ToInt() - 1),
                Increment = new ImmediateOperand(args[2].ToInt())
            };
        }

        throw new NotImplementedException();
    }
    
    //TODO: Decrement for reverse order?
    public string AddNewLoopSubroutine(List<Node> body, string loopVarName, RangeValues range)
    {
        var label = $".Loop{LoopSubroutines.Count}";
        var loopVar = Scope.StoreIntVariable(Instructions, range.Start, loopVarName);
        
        var builder = new InstructionBuilder(Scope);
        builder.AddInstructions(body);
        
        var reg = Scope.ReserveNextRegister();
        
        builder.Instructions.Add(new Instructions.Mov(reg, loopVar));
        builder.Instructions.Add(new Instructions.Compare(reg, range.End));
        //TODO:
        builder.Instructions.Add(new Instructions.JumpIfGreaterOrEqual(Generator.ExitPointLabel));
        builder.Instructions.Add(new Instructions.Add(reg, range.Increment));
        builder.Instructions.Add(new Instructions.Mov(loopVar, reg));
        builder.Instructions.Add(new Instructions.Jump(label));
        
        var subroutine = new Subroutine(label, builder.Instructions);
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

    public string AddNewIfSubroutine(List<Instruction> ifInstructions)
    {
        var label = $".If{IfSubroutines.Count}";
        var subroutine = new Subroutine(label, ifInstructions);
        IfSubroutines.Add(subroutine);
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
        var target = node;
        if (node is Expr expr) target = expr.Value;
        
        switch (target)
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
            case For forNode:
                AddInstructions(forNode);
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
                var value = constant.ToInt();
                Scope.StoreIntVariable(Instructions, value, targetName);
                break;
            case Name name:
                var srcAddress = Scope.GetVariableAddress(name.Id);
                Scope.StoreIntVariable(Instructions, srcAddress, targetName);
                break;
            case UnaryOp unaryOp:
                AddInstructions(unaryOp, targetName);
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
    
    public Register AddInstructions(UnaryOp unaryOp, string targetName)
    {
        var resultReg = LoadUnaryOpValue(unaryOp);
        Scope.StoreIntVariable(Instructions, resultReg, targetName);
        return resultReg;
    }

    public Register AddInstructions(BinOp binOpNode, string targetName)
    {
        var resultReg = LoadBinOpValue(binOpNode);
        Scope.StoreIntVariable(Instructions, resultReg, targetName);
        return resultReg;
    }

    public Register LoadUnaryOpValue(UnaryOp unaryOp)
    {
        var reg = LoadNodeValue(unaryOp.Operand);
        // var value = unaryOp.Operand.ToInt();
        
        switch (unaryOp.Operator)
        {
            case USub:
                Instructions.Add(new Instructions.Neg(reg));
                break;
                // return value * -1;
            case UAdd:
                throw new NotImplementedException();
                // return Math.Abs(value);
            case Not:
                throw new NotImplementedException();
            case Invert:
                throw new NotImplementedException();
            default:
                throw new NotImplementedException();
        }
        return reg;
    }
    
    public Register LoadBinOpValue(BinOp binOp)
    {
        //TODO:
        var leftReg = LoadNodeValue(binOp.Left);
        var rightReg = LoadNodeValue(binOp.Right);
        
        switch (binOp.Operator)
        {
            case BinaryOperators.Add:
                Instructions.Add(new Instructions.Add(leftReg, rightReg));
                Scope.FreeRegister(rightReg);
                break;
            case BinaryOperators.Sub:
                Instructions.Add(new Instructions.Sub(leftReg, rightReg));
                Scope.FreeRegister(rightReg);
                break;
            //TODO:
            // case BinaryOperators.Mult:
            //     return leftValue * rightValue;
            // case BinaryOperators.Div:
            //     return leftValue / rightValue;
            // case BinaryOperators.Mod:
            //     return leftValue % rightValue;
            default:
                throw new NotImplementedException();
        }

        return leftReg;
    }
    
    public Register LoadNodeValue(Node node)
    {
        switch (node)
        {
            case Name name:
                return Scope.LoadIntVariable(Instructions, name.Id);
            case Constant constant:
                return Scope.LoadIntValue(Instructions, constant.ToInt());
            case BinOp binOp:
                return AddInstructions(binOp, Scope.NextTempVariableName);
            case UnaryOp unaryOp:
                return AddInstructions(unaryOp, Scope.NextTempVariableName);
            default:
                throw new NotImplementedException();
        }
    }

    //TODO: Handle builtins properly
    public void AddInstructions(Call callNode)
    {
        if (callNode.Func is Name name)
        {
            switch (name.Id)
            {
                case "print":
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
                    break;
                }
                default:
                    Instructions.Add(new Instructions.Call(name.Id));
                    break;
            }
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