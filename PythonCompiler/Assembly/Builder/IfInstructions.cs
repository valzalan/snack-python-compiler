using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

public partial class InstructionBuilder
{
    public void AddInstructions(If ifNode)
    {
        //TODO: Other Test node types?
        if (ifNode.Test is Compare compare)
        {
            var loadAddrs = LoadCompareValues(compare);
            Instructions.Add(new Instructions.Compare(loadAddrs.Item1, loadAddrs.Item2));
            var ifLabel = GetNewLocalLabelName();
            
            //TODO: Handle multiple operators
            switch (compare.Operators[0])
            {
                case ComparisonOperators.Eq:
                    // Instructions.Add(new Instructions.JumpIfEqual(ifLabel));
                    Instructions.Add(new Instructions.JumpIfNotEqual(ifLabel));
                    break;
                case ComparisonOperators.NotEq:
                    // Instructions.Add(new Instructions.JumpIfNotEqual(ifLabel));
                    Instructions.Add(new Instructions.JumpIfEqual(ifLabel));
                    break;
                case ComparisonOperators.Lt:
                    // Instructions.Add(new Instructions.JumpIfLess(ifLabel));
                    Instructions.Add(new Instructions.JumpIfGreaterOrEqual(ifLabel));
                    break;
                case ComparisonOperators.LtE:
                    // Instructions.Add(new Instructions.JumpIfLessOrEqual(ifLabel));
                    Instructions.Add(new Instructions.JumpIfGreater(ifLabel));
                    break;
                case ComparisonOperators.Gt:
                    // Instructions.Add(new Instructions.JumpIfGreater(ifLabel));
                    Instructions.Add(new Instructions.JumpIfLessOrEqual(ifLabel));
                    break;
                case ComparisonOperators.GtE:
                    // Instructions.Add(new Instructions.JumpIfGreaterOrEqual(ifLabel));
                    Instructions.Add(new Instructions.JumpIfLess(ifLabel));
                    break;
                default:
                    throw new NotImplementedException();
            }

            //TODO: Handle else and elif
            AddInstructions(ifNode.Body);
            AddNewLocalLabel(ifLabel);
            // AddInstructions(ifNode.OrElse);
        }
    }
}