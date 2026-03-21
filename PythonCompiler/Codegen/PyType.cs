namespace PythonCompiler.Codegen;

//TODO: This enum is used for higher lvl python type logic, and lower lvl asm type logic too. Bit confusing.
//TODO: Or is it actually just for low lvl asm logic? Def check later.
// Might have to rename, there is no unknown python type? idk Figure out what it's actually used for and come up with a better name.
public enum PyType
{
    // C enum:
    // INT,    // 0
    // FLOAT,  // 1
    // BOOL,   // 2
    // STRING  // 3
    
    Int = 0,
    Float = 1,
    Boolean = 2,
    String = 3,
    //TODO: Double is not a PyType, but is required currently.
    Double,
    List,


    // Statically unknown type
    // This means it is handled (allocated and dereferenced) by runtime?
    //TODO: Rename to Pointer maybe? Well not really, there needs to be a regular unknown type for statically unknowns.
    //Maybe add a separate ptr type later when we need it
    Unknown,
}