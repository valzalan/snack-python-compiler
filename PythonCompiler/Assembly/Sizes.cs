namespace PythonCompiler.Assembly;

// Reference: https://www.nasm.us/xdoc/2.13/html/nasmdocb.html
// public class Size
// {
//     public Size(string name, int bytes)
//     {
//         Name = name;
//         Bytes = bytes;
//     }
//
//     public string Name;
//     public int Bytes;
//
//     public override string ToString() => Name;
// }

public enum Size
{
    Byte = 1,
    Word = 2,
    Dword = 4,
    Qword = 8
}

// public static class Sizes
// {
//     public static Size Byte = new("BYTE", 1);
//     public static Size Word = new("WORD", 2);
//     public static Size DWord = new("DWORD", 4);
//     public static Size QWord = new("QWORD", 8);
// }