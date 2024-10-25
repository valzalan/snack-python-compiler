namespace PythonCompiler.Assembly;

//TODO: Check everything
//NOTE: 64bit
public static class Instructions
{
    public static class Arithmetic
    {
        public static string Add(string dest, string src) => $"add {dest} {src}";
        public static string Sub(string dest, string src) => $"sub {dest} {src}";
        public static string Inc(string dest) => $"inc {dest}";
        public static string Dec(string dest) => $"dec {dest}";
            
        //TODO:?
        // MUL: will multipy AX * BX and put the result in AX.
        public static string Imul(string dest, string src) => $"imul {dest} {src}";
        //TODO:?
        public static string Div(string dest) => $"div {dest}";
    }

    public static class Logic
    {
        public static string And(string dest, string src) => $"and {dest} {src}";
        public static string Or(string dest, string src) => $"or {dest} {src}";
        public static string Not(string dest) => $"not {dest}";
        public static string Xor(string dest, string src) => $"xor {dest} {src}";
    }
        
    public static class Jumps
    {
        public static string Jump(string label) => $"jmp {label}";
        public static string Compare(string dest, string src) => $"cmp {dest} {src}";
            
        //TODO: Check
        // NOTE: Cmp flag is zero
        public static string JumpIfEqual(string label) => $"je {label}";
        // NOTE: Cmp flag is not zero
        public static string JumpIfNotEqual(string label) => $"jne {label}";
            
        // JA  - Will jump if the first thing is greater.
        public static string JumpIfGreater(string label) => $"ja {label}";
        // JB  - Will jump if the first thing is less.
        public static string JumpIfLess(string label) => $"jb {label}";
    }
}