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

        var loopVar = StoreVariable(range.Start, loopVarName);
        
        var reg = Scope.ReserveNextRegister();
        
        // load loop variables
        Instructions.Add(new Instructions.Mov(reg, loopVar));
        
        StartNewLabelSection(loopStartLabel);
        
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
                    var range = GetRangeValues(call);
                    if (forNode.Target is Name name)
                    {
                        AddLoopInstructions(forNode.Body, name.Id, range);
                    }
                }
            }
        }
    }

    public Operand GetNodeValue(Node node)
    {
        if (node.TryGetNodeValue(out int intValue))
        {
            return new ImmediateOperand(intValue);
        }
        
        if (node.TryGetNodeValue(out string name))
        {
            var register = LoadVariable(name);
            return new RegisterOperand(register);
        }

        if (node is BinOp binOp)
        {
            var register = LoadBinOpValue(binOp);
            return new RegisterOperand(register);
        }
        
        throw new ArgumentException();
    }
    
    public RangeValues GetRangeValues(Call rangeCallNode)
    {
        //TODO: List arguments

        var args = rangeCallNode.Args;

        var result = new RangeValues();
        
        if (args.Count == 1)
        {
            result.End = GetNodeValue(args[0]);
            return result;
        }

        if (args.Count == 2)
        {
            result.Start = GetNodeValue(args[0]);
            result.End = GetNodeValue(args[1]);
            return result;
        }

        if (args.Count == 3)
        {
            result.Start = GetNodeValue(args[0]);
            result.End = GetNodeValue(args[1]);
            result.Increment = GetNodeValue(args[2]);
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
}