using System.Diagnostics;
using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Codegen;

public class MachineBasicBlock : IOperand
{
    public MachineBasicBlock(int id, Label? label = null)
    {
        Id = id;
        Label = label;
    }

    public readonly int Id;
    public Label? Label;

    //TODO: Return new list to avoid editing from outside?
    public List<Instruction> Instructions { get; } = [];

    public HashSet<MachineBasicBlock> Predecessors = [];
    public HashSet<MachineBasicBlock> Successors = [];

    // vreg id?
    public HashSet<int> Parameters = [];
    // public List<IOperand> Parameters = [];
    
    // value is vreg id?
    public HashSet<int> LiveIn { get; set; } = [];
    public HashSet<int> LiveOut { get; set; } = [];

    public Dictionary<int, Tuple<int, int>> LiveRanges = [];

    public HashSet<int> Defs = [];
    public HashSet<int> Uses = [];
    public HashSet<int> DeadDefs = [];

    public void Emit(Instruction instr)
    {
        Instructions.Add(instr);
    }

    public void Emit(AsmOp op, IOperand? operand1 = null, IOperand? operand2 = null)
    {
        var instr = Util.CreateInstruction(op, operand1, operand2);
        Emit(instr);
    }

    public void Insert(int index, Instruction instr)
    {
        Instructions.Insert(index, instr);
    }

    //TODO: Might be a bit confusing from call site perspective
    public void Insert(int index, AsmOp op, IOperand? operand1 = null, IOperand? operand2 = null)
    {
        var instr = Util.CreateInstruction(op, operand1, operand2);
        Insert(index, instr);
    }

    public void CalculateDefsAndUses()
    {
        Defs.Clear();
        Uses.Clear();

        foreach (var instr in Instructions)
        {
            foreach (var def in instr.Defs)
            {
                Defs.Add(def);
            }

            foreach (var use in instr.Uses)
            {
                if (!Defs.Contains(use))
                {
                    Uses.Add(use);
                }
            }
        }
    }

    public void CalculateLiveRanges()
    {
        LiveRanges.Clear();
        
        var startDict = new Dictionary<int, int>();
        var endDict = new Dictionary<int, int>();
        
        foreach (var value in LiveIn)
        {
            startDict[value] = 0;
            // Add default end as well: could be cases where live in, but never used and not live out
            endDict[value] = 0;
        }

        for(var i = 0; i < Instructions.Count; i++)
        {
            var instr = Instructions[i];
            foreach (var def in instr.Defs)
            {
                startDict[def] = i;
            }

            foreach (var use in instr.Uses)
            {
                if (!startDict.ContainsKey(use)) throw new Exception();
                endDict[use] = i;
            }
        }

        foreach (var value in LiveOut)
        {
            if (!startDict.ContainsKey(value)) throw new Exception();
            endDict[value] = Instructions.Count - 1;
        }
        
        DeadDefs = startDict.Keys.Except(endDict.Keys).ToHashSet();

        foreach (var value in startDict.Keys)
        {
            var end = endDict.TryGetValue(value, out var e) ? e : startDict[value];
            LiveRanges.Add(value, new Tuple<int, int>(startDict[value], end));
        }
    }

    public List<int> GetLiveValuesAt(int index)
    {
        var result = new List<int>();
        foreach (var pair in LiveRanges)
        {
            var start = pair.Value.Item1;
            var end = pair.Value.Item2;
            if (index >= start && index <= end)
            {
                result.Add(pair.Key);
            }
        }
        return result;
    }

    public void AddSuccessor(MachineBasicBlock bb)
    {
        Successors.Add(bb);
    }

    public void AddPredecessor(MachineBasicBlock bb)
    {
        Predecessors.Add(bb);
    }

    public void PrintInstructions()
    {
        foreach (var instr in Instructions)
        {
            Debug.WriteLine($"    {instr.ToLineString()}");
        }
    }

    public string GetInstrString()
    {
        var result = "";
        foreach (var instr in Instructions)
        {
            result += $"    {instr}\n";
        }
        return result;
    }

    public void Print()
    {
        PrintShortInfo();
        PrintInstructions();

        // Console.WriteLine("Successors:");
        // foreach (var block in Successors)
        // {
        //     Console.WriteLine($"    {block.GetShortInfo()}");
        //     // block.PrintShortInfo();
        // }
        // Console.WriteLine("Predecessors:");
        // foreach (var block in Predecessors)
        // {
        //     Console.WriteLine($"    {block.GetShortInfo()}");
        //     // block.PrintShortInfo();
        // }
    }

    //TODO: DON'T use toString, its misleading here aswell?
    public override string ToString()
    {
        return $"<MBB: {Id}, label: {Label}>";
    }

    public string GetShortInfo()
    {
        return $"<MachineBlock id: {Id}, label: {Label}" + ">";
    }

    public void PrintShortInfo()
    {
        Debug.WriteLine(GetShortInfo());
    }

    public string GetDebugHeader()
    {
        var uses = string.Join(",", Uses);
        var defs = string.Join(",", Defs);
        var liveIn = string.Join(",", LiveIn);
        var liveOut = string.Join(",", LiveOut);
        var suc = string.Join(",", Successors.Select(bb => bb.Id));
        var pred = string.Join(",", Predecessors.Select(bb => bb.Id));

        return $"<MBB: {Id}, label: {Label}, suc: [{suc}], pred: [{pred}], defs: [{defs}], uses: [{uses}], liveIn: [{liveIn}], liveOut: [{liveOut}]>";
    }

    public void PrintDebugHeader()
    {
        Debug.WriteLine(GetDebugHeader());
    }

    public void PrintLiveRanges()
    {
        Debug.WriteLine("Live Ranges:");
        foreach (var range in LiveRanges)
        {
            Debug.WriteLine($"{range.Key}: {range.Value.Item1} - {range.Value.Item2}");
        }
    }

    public override int GetHashCode()
    {
        return Id;
    }
}