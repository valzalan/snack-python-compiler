using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

public class MachineBasicBlock : IOperand
{
    public MachineBasicBlock(int id, Label? label = null)
    {
        Id = id;
        Label = label;
    }

    public readonly int Id;
    public Label? Label;

    public bool IsClosed { get; private set; }

    public List<Instruction> Instructions = [];

    public HashSet<MachineBasicBlock> Predecessors = [];
    public HashSet<MachineBasicBlock> Successors = [];

    // vreg id?
    public HashSet<int> Parameters = [];
    // public List<IOperand> Parameters = [];

    // Dataflow sets (used by allocators/optimizers)
    // value is vreg id?
    public HashSet<int> LiveIn { get; set; } = [];
    public HashSet<int> LiveOut { get; set; } = [];

    public HashSet<int> Defs = [];
    public HashSet<int> Uses = [];

    public void Emit(Instruction instr)
    {
        if (!IsClosed)
        {
            //TODO: THIS IS NEEDED FOR MBBS?!
            // if (instr.Def != null) Defs.Add(instr.Def.Value);
            // foreach (var use in instr.Uses)
            // {
            //     if(!Defs.Contains(use)) Uses.Add(use);
            // }

            Instructions.Add(instr);
        }
        else
        {
            throw new Exception();
        }
    }

    public void AddSuccessor(MachineBasicBlock bb)
    {
        Successors.Add(bb);
    }

    public void AddPredecessor(MachineBasicBlock bb)
    {
        Predecessors.Add(bb);
    }

    public void Close()
    {
        if (IsClosed) return;

        // if (!IsTerminated())
        // {
        //     throw new Exception();
        // }

        IsClosed = true;
    }

    // public bool IsTerminated()
    // {
    //     if (Instructions.Count == 0)
    //     {
    //         return false;
    //     }
    //
    //     return Instructions.Last().IsTerminator;
    // }

    public void PrintInstructions()
    {
        foreach (var instr in Instructions)
        {
            Console.WriteLine($"    {instr.ToLineString()}");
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
        Console.WriteLine(GetShortInfo());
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
        Console.WriteLine(GetDebugHeader());
    }

    public override int GetHashCode()
    {
        return Id;
    }
}