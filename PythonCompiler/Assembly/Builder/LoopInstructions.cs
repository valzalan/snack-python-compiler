using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

// ; Example 12.1b. For-loop, not optimized
// mov ecx, n ; Load n
// xor eax, eax ; i = 0
// LoopTop:
// cmp eax, ecx ; i < n
// jge LoopEnd ; Exit when i >= n
// ; (loop body) ; Loop body goes here
// add eax, 1 ; i++
// jmp LoopTop ; Jump back
// LoopEnd:

public partial class InstructionBuilder
{
    //TODO: Decrement for reverse order?
    public string AddNewLoopSubroutine(List<Node> body, string loopVarName, RangeValues range)
    {
        // var label = $".Loop{LoopSubroutineCount++}";
        var label = "";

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
        
        // var subroutine = new Subroutine(label, builder);
        // Subroutines.Add(subroutine);
        
        return label;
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
                    var range = call.GetRangeValues();
                    if (forNode.Target is Name name)
                    {
                        var forLabel = AddNewLoopSubroutine(forNode.Body, name.Id, range);
                        Instructions.Add(new Instructions.Jump(forLabel));
                    }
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

public static class RangeValueExtensions
{
    public static RangeValues GetRangeValues(this Call rangeCallNode)
    {
        var args = rangeCallNode.Args;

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
}