using PythonCompiler.Codegen;
using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler;

public static class Settings
{
    public static CallingConvention CallingConvention => OS.CallingConvention;
    public static OSPlatform OS;
    
}