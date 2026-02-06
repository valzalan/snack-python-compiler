using PythonCompiler.Assembly;

namespace PythonCompiler.Ir;

public class BasicBlock : IOperand
{
    private static int _count;

    public BasicBlock(string? name = null)
    {
        Id = _count++;
        Name = name;
    }

    public readonly int Id;
    public Label? Label;

    //TODO: Remove, not really helpful?
    public string? Name;
    public bool IsClosed { get; private set; }

    public List<IrInstruction> Instructions = [];
    public HashSet<BasicBlock> Predecessors = [];
    public HashSet<BasicBlock> Successors = [];
    public List<IOperand> Parameters = [];

    public void Emit(IrInstruction instr)
    {
        if (!IsClosed)
        {
            Instructions.Add(instr);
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

    public void Close()
    {
        if (IsClosed) return;

        if (!IsTerminated())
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

    public bool IsTerminated()
    {
        if (Instructions.Count == 0)
        {
            return false;
        }

        return Instructions.Last().IsTerminator;
    }

    public void Print()
    {
        PrintShortInfo();
        foreach (var instr in Instructions)
        {
            Console.WriteLine($"    {instr}");
        }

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
        // return GetShortInfo();
        return $"<BB {Id}" + (Label != null ? $" {Label}" : "") + ">";
    }

    public string GetShortInfo()
    {
        // var label = Label == null ? "null" : Label.Name;
        return $"<BasicBlock id: {Id}, label: {Label}" + (Name != null ? $" ({Name})" : "") + ">";
    }

    public void PrintShortInfo()
    {
        Console.WriteLine(GetShortInfo());
    }

    public override int GetHashCode()
    {
        return Id;
    }
}