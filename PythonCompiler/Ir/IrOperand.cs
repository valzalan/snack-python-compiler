using PythonCompiler.Assembly;
using PythonCompiler.Codegen;

namespace PythonCompiler.Ir;

/// <summary>
/// Classes representing the immediate and type operands of an IR instruction.
/// </summary>

// public interface IIrOperand;

//TODO: Might be useless but keep for now
//TODO: Could use the same Immediate operands for asm and ir operands maybe, but asm imm can only be int.
// One benefit is we can simplify codegen code in a lot of places
// No more refactors for now.
// public abstract class ImmediateOperand : IIrOperand;

// public class ImmediateOperand<T> : ImmediateOperand
// {
//     public ImmediateOperand(T value)
//     {
//         Value = value;
//     }
//
//     public T Value;
//
//     public override string ToString()
//     {
//         if (Value is string) return $"\"{Value}\"";
//         return Value.ToString();
//     }
// }

// public class TypeOperand : IIrOperand
// {
//     public TypeOperand(PyType type)
//     {
//         Type = type;
//     }
//
//     public PyType Type;
//
//     public override string ToString() => Enum.GetName(Type);
// }