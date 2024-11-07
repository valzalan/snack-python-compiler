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
        public Call(string label) : base(new LabelOperand(label))
        {
        }

        public override string OpCode => "call";
    }
    
    public class Push : SingleOperandInstruction
    {
        public Push(int immediateValue) : base(new ImmediateOperand(immediateValue))
        {
        }
        
        public Push(Register register) : base(new LocationOperand(register))
        {
        }

        public Push(MemoryLocation memoryLocation) : base(new LocationOperand(memoryLocation))
        {
        }
        
        public override string OpCode => "push";
    }
    
    public class Pop : SingleOperandInstruction
    {
        public Pop(Register register) : base(new LocationOperand(register))
        {
        }
        
        public Pop(MemoryLocation memoryLocation) : base(new LocationOperand(memoryLocation))
        {
        }

        public override string OpCode => "pop";
    }
    
    public class Ret : Instruction
    {
        public override string OpCode => "ret";
    }
    
    public class Compare : DoubleOperandInstruction
    {
        public Compare(Location destination, Operand source) : base(new LocationOperand(destination), source)
        {
            if (source is LabelOperand) throw new ArgumentException();
        }

        //TODO: Can we compare all type of locations?
        public Compare(Location destination, Location source) : base(new LocationOperand(destination), new LocationOperand(source))
        {
        }

        public Compare(Location destination, int immediateValue) : base(new LocationOperand(destination), new ImmediateOperand(immediateValue))
        {
        }

        public override string OpCode => "cmp";
    }
    
    public class Lea : DoubleOperandInstruction
    {
        public Lea(Register destination, Location source) : base(new RegisterOperand(destination), new LocationOperand(source))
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
        public Neg(Register register) : base(new LocationOperand(register))
        {
        }

        public override string OpCode => "neg";
    }
}