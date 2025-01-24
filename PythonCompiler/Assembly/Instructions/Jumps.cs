namespace PythonCompiler.Assembly;

public static partial class Instructions
{
    public class Jump : SingleOperandInstruction
    {
        public Jump(string label) : base(label)
        {
        }
        
        public Jump(LabelOperand operand) : base(operand)
        {
        }

        public override string OpCode => "jmp";
    }
    
    // NOTE: There are some very similarly-named instructions like JB (Jump if Below) and JL (Jump if Less),
    // and the difference is that JB is used for unsigned comparisons, and JL is used for signed comparisons.
    
    //TODO: Check later for actual opcodes
    // NOTE: Jump instr opcodes are copied from here:
    // https://math.hws.edu/eck/cs220/f22/registers.html#:~:text=Basic%20x86%2D64%20Instructions
    // je ⟨label⟩
    // jne ⟨label⟩
    // jg ⟨label⟩
    // jge ⟨label⟩
    // jl ⟨label⟩
    // jle ⟨label⟩
    
    // NOTE: Cmp flag is zero
    public class JumpIfEqual : SingleOperandInstruction
    {
        public JumpIfEqual(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfEqual(string label) : base(label)
        {
        }

        public override string OpCode => "je";
    }
    
    // NOTE: Cmp flag is not zero
    public class JumpIfNotEqual : SingleOperandInstruction
    {
        public JumpIfNotEqual(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfNotEqual(string label) : base(label)
        {
        }

        public override string OpCode => "jne";
    }

    public class JumpIfGreater : SingleOperandInstruction
    {
        public JumpIfGreater(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfGreater(string label) : base(label)
        {
        }

        public override string OpCode => "jg";
    }
    
    public class JumpIfGreaterOrEqual : SingleOperandInstruction
    {
        public JumpIfGreaterOrEqual(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfGreaterOrEqual(string label) : base(label)
        {
        }

        public override string OpCode => "jge";
    }

    public class JumpIfLess : SingleOperandInstruction
    {
        public JumpIfLess(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfLess(string label) : base(label)
        {
        }

        public override string OpCode => "jl";
    }

    public class JumpIfLessOrEqual : SingleOperandInstruction
    {
        public JumpIfLessOrEqual(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfLessOrEqual(string label) : base(label)
        {
        }

        public override string OpCode => "jle";
    }
}