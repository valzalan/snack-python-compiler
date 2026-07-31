using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Ir;


public class BasicBlock : IOperand
{
    private static int _count;

    public BasicBlock(Label? label = null)
    {
        Id = _count++;
        Label = label;
    }

    public readonly int Id;
    public Label? Label;

    public bool IsClosed { get; private set; }
    public bool IsEmpty { get; private set; } = true;
    public bool IsTerminated { get; private set; }

    public bool IsWellFormed => !IsEmpty && IsClosed && IsTerminated;

    public List<IrInstruction> Instructions = [];

    public HashSet<BasicBlock> Predecessors = [];
    public HashSet<BasicBlock> Successors = [];

    // vreg id?
    public HashSet<int> Parameters = [];
    // public List<IOperand> Parameters = [];

    // Dataflow sets (used by allocators/optimizers)
    // value is vreg id?
    // public HashSet<int> LiveIn { get; set; } = [];
    // public HashSet<int> LiveOut { get; set; } = [];

    public HashSet<int> Defs = [];
    public HashSet<int> Uses = [];

    public void Emit(IrInstruction instr)
    {
        if (!IsClosed)
        {
            if (instr.Def != null) Defs.Add(instr.Def.Value);
            foreach (var use in instr.Uses)
            {
                if(!Defs.Contains(use)) Uses.Add(use);
            }

            Instructions.Add(instr);
            IsEmpty = false;
            IsTerminated = instr.IsTerminator;
        }
        else
        {
            throw new Exception();
        }
    }

    public void AddSuccessor(BasicBlock bb)
    {
        Successors.Add(bb);
    }

    public void AddPredecessor(BasicBlock bb)
    {
        Predecessors.Add(bb);
    }

    public IrInstruction GetTerminator()
    {
        if (!IsTerminated)
        {
            throw new Exception();
        }

        return Instructions.Last();
    }

    public void Close()
    {
        if (IsClosed) return;

        //TODO: Maybe empty blocks could be closed?
        if (!IsTerminated)
        {
            throw new Exception();
        }

        var terminator = Instructions.Last();
        foreach (var bb in terminator.GetBasicBlockOperands())
        {
            AddSuccessor(bb);
            bb.AddPredecessor(this);
        }

        IsClosed = true;
    }

    public void PrintInstructions()
    {
        foreach (var instr in Instructions)
        {
            Console.WriteLine($"    {instr}");
        }
    }

    public string GetIrString()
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
        return $"<BB {Id}" + (Label != null ? $" {Label}" : "") + ">";
    }

    public string GetShortInfo()
    {
        return $"<BasicBlock id: {Id}, label: {Label}" + ">";
    }

    public void PrintShortInfo()
    {
        Console.WriteLine(GetShortInfo());
    }

    public string GetDebugHeader()
    {
        var uses = string.Join(",", Uses);
        var defs = string.Join(",", Defs);
        var suc = string.Join(",", Successors.Select(bb => bb.Id));
        var pred = string.Join(",", Predecessors.Select(bb => bb.Id));
        return $"<BB id: {Id}, label: {Label}, suc: [{suc}], pred: [{pred}], defs: [{defs}], uses: [{uses}]>";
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