namespace PythonCompiler.Assembly;

public static partial class Instructions
{
    // Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
    
    public class Jmp : SingleOperandInstruction
    {
        public Jmp(string label) : base(new Label(label))
        {
        }
        
        public Jmp(Label label) : base(label)
        {
        }

        public override string OpCode => "jmp";
    }
    
    // NOTE: There are some very similarly-named instructions like JB (Jump if Below) and JL (Jump if Less),
    // and the difference is that JB is used for unsigned AND FLOATING POINT? comparisons, and JL is used for signed comparisons.
    
    // NOTE: Cmp flag is zero
    public class Je : SingleOperandInstruction
    {
        public Je(string label) : base(new Label(label))
        {
        }
        
        public Je(Label label) : base(label)
        {
        }

        public override string OpCode => "je";
    }
    
    // NOTE: Cmp flag is not zero
    public class Jne : SingleOperandInstruction
    {
        public Jne(string label) : base(new Label(label))
        {
        }
        
        public Jne(Label label) : base(label)
        {
        }

        public override string OpCode => "jne";
    }

    public class Jg : SingleOperandInstruction
    {
        public Jg(string label) : base(new Label(label))
        {
        }
        
        public Jg(Label label) : base(label)
        {
        }

        public override string OpCode => "jg";
    }
    
    public class Jge : SingleOperandInstruction
    {
        public Jge(string label) : base(new Label(label))
        {
        }
        
        public Jge(Label label) : base(label)
        {
        }

        public override string OpCode => "jge";
    }

    public class Jl : SingleOperandInstruction
    {
        public Jl(string label) : base(new Label(label))
        {
        }
        
        public Jl(Label label) : base(label)
        {
        }

        public override string OpCode => "jl";
    }

    public class Jle : SingleOperandInstruction
    {
        public Jle(string label) : base(new Label(label))
        {
        }
        
        public Jle(Label label) : base(label)
        {
        }
        
        public override string OpCode => "jle";
    }
    
    public class Jbe : SingleOperandInstruction
    {
        public Jbe(string label) : base(new Label(label))
        {
        }
        
        public Jbe(Label label) : base(label)
        {
        }
        
        public override string OpCode => "jbe";
    }
}