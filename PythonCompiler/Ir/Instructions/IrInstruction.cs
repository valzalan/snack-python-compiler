using PythonCompiler.Codegen.Assembly;
using PythonCompiler.Parsing;

namespace PythonCompiler.Ir;

/// <summary>
/// Class representing an IR instruction.
/// </summary>

// Is this always in pure SSA?
public class IrInstruction
{
    public IrInstruction(IrOp op, IOperand operand1) : this(op, operand1, null, null)
    {
    }

    public IrInstruction(IrOp op, IRegister result) : this(op, null, null, result)
    {
    }

    public IrInstruction(IrOp op, IOperand operand1, IRegister result) : this(op, operand1, null, result)
    {
    }

    public IrInstruction(IrOp op, IOperand? operand1 = null, IOperand? operand2 = null, IRegister? result = null)
    {
        Op = op;
        Operand1 = operand1;
        Operand2 = operand2;
        Result = result;
    }

    public IrOp Op;
    public virtual bool IsTerminator { get; } = false;
    //TODO: Not useful currently
    // public virtual bool ProducesValue { get; } = false;

    private IRegister? _result;
    public IRegister? Result
    {
        get => _result;
        set
        {
            if (value is VirtualRegister v) Def = v.Id;
            _result = value;
        }
    }
    
    private IOperand? _operand1;
    public IOperand? Operand1
    {
        get => _operand1;
        set
        {
            if (value is VirtualRegister v) Uses.Add(v.Id);
            _operand1 = value;
        }
    }
    
    private IOperand? _operand2;
    public IOperand? Operand2
    {
        get => _operand2;
        set
        {
            if (value is VirtualRegister v) Uses.Add(v.Id);
            _operand2 = value;
        }
    }
    
    private IOperand? _operand3;
    public IOperand? Operand3
    {
        get => _operand3;
        set
        {
            if (value is VirtualRegister v) Uses.Add(v.Id);
            _operand3 = value;
        }
    }

    public int? Def { get; private set; }
    public HashSet<int> Uses = [];

    public List<BasicBlock> GetBasicBlockOperands()
    {
        var result = new List<BasicBlock>();
        if (Operand1 is BasicBlockOperand bb1) result.Add(bb1.BasicBlock);
        if (Operand2 is BasicBlockOperand bb2) result.Add(bb2.BasicBlock);
        if (Operand3 is BasicBlockOperand bb3) result.Add(bb3.BasicBlock);
        return result;
    }
    
    public override string ToString()
    {
        var op = Op.ToString().ToLower();
        return $"{Result} = {op} {Operand1}" + (Operand2 != null ? $", {Operand2}" : "");
    }

    public static IOperand ConvertObjToOperand(object? obj)
    {
        switch(obj)
        {
            case IOperand operand:
                return operand;
            case null:
                return new ValueOperand<int>(0);
            case int intVal:
                return new ValueOperand<int>(intVal);
            case long longVal:
                return new ValueOperand<long>(longVal);
            case IntLiteral intLiteral:
                return new ValueOperand<long>(intLiteral.Value);
            case float floatVal:
                // There shouldn't be any floats used, but convert it to double just in case
                return new ValueOperand<double>(floatVal);
            case double doubleVal:
                return new ValueOperand<double>(doubleVal);
            case FloatLiteral floatLiteral:
                return new ValueOperand<double>(floatLiteral.Value);
            case bool boolVal:
                return new ValueOperand<bool>(boolVal);
            case BoolLiteral boolLiteral:
                return new ValueOperand<bool>(boolLiteral.Value);
            case string strVal:
                return new ValueOperand<string>(strVal);
            case StringLiteral stringLiteral:
                return new ValueOperand<string>(stringLiteral.Value);
            case PyType type:
                return new TypeOperand(type);
            // case string:
            //     throw new Exception();
            default:
                throw new NotImplementedException();
        }
    }
}