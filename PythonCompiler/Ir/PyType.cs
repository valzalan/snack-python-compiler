namespace PythonCompiler.Ir;

//NOTE: Keep in sync with runtime!
public enum PyType
{
    None,
    Int,
    Float,
    Boolean,
    String,
    //TODO: Double is not a PyType, but is required currently.
    // Double,
    List,


    // Statically unknown type
    // This means it is handled (allocated and dereferenced) by runtime?
    //TODO: Rename to Pointer maybe? Well not really, there needs to be a regular unknown type for statically unknowns.
    //Maybe add a separate ptr type later when we need it
    Unknown,
}