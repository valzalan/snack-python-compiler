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
    public int LoopLabelCounter;
    
    //TODO: Decrement for reverse order?
    public void AddLoopInstructions(List<Node> body, string loopVarName, RangeValues range)
    {
        var count = LoopLabelCounter;
        var loopStartLabel = $".Loop{count}";
        var loopEndLabel = $".Loop{count}End";
        LoopLabelCounter++;

        var loopVar = Scope.StoreIntVariable(Instructions, range.Start, loopVarName);
        
        var reg = Scope.ReserveNextRegister();
        
        // load loop variables
        Instructions.Add(new Instructions.Mov(reg, loopVar));
        
        StartNewLabelSection(loopStartLabel);
        
        //TODO:
        // test loop condition & jump to end
        Instructions.Add(new Instructions.Compare(reg, range.End));
        Instructions.Add(new Instructions.JumpIfGreaterOrEqual(loopEndLabel));
        
        // loop body
        AddInstructions(body);
        
        // update loop counter
        Instructions.Add(new Instructions.Add(reg, range.Increment));
        Instructions.Add(new Instructions.Mov(loopVar, reg));
        Instructions.Add(new Instructions.Jump(loopStartLabel));
        
        Scope.FreeRegister(reg);
        
        // loop end
        StartNewLabelSection(loopEndLabel);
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
                        AddLoopInstructions(forNode.Body, name.Id, range);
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