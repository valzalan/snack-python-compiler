using PythonCompiler.Assembly;
using PythonCompiler.Ir;

namespace PythonCompiler.Codegen;

//TODO: jmp, jmpCC targets should be mbbs!
//TODO: mbbs should have a label!

//TODO: Maybe not necessary after all.
public class MachineBasicBlock
{
    private static int _count;

    public MachineBasicBlock(string? name = null)
    {
        Id = _count++;
        Name = name;
    }

    public readonly int Id;

    //TODO: Use bb parameters instead of phi instructions!

    public List<Instruction> Instructions = [];

    public HashSet<MachineBasicBlock> Predecessors = [];
    public HashSet<MachineBasicBlock> Successors = [];

    public Label? Label;

    public string? Name;

    public List<IOperand> Parameters = [];

    public void AddInstruction(Instruction instr)
    {
        Instructions.Add(instr);
    }

    public void AddSuccessor(MachineBasicBlock bb)
    {
        Successors.Add(bb);
    }

    public void AddPredecessor(MachineBasicBlock bb)
    {
        Predecessors.Add(bb);
    }

    public void Print()
    {
        PrintShortInfo();
        foreach (var instr in Instructions)
        {
            Console.WriteLine($"    {instr.ToLineString()}");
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

    public override string ToString()
    {
        // return GetShortInfo();
        return $"<MBB {Id}" + (Label != null ? $" ({Label})" : "");
    }

    public string GetShortInfo()
    {
        // var label = Label == null ? "null" : Label.Name;
        return $"<MachineBB id: {Id}, name: {Name}, label: {Label}>";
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