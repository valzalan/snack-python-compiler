using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

// NOTE: x86-64 Intel CoreI7 MacOs
// TODO: Avoid name collisions later
public partial class Generator
{
    // public static List<SourceLine> SourceLines = [];
    public List<Subroutine> Subroutines = [];
    
    public static Label MainLabel = new("_main");
    
    public void ProcessModule(Module module)
    {
        var main = new Builder();
        main.AddInstructions(module.Body);
        main.AddExitInstructions();
        Subroutines.Add(new Subroutine(MainLabel, main));
    }

    public void Prepare()
    {
        AddPrintSubroutines();
    }
    
    public static Label PrintLabel = new("print");
    public static Label PrintIntLabel = new("printInt");
    public static Label PrintBoolLabel = new("printBool");
    public static Label PrintStrLabel = new("printStr");

    // Value to print should be in RDI before calling
    public void AddPrintSubroutines()
    {
        var print = new Builder();
        print.SaveRegisters([Registers.RAX, Registers.RCX]);
        // zero rax before call to printf
        print.ResetRegisters([Registers.RAX]);
        print.CallFunction("_printf", 8);
        print.RestoreRegisters([Registers.RCX, Registers.RAX]);
        print.Emit(new Instructions.Ret());
        Subroutines.Add(new Subroutine(PrintLabel, print));

        // NOTE: Needed to avoid segfaults...?
        var printStr = new Builder();
        printStr.Emit(new Instructions.Call(PrintLabel));
        printStr.Emit(new Instructions.Ret());
        Subroutines.Add(new Subroutine(PrintStrLabel, printStr));
        
        var printInt = new Builder();
        // set 2nd parameter (value to print)
        printInt.Emit(new Instructions.Mov(Registers.RSI, Registers.RDI));
        // set 1st parameter (format)
        printInt.Emit(new Instructions.Lea(Registers.RDI, PrintfIntFormat.Address));
        printInt.Emit(new Instructions.Call(PrintLabel));
        printInt.Emit(new Instructions.Ret());
        Subroutines.Add(new Subroutine(PrintIntLabel, printInt));

        var printBool = new Builder();
        printBool.Emit(new Instructions.Compare(Registers.RDI, 0));
        printBool.Emit(new Instructions.JumpIfEqual(".false"));
        printBool.Emit(new Instructions.Lea(Registers.RDI, BoolTrue.Address));
        printBool.Emit(new Instructions.Call(PrintLabel));
        printBool.Emit(new Instructions.Ret());
        printBool.Emit(new LocalLabel(".false"));
        printBool.Emit(new Instructions.Lea(Registers.RDI, BoolFalse.Address));
        printBool.Emit(new Instructions.Call(PrintLabel));
        printBool.Emit(new Instructions.Ret());
        Subroutines.Add(new Subroutine(PrintBoolLabel, printBool));
    }

    public string GenerateAssemblyFileContent()
    {
        var result = PreprocessorStr;
        result += TextSectionStr;

        result += "\n";
        foreach (var subroutine in Subroutines)
        {
            result += subroutine;
            result += "\n";
        }

        result += DataSectionStr;
        
        foreach (var item in StringConstants)
        {
            result += item;
        }
        
        return result;
    }
    
    public string PreprocessorStr = 
        $"""
        global {MainLabel.Name}
        extern _printf
        
        """;

    public static string TextSectionStr = "section .text\n";
    public static string DataSectionStr = "section .data\ndefault rel\n";
    
    public static StringConstant PrintfIntFormat = new("printfIntFormat", "%d");
    public static StringConstant BoolTrue = new("boolTrue", "True");
    public static StringConstant BoolFalse = new("boolFalse", "False");
    public static List<StringConstant> StringConstants = [PrintfIntFormat, BoolTrue, BoolFalse];

    public static StringConstant AddStringConstant(string value, string? name = null)
    {
        name ??= $"strConst{StringConstants.Count}";
        var strConst = new StringConstant(name, value);
        StringConstants.Add(strConst);
        return strConst;
    }
}

public class StringConstant
{
    public StringConstant(string name, string value)
    {
        Name = name;
        Value = value;
        Address = new MemoryLocation(name);
    }

    public string Name;
    public string Value;
    public MemoryLocation Address;

    public override string ToString()
    {
        // NOTE: '10': newline character
        // NOTE: '0': closing zero
        // NOTE: Python print() prints with a closing newline by default
        return $"""
                   {Name}:
                   db "{Value}", 10, 0
                   
                """;
    }
}

public class Subroutine
{
    public Subroutine(Label label, Builder builder)
    {
        Label = label;
        Lines = builder.Lines;
    }

    public Label Label;
    public List<SourceLine> Lines;

    public override string ToString()
    {
        var result = Label.ToString();
        foreach (var line in Lines)
        {
            result += line;
        }
        return result;
    }
}