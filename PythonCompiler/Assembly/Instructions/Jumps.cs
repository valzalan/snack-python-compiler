namespace PythonCompiler.Assembly;

public static partial class Instructions
{
    public class Jump : SingleOperandInstruction
    {
        public Jump(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "jmp";
    }
    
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

        public JumpIfEqual(string label) : base(new LabelOperand(label))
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

        public JumpIfNotEqual(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "jne";
    }

    public class JumpIfGreater : SingleOperandInstruction
    {
        public JumpIfGreater(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfGreater(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "jg";
    }
    
    public class JumpIfGreaterOrEqual : SingleOperandInstruction
    {
        public JumpIfGreaterOrEqual(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfGreaterOrEqual(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "jge";
    }

    public class JumpIfLess : SingleOperandInstruction
    {
        public JumpIfLess(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfLess(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "jl";
    }

    public class JumpIfLessOrEqual : SingleOperandInstruction
    {
        public JumpIfLessOrEqual(LabelOperand operand) : base(operand)
        {
        }

        public JumpIfLessOrEqual(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "jle";
    }
}