using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public partial class InstructionBuilder
{
    public void AddInstructions(If ifNode)
    {
        var hasOrElse = ifNode.OrElse.Any();
        
        string label, endLabel, elseLabel = "";
            
        if (hasOrElse)
        {
            elseLabel = GetNewLocalLabelName();
            endLabel = GetNewLocalLabelName();
            label = elseLabel;
        }
        else
        {
            endLabel = GetNewLocalLabelName();
            label = endLabel;
        }
        
        if (ifNode.Test is Compare compare)
        {
            var loadAddrs = LoadCompareValues(compare);
            Instructions.Add(new Instructions.Compare(loadAddrs.Item1, loadAddrs.Item2));
            
            //TODO: Handle multiple operators
            switch (compare.Operators[0])
            {
                case ComparisonOperators.Eq:
                    Instructions.Add(new Instructions.JumpIfNotEqual(label));
                    break;
                case ComparisonOperators.NotEq:
                    Instructions.Add(new Instructions.JumpIfEqual(label));
                    break;
                case ComparisonOperators.Lt:
                    Instructions.Add(new Instructions.JumpIfGreaterOrEqual(label));
                    break;
                case ComparisonOperators.LtE:
                    Instructions.Add(new Instructions.JumpIfGreater(label));
                    break;
                case ComparisonOperators.Gt:
                    Instructions.Add(new Instructions.JumpIfLessOrEqual(label));
                    break;
                case ComparisonOperators.GtE:
                    Instructions.Add(new Instructions.JumpIfLess(label));
                    break;
                default:
                    throw new NotImplementedException();
            }
        }
        else if(ifNode.Test is Name or BoolOp)
        {
            var reg = LoadNodeValue(ifNode.Test);
            Instructions.Add(new Instructions.Compare(reg, 0));
            Instructions.Add(new Instructions.JumpIfEqual(label));
        }
        else if (ifNode.Test is Call)
        {
            //TODO:
            throw new NotImplementedException();
        }
        else
        {
            throw new NotImplementedException();
        }
        
        if (hasOrElse)
        {
            AddInstructions(ifNode.Body);
            Instructions.Add(new Instructions.Jump(endLabel));
            AddNewLocalLabel(elseLabel);
            AddInstructions(ifNode.OrElse);
            AddNewLocalLabel(endLabel);
        }
        else
        {
            AddInstructions(ifNode.Body);
            AddNewLocalLabel(endLabel);
        }
    }
}