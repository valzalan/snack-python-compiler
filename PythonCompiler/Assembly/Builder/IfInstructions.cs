using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public partial class InstructionBuilder
{
    public void AddInstructions(If ifNode)
    {
        var hasOrElse = ifNode.OrElse.Any();
        
        //TODO: Other Test node types?
        if (ifNode.Test is Compare compare)
        {
            var loadAddrs = LoadCompareValues(compare);
            Instructions.Add(new Instructions.Compare(loadAddrs.Item1, loadAddrs.Item2));
            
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
            
            //TODO: Handle multiple operators
            switch (compare.Operators[0])
            {
                case ComparisonOperators.Eq:
                    // Instructions.Add(new Instructions.JumpIfEqual(ifLabel));
                    Instructions.Add(new Instructions.JumpIfNotEqual(label));
                    break;
                case ComparisonOperators.NotEq:
                    // Instructions.Add(new Instructions.JumpIfNotEqual(ifLabel));
                    Instructions.Add(new Instructions.JumpIfEqual(label));
                    break;
                case ComparisonOperators.Lt:
                    // Instructions.Add(new Instructions.JumpIfLess(ifLabel));
                    Instructions.Add(new Instructions.JumpIfGreaterOrEqual(label));
                    break;
                case ComparisonOperators.LtE:
                    // Instructions.Add(new Instructions.JumpIfLessOrEqual(ifLabel));
                    Instructions.Add(new Instructions.JumpIfGreater(label));
                    break;
                case ComparisonOperators.Gt:
                    // Instructions.Add(new Instructions.JumpIfGreater(ifLabel));
                    Instructions.Add(new Instructions.JumpIfLessOrEqual(label));
                    break;
                case ComparisonOperators.GtE:
                    // Instructions.Add(new Instructions.JumpIfGreaterOrEqual(ifLabel));
                    Instructions.Add(new Instructions.JumpIfLess(label));
                    break;
                default:
                    throw new NotImplementedException();
            }
            
            if (ifNode.OrElse.Any())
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
        else
        {
            throw new NotImplementedException();
        }
    }
}