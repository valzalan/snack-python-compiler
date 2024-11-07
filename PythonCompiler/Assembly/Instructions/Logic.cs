namespace PythonCompiler.Assembly;

public static partial class Instructions
{
    public static string And(string dest, string src) => $"and {dest} {src}\n";
    public static string Or(string dest, string src) => $"or {dest} {src}\n";
    public static string Not(string dest) => $"not {dest}\n";

    //TODO: check
    public class Xor : DoubleOperandInstruction
    {
        public Xor(Location destination, Location source) : base(new LocationOperand(destination), new LocationOperand(source))
        {
        }

        public override string OpCode => "xor";
    }
}