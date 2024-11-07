namespace PythonCompiler.Assembly;

public static partial class Instructions
{
    public class Sub : DoubleOperandInstruction
    {
        public Sub(Location destination, Location source) : base(new LocationOperand(destination), new LocationOperand(source))
        {
        }

        public Sub(Location destination, int immediateValue) : base(new LocationOperand(destination), new ImmediateOperand(immediateValue))
        {
        }

        public override string OpCode => "sub";
    }
    
    public static string Inc(string dest) => $"inc {dest}\n";
    public static string Dec(string dest) => $"dec {dest}\n";
            
    //TODO:?
    // MUL: will multipy AX * BX and put the result in AX.
    public static string Imul(string dest, string src) => $"imul {dest} {src}\n";
    //TODO:?
    public static string Div(string dest) => $"div {dest}\n";
}