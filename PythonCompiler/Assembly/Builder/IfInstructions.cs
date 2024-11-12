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
            var ifLabel = $".L{LabelCounter++}";
            //TODO: Handle multiple operators
            switch (compare.Operators[0])
            {
                case Eq:
                    Instructions.Add(new Instructions.JumpIfNotEqual(ifLabel));
                    break;
                case NotEq:
                    Instructions.Add(new Instructions.JumpIfEqual(ifLabel));
                    break;
                case Lt:
                    Instructions.Add(new Instructions.JumpIfGreaterOrEqual(ifLabel));
                    break;
                case LtE:
                    Instructions.Add(new Instructions.JumpIfGreater(ifLabel));
                    break;
                case Gt:
                    Instructions.Add(new Instructions.JumpIfLessOrEqual(ifLabel));
                    break;
                case GtE:
                    Instructions.Add(new Instructions.JumpIfLess(ifLabel));
                    break;
                default:
                    throw new NotImplementedException();
            }

            //TODO: Handle else and elif
            AddInstructions(ifNode.Body);
            StartNewLabelSection(ifLabel);
            // AddInstructions(ifNode.OrElse);
        }
    }
}