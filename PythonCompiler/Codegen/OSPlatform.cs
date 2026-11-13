using System.Runtime.InteropServices;
using CallingConvention = PythonCompiler.Codegen.Assembly.CallingConvention;

namespace PythonCompiler.Codegen;

// public enum OSPlatform
// {
//     OSX,
//     Windows,
//     Linux
// }

public struct OSPlatform : IEquatable<OSPlatform>
{
    public static OSPlatform OSX { get; } = new("OSX")
    {
        NasmFormat = "macho64",
        ShortName = "osx",
        CallingConvention = CallingConvention.SysV
    };

    public static OSPlatform Windows { get; } = new("Windows")
    {
        NasmFormat = "win64",
        ShortName = "win",
        CallingConvention = CallingConvention.Windows
    };
    
    public static OSPlatform Linux { get; } = new("Linux")
    {
        NasmFormat = "elf64",
        ShortName = "linux",
        CallingConvention = CallingConvention.SysV
    };

    private OSPlatform(string name)
    { 
        Name = name;
    }
    
    public string Name { get; }
    public string ShortName { get; private set; }
    public string NasmFormat { get; private set; }
    public CallingConvention CallingConvention { get; private set; }
    
    
    public bool Equals(OSPlatform other)
    {
        return string.Equals(Name, other.Name, StringComparison.OrdinalIgnoreCase);
    }
    
    public override bool Equals(object? obj)
    {
        return obj is OSPlatform callConv && Equals(callConv);
    }

    public override int GetHashCode()
    {
        return Name == null ? 0 : StringComparer.OrdinalIgnoreCase.GetHashCode(Name);
    }

    public static bool operator ==(OSPlatform left, OSPlatform right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(OSPlatform left, OSPlatform right)
    {
        return !(left == right);
    }
    
    public static OSPlatform DetectHostOS()
    {
        if (OperatingSystem.IsWindows()) return Windows;
        if (OperatingSystem.IsLinux()) return Linux;
        if (OperatingSystem.IsMacOS()) return OSX;
        
        throw new Exception($"Unsupported host OS: {RuntimeInformation.OSDescription}");
    }
}