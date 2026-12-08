using PythonCompiler.Codegen;
using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler;

public static class Settings
{
    public static CallingConvention CallingConvention => OS.CallingConvention;
    public static OSPlatform OS;
    public static string InputPath;
    public static string InputDirectory;
    public static string InputFileName;
    public static string OutputName;
    public static string OutputPath;
}