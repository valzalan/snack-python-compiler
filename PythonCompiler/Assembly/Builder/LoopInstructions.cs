using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public partial class Builder
{
    public void GenLoop(List<Node> body, string loopVarName, RangeValues range)
    {
        var loopEndLabel = new LocalLabel(GetNewLocalLabelName());
        var loopBodyLabel = new LocalLabel(GetNewLocalLabelName());

        var reg = Scope.ReserveNextRegister();
        LoadNode(range.Start, reg, out var type);
        var loopVarAddr = SetVariable(reg, type, loopVarName);
        Scope.FreeRegister(reg);
        
        var incrementReg = Scope.ReserveNextRegister();
        LoadNode(range.Increment, incrementReg, out _);
        
        Emit(new Instructions.Jump(loopEndLabel));
        
        Emit(loopBodyLabel);
        Generate(body);
        
        // update loop counter
        Emit(new Instructions.Add(loopVarAddr, incrementReg));
        
        Emit(loopEndLabel);
        
        var decreasingLabel = new LocalLabel(GetNewLocalLabelName());

        Emit(new Instructions.Compare(incrementReg, 0));
        Emit(new Instructions.JumpIfLess(decreasingLabel));
        
        var endReg = Scope.ReserveNextRegister();
        LoadNode(range.End, endReg, out _);
        Emit(new Instructions.Compare(loopVarAddr, endReg));
        Scope.FreeRegister(endReg);

        var decreaseEndLabel = new LocalLabel(GetNewLocalLabelName());

        Emit(new Instructions.JumpIfLess(loopBodyLabel));
        Emit(new Instructions.Jump(decreaseEndLabel));
        
        Emit(decreasingLabel);
        
        var endReg2 = Scope.ReserveNextRegister();
        LoadNode(range.End, endReg2, out _);
        Emit(new Instructions.Compare(loopVarAddr, endReg2));
        Scope.FreeRegister(endReg2);
        
        Emit(new Instructions.JumpIfGreater(loopBodyLabel));
        
        Emit(decreaseEndLabel);
        
        Scope.FreeRegister(incrementReg);
    }
    
    //TODO: List arguments
    public void GenForLoop(For forNode)
    {
        
        if (forNode.Iter is Call call)
        {
            if (call.Func is Name funcName)
            {
                if (funcName.Id == "range")
                {
                    var range = GetRangeValues(call);
                    if (forNode.Target is Name name)
                    {
                        GenLoop(forNode.Body, name.Id, range);
                    }
                }
            }
            else
            {
                throw new NotImplementedException();
            }
        }
        else
        {
            throw new NotImplementedException();
        }
    }
    
    public void GenWhileLoop(While whileNode)
    {
        var loopEndLabel = new LocalLabel(GetNewLocalLabelName());
        var loopBodyLabel = new LocalLabel(GetNewLocalLabelName());
        
        Emit(new Instructions.Jump(loopEndLabel));
        
        Emit(loopBodyLabel);
        Generate(whileNode.Body);
        
        Emit(loopEndLabel);

        if (whileNode.Test is Compare compare)
        {
            var reg1 = Scope.ReserveNextRegister();
            LoadNode(compare.Left, reg1, out _);
            var reg2 = Scope.ReserveNextRegister();
            LoadNode(compare.Comparators[0], reg2, out _);
            Emit(new Instructions.Compare(reg1, reg2));
        
            switch (compare.Operators[0])
            {
                case ComparisonOperators.Eq:
                    Emit(new Instructions.JumpIfEqual(loopBodyLabel));
                    break;
                case ComparisonOperators.NotEq:
                    Emit(new Instructions.JumpIfNotEqual(loopBodyLabel));
                    break;
                case ComparisonOperators.Lt:
                    Emit(new Instructions.JumpIfLess(loopBodyLabel));
                    break;
                case ComparisonOperators.LtE:
                    Emit(new Instructions.JumpIfLessOrEqual(loopBodyLabel));
                    break;
                case ComparisonOperators.Gt:
                    Emit(new Instructions.JumpIfGreater(loopBodyLabel));
                    break;
                case ComparisonOperators.GtE:
                    Emit(new Instructions.JumpIfGreaterOrEqual(loopBodyLabel));
                    break;
                default:
                    throw new NotImplementedException();
            }
        }
        else if(whileNode.Test is Name or BoolOp)
        {
            var reg = Scope.ReserveNextRegister();
            LoadNode(whileNode.Test, reg, out _);
            Emit(new Instructions.Compare(reg, 1));
            Emit(new Instructions.JumpIfEqual(loopBodyLabel));
        }
        else if (whileNode.Test is Call)
        {
            throw new NotImplementedException();
        }
        else
        {
            throw new NotImplementedException();
        }
    }
    
    public RangeValues GetRangeValues(Call rangeCallNode)
    {
        var args = rangeCallNode.Args;

        var result = new RangeValues();
        
        if (args.Count == 1)
        {
            result.End = args[0];
            return result;
        }

        if (args.Count == 2)
        {
            result.Start = args[0];
            result.End = args[1];
            return result;
        }

        if (args.Count == 3)
        {
            result.Start = args[0];
            result.End = args[1];
            result.Increment = args[2];
            return result;
        }

        throw new NotImplementedException();
    }
}

public class RangeValues
{
    public Node Start = new Constant(0);
    public Node End;
    public Node Increment = new Constant(1);
}