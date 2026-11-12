using System.Diagnostics;

namespace PythonCompiler.Codegen;

public static class Diagnostics
{
    // Classify each block's DeadDefs (defined, no end) as either
    // benign (used nowhere) or suspicious (used in another block => LiveOut bug).
    //TODO: Rename to UnusedDefs?
    [Conditional("DEBUG")]
    public static void DiagnoseDeadDefs(MachineControlFlowGraph cfg)
    {
        Debug.WriteLine("Diagnosing dead defs:");
        
        var usedInBlocks = new Dictionary<int, HashSet<int>>();
        foreach (var block in cfg.Blocks)
        {
            foreach (var instr in block.Instructions)
            {
                foreach (var use in instr.Uses)
                {
                    if (!usedInBlocks.TryGetValue(use, out var set))
                    {
                        set = [];
                        usedInBlocks[use] = set;
                    }
                    set.Add(block.Id);
                }
            }
        }

        var benign = 0;
        var suspicious = 0;
        var useBeforeDef = 0;

        foreach (var block in cfg.Blocks)
        {
            foreach (var d in block.DeadDefs)
            {
                var users = usedInBlocks.TryGetValue(d, out var set) ? set : null;
                if (users == null)
                {
                    benign++;
                }
                else if (users.Any(id => id != block.Id))
                {
                    suspicious++;
                    var others = string.Join(",", users.Where(id => id != block.Id));
                    Debug.WriteLine(
                        $"[DeadDef][SUSPICIOUS] vreg {d} defined in block {block.Id} " +
                        $"but used in block(s) {others} and NOT in its LiveOut");
                }
                else
                {
                    // only user is this same block, but it had no end => use precedes def
                    useBeforeDef++;
                    Debug.WriteLine(
                        $"[DeadDef][use-before-def] vreg {d} in block {block.Id}");
                }
            }
        }

        Debug.WriteLine(
            $"[DeadDef] totals: benign={benign}, suspicious(cross-block)={suspicious}, " +
            $"use-before-def={useBeforeDef}");
    }
}