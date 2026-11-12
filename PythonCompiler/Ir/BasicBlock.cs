using System.Diagnostics;
using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Ir;


//TODO: Maybe this is actually redundant. Arguments could be just as easily supplied in Br and Brif.
public class BasicBlockOperand : IOperand
{
    public BasicBlockOperand(BasicBlock basicBlock, List<IRegister>? arguments = null)
    {
        BasicBlock = basicBlock;
        Arguments = arguments ?? [];
    }

    public BasicBlock BasicBlock { get; }
    public List<IRegister> Arguments { get; }

    public override string ToString()
    {
        var args = Arguments.Count > 0 ? $"({string.Join(", ", Arguments)})" : "";
        return $"BB{BasicBlock.Id}{args}";
    }
}

public class BasicBlock : IOperand
{
    private static int _count;

    public BasicBlock(Label? label = null, List<IRegister>? parameters = null)
    {
        Id = _count++;
        Label = label;
        Parameters = parameters ?? [];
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

    public List<IRegister> Parameters = [];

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
                if (!Defs.Contains(use)) Uses.Add(use);
            }

            Instructions.Add(instr);
            IsEmpty = false;
            IsTerminated = instr.IsTerminator;
        }
        else
        {
            throw new Exception("Cannot emit instruction into a closed block.");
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
            Debug.WriteLine($"    {instr}");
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
        var label = Label != null ? $" {Label}" : "";
        var param = Parameters.Count > 0 ? $"({string.Join(", ", Parameters)}) " : "";
        return $"BB{Id}";
        return $"<BB{param}{Id}{label}>";
    }

    public string GetShortInfo()
    {
        return $"<BasicBlock id: {Id}, label: {Label}" + ">";
    }

    public void PrintShortInfo()
    {
        Debug.WriteLine(GetShortInfo());
    }

    public string GetDebugHeader()
    {
        var uses = string.Join(",", Uses);
        var defs = string.Join(",", Defs);
        var suc = string.Join(",", Successors.Select(bb => bb.Id));
        var pred = string.Join(",", Predecessors.Select(bb => bb.Id));
        var param = string.Join(",", Parameters);
        return $"<BB id: {Id}, label: {Label}, params:[{param}] suc: [{suc}], pred: [{pred}], defs: [{defs}], uses: [{uses}]>";
    }

    public void PrintDebugHeader()
    {
        Debug.WriteLine(GetDebugHeader());
    }

    public override int GetHashCode()
    {
        return Id;
    }
}