using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public partial class Builder
{
    public void GenLoop(List<Node> body, string loopVarName, RangeValues range)
    {
        var loopEndLabel = new LocalLabel(GetNewLocalLabelName());
        var loopBodyLabel = new LocalLabel(GetNewLocalLabelName());

        var reg = Scope.ReserveNextRegister();
        LoadNode(range.Start, reg, out _);
        var loopVarAddr = StoreVariable(reg, loopVarName);
        Scope.FreeRegister(reg);
        
        Emit(new Instructions.Jump(loopEndLabel));
        
        Emit(loopBodyLabel);
        AddInstructions(body);

        reg = Scope.ReserveNextRegister();
        LoadNode(range.Increment, reg, out _);
        // update loop counter
        Emit(new Instructions.Add(loopVarAddr, reg));
        Scope.FreeRegister(reg);
        
        Emit(loopEndLabel);

        reg = Scope.ReserveNextRegister();
        LoadNode(range.End, reg, out _);
        Emit(new Instructions.Compare(loopVarAddr, reg));
        Scope.FreeRegister(reg);

        //TODO: Handle case when increment is a variable
        if (range.IsKnownIncreasing())
        {
            Emit(new Instructions.JumpIfLess(loopBodyLabel));
        }
        else if (range.IsKnownDecreasing())
        {
            Emit(new Instructions.JumpIfGreater(loopBodyLabel));
        }
        else
        {
            Emit(new Instructions.JumpIfNotEqual(loopBodyLabel));
        }
    }
    
    public void GenForLoop(For forNode)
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
        AddInstructions(whileNode.Body);
        
        Emit(loopEndLabel);

        if (whileNode.Test is Compare compare)
        {
            var loadAddrs = LoadCompareValues(compare);
            Emit(new Instructions.Compare(loadAddrs.Item1, loadAddrs.Item2));
        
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
        //TODO: List arguments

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
    
    public bool IsKnownIncreasing()
    {
        return Increment.TryGetIntValue(out var value) && value > 0;
    }
    
    public bool IsKnownDecreasing()
    {
        return Increment.TryGetIntValue(out var value) && value < 0;
    }
}