namespace PythonCompiler.Assembly;

//NOTE: NASM, 64bit 
public static partial class Instructions
{
    public enum Size
    {
        // 8
        Byte,
        // 16
        Word,
        // 32
        DWord,
        // 64
        QWord
    }

    public class Call : SingleOperandInstruction
    {
        public Call(string label) : base(label)
        {
        }

        public override string OpCode => "call";
    }
    
    public class Push : SingleOperandInstruction
    {
        public Push(int immediateValue) : base(immediateValue)
        {
        }
        
        public Push(Register register) : base(register)
        {
        }

        public Push(MemoryLocation memoryLocation) : base(memoryLocation)
        {
        }
        
        public override string OpCode => "push";
    }
    
    public class Pop : SingleOperandInstruction
    {
        public Pop(Register register) : base(register)
        {
        }
        
        public Pop(MemoryLocation memoryLocation) : base(memoryLocation)
        {
        }

        public override string OpCode => "pop";
    }
    
    public class Ret : Instruction
    {
        public override string OpCode => "ret";
    }
    
    public class Lea : DoubleOperandInstruction
    {
        public Lea(Register destination, Location source) : base(destination, source)
        {
        }

        public override string OpCode => "lea";
    }

    public class SysCall : Instruction
    {
        public override string OpCode => "syscall";
    }
    
    public class Neg : SingleOperandInstruction
    {
        public Neg(Register register) : base(register)
        {
        }

        public override string OpCode => "neg";
    }
    
    //TODO:?
    public class Cdq : Instruction
    {
        public override string OpCode => "cdq";
    }
}