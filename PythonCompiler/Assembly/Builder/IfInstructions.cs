using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public partial class Builder
{
    public void GenIf(If ifNode)
    {
        var hasOrElse = ifNode.OrElse.Any();
        
        Label label, endLabel, elseLabel = null;
            
        if (hasOrElse)
        {
            elseLabel = new LocalLabel(GetNewLocalLabelName());
            endLabel = new LocalLabel(GetNewLocalLabelName());
            label = elseLabel;
        }
        else
        {
            endLabel = new LocalLabel(GetNewLocalLabelName());
            label = endLabel;
        }
        
        if (ifNode.Test is Compare compare)
        {
            var loadAddrs = LoadCompareValues(compare);
            Emit(new Instructions.Compare(loadAddrs.Item1, loadAddrs.Item2));
            
            //TODO: Handle multiple operators
            switch (compare.Operators[0])
            {
                case ComparisonOperators.Eq:
                    Emit(new Instructions.JumpIfNotEqual(label));
                    break;
                case ComparisonOperators.NotEq:
                    Emit(new Instructions.JumpIfEqual(label));
                    break;
                case ComparisonOperators.Lt:
                    Emit(new Instructions.JumpIfGreaterOrEqual(label));
                    break;
                case ComparisonOperators.LtE:
                    Emit(new Instructions.JumpIfGreater(label));
                    break;
                case ComparisonOperators.Gt:
                    Emit(new Instructions.JumpIfLessOrEqual(label));
                    break;
                case ComparisonOperators.GtE:
                    Emit(new Instructions.JumpIfLess(label));
                    break;
                default:
                    throw new NotImplementedException();
            }
        }
        else if(ifNode.Test is Name or BoolOp)
        {
            var reg = Scope.ReserveNextRegister();
            LoadNode(ifNode.Test, reg, out var type);
            Emit(new Instructions.Compare(reg, 0));
            Emit(new Instructions.JumpIfEqual(label));
        }
        else if (ifNode.Test is Call)
        {
            throw new NotImplementedException();
        }
        else
        {
            throw new NotImplementedException();
        }
        
        if (hasOrElse)
        {
            AddInstructions(ifNode.Body);
            Emit(new Instructions.Jump(endLabel));
            Emit(elseLabel);
            AddInstructions(ifNode.OrElse);
            Emit(endLabel);
        }
        else
        {
            AddInstructions(ifNode.Body);
            Emit(endLabel);
        }
    }
}