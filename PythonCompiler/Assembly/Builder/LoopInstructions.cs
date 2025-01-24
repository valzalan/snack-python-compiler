using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public partial class InstructionBuilder
{
    public void AddLoopInstructions(List<Node> body, string loopVarName, RangeValues range)
    {
        var loopEndLabel = GetNewLocalLabelName();
        var loopBodyLabel = GetNewLocalLabelName();

        var loopVar = StoreVariable(range.Start, loopVarName);
        
        Instructions.Add(new Instructions.Jump(loopEndLabel));
        
        AddNewLocalLabel(loopBodyLabel);
        AddInstructions(body);
        
        // update loop counter
        Instructions.Add(new Instructions.Add(loopVar, range.Increment));
        
        AddNewLocalLabel(loopEndLabel);
        Instructions.Add(new Instructions.Compare(loopVar, range.End));

        //TODO: Handle case when increment is a variable
        if (range.IsKnownIncreasing())
        {
            Instructions.Add(new Instructions.JumpIfLess(loopBodyLabel));
        }
        else if (range.IsKnownDecreasing())
        {
            Instructions.Add(new Instructions.JumpIfGreater(loopBodyLabel));
        }
        else
        {
            Instructions.Add(new Instructions.JumpIfNotEqual(loopBodyLabel));
        }
    }
    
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
                        AddLoopInstructions(forNode.Body, name.Id, range);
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
    
    public void AddInstructions(While whileNode)
    {
        var loopEndLabel = GetNewLocalLabelName();
        var loopBodyLabel = GetNewLocalLabelName();
        
        Instructions.Add(new Instructions.Jump(loopEndLabel));
        
        AddNewLocalLabel(loopBodyLabel);
        AddInstructions(whileNode.Body);
        
        AddNewLocalLabel(loopEndLabel);

        if (whileNode.Test is Compare compare)
        {
            var loadAddrs = LoadCompareValues(compare);
            Instructions.Add(new Instructions.Compare(loadAddrs.Item1, loadAddrs.Item2));
        
            switch (compare.Operators[0])
            {
                case ComparisonOperators.Eq:
                    Instructions.Add(new Instructions.JumpIfEqual(loopBodyLabel));
                    break;
                case ComparisonOperators.NotEq:
                    Instructions.Add(new Instructions.JumpIfNotEqual(loopBodyLabel));
                    break;
                case ComparisonOperators.Lt:
                    Instructions.Add(new Instructions.JumpIfLess(loopBodyLabel));
                    break;
                case ComparisonOperators.LtE:
                    Instructions.Add(new Instructions.JumpIfLessOrEqual(loopBodyLabel));
                    break;
                case ComparisonOperators.Gt:
                    Instructions.Add(new Instructions.JumpIfGreater(loopBodyLabel));
                    break;
                case ComparisonOperators.GtE:
                    Instructions.Add(new Instructions.JumpIfGreaterOrEqual(loopBodyLabel));
                    break;
                default:
                    throw new NotImplementedException();
            }
        }
        else if(whileNode.Test is Name or BoolOp)
        {
            var reg = LoadNodeValue(whileNode.Test);
            Instructions.Add(new Instructions.Compare(reg, 1));
            Instructions.Add(new Instructions.JumpIfEqual(loopBodyLabel));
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
            result.End = args[0].ToOperand(this);
            return result;
        }

        if (args.Count == 2)
        {
            result.Start = args[0].ToOperand(this);
            result.End = args[1].ToOperand(this);
            return result;
        }

        if (args.Count == 3)
        {
            result.Start = args[0].ToOperand(this);
            result.End = args[1].ToOperand(this);
            result.Increment = args[2].ToOperand(this);
            return result;
        }

        throw new NotImplementedException();
    }
    
    
}

public class RangeValues
{
    public Operand Start = new ImmediateOperand(0);
    public Operand End;
    public Operand Increment = new ImmediateOperand(1);
    
    public bool IsKnownIncreasing()
    {
        return Increment is ImmediateOperand imm && imm.ImmediateValue > 0;
    }
    
    public bool IsKnownDecreasing()
    {
        return Increment is ImmediateOperand imm && imm.ImmediateValue < 0;
    }
}