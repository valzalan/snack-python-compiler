using PythonCompiler.PythonAst;

namespace PythonCompiler.Assembly;

// NOTE: x86-64 Intel CoreI7 MacOs
// TODO: Avoid name collisions later
public partial class Generator
{
    // public static List<SourceLine> SourceLines = [];
    public List<Subroutine> Subroutines = [];
    
    public static string EntryPointLabelName = "_main";
    
    public void ProcessModule(Module module)
    {
        var main = new Builder();
        main.AddInstructions(module.Body);
        main.AddExitInstructions();
        Subroutines.Add(CreateSubroutine(EntryPointLabelName, main));
    }

    public void Prepare()
    {
        AddPrintSubroutines();
    }

    // Value to print should be in RDI before calling
    public void AddPrintSubroutines()
    {
        var print = new Builder();
        print.SaveRegisters([Registers.Return_RAX, Registers.RCX]);
        // zero rax before call to printf
        print.ResetRegisters([Registers.Return_RAX]);
        print.CallFunction("_printf", 8);
        print.RestoreRegisters([Registers.RCX, Registers.Return_RAX]);
        print.Emit(new Instructions.Ret());
        Subroutines.Add(CreateSubroutine("print", print));
        
        var printInt = new Builder();
        // set 2nd parameter (value to print)
        printInt.Emit(new Instructions.Mov(Registers.RSI, Registers.RDI));
        // set 1st parameter (format)
        printInt.Emit(new Instructions.Lea(Registers.RDI, PrintfIntFormat.Address));
        printInt.Emit(new Instructions.Call("print"));
        Subroutines.Add(CreateSubroutine("printInt", printInt));
    }

    public Subroutine CreateSubroutine(string name, Builder builder)
    {
        return new Subroutine(name, builder.Lines);
    }

    public string GenerateAssemblyFileContent()
    {
        var result = PreprocessorStr;
        result += TextSectionStr;

        foreach (var subroutine in Subroutines)
        {
            result += subroutine;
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
        global {EntryPointLabelName}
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
    public Subroutine(string name, List<SourceLine> lines)
    {
        Label = new Label(name);
        Lines = lines;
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