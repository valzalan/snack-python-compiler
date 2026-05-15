namespace PythonCompiler.Ir;

//NOTE: Keep in sync with runtime!
public enum PyType
{
    None,
    Int,
    Float,
    Boolean,
    String,
    List,
    Dict,
    Set,
    Tuple,

    //TODO:?
    // Pointer,

    //TODO:?
    // Method,
    Function,
    Class,
    Instance,
    //TODO: ??
    // Object,

    // Statically unknown type
    // This means it is handled (allocated and dereferenced) by runtime?
    //TODO: Rename to Pointer maybe? Well not really, there needs to be a regular unknown type for statically unknowns.
    //TODO: Rename to PyObject maybe?
    //Maybe add a separate ptr type later when we need it
    Unknown,
}