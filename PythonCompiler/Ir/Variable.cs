using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

/// <summary>
/// Class representing a variable.
/// </summary>

public class Variable : IOperand
{
    public Variable(string name, PyType type)
    {
        Name = name;
        Type = type;
    }

    public Variable()
    {
    }

    public string Name;
    public PyType Type { get; set; }
    public StackSlot Slot { get; set; }
    public VirtualRegister Vreg { get; set; }
    
    public List<PyType> ItemTypes = [];

    public override string ToString()
    {
        var result = Name;
        
        if (Type == PyType.List)
        {
            var itemTypeStr = "[";
            for (var i = 1; i < ItemTypes.Count; i++)
            {
                var type = ItemTypes[i];
                itemTypeStr += $"{type}";
                if (i != ItemTypes.Count - 1) itemTypeStr += ", ";
            }
            itemTypeStr += "]";
            result += $", {itemTypeStr}";
        }

        return result;
    }
}