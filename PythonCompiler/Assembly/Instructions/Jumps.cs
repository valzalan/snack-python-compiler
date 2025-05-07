namespace PythonCompiler.Assembly;

public static partial class Instructions
{
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    
    public class Jump : SingleOperandInstruction
    {
        public Jump(string label) : base(new Label(label))
        {
        }
        
        public Jump(Label label) : base(label)
        {
        }

        public override string OpCode => "jmp";
    }
    
    // NOTE: There are some very similarly-named instructions like JB (Jump if Below) and JL (Jump if Less),
    // and the difference is that JB is used for unsigned comparisons, and JL is used for signed comparisons.
    
    // NOTE: Cmp flag is zero
    public class JumpIfEqual : SingleOperandInstruction
    {
        public JumpIfEqual(string label) : base(new Label(label))
        {
        }
        
        public JumpIfEqual(Label label) : base(label)
        {
        }

        public override string OpCode => "je";
    }
    
    // NOTE: Cmp flag is not zero
    public class JumpIfNotEqual : SingleOperandInstruction
    {
        public JumpIfNotEqual(string label) : base(new Label(label))
        {
        }
        
        public JumpIfNotEqual(Label label) : base(label)
        {
        }

        public override string OpCode => "jne";
    }

    public class JumpIfGreater : SingleOperandInstruction
    {
        public JumpIfGreater(string label) : base(new Label(label))
        {
        }
        
        public JumpIfGreater(Label label) : base(label)
        {
        }

        public override string OpCode => "jg";
    }
    
    public class JumpIfGreaterOrEqual : SingleOperandInstruction
    {
        public JumpIfGreaterOrEqual(string label) : base(new Label(label))
        {
        }
        
        public JumpIfGreaterOrEqual(Label label) : base(label)
        {
        }

        public override string OpCode => "jge";
    }

    public class JumpIfLess : SingleOperandInstruction
    {
        public JumpIfLess(string label) : base(new Label(label))
        {
        }
        
        public JumpIfLess(Label label) : base(label)
        {
        }

        public override string OpCode => "jl";
    }

    public class JumpIfLessOrEqual : SingleOperandInstruction
    {
        public JumpIfLessOrEqual(string label) : base(new Label(label))
        {
        }
        
        public JumpIfLessOrEqual(Label label) : base(label)
        {
        }
        
        public override string OpCode => "jle";
    }
}