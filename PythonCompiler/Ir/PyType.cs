namespace PythonCompiler.Ir;

//TODO: This will have to be removed, rename for it's actual purpose after cleaned up.
//TODO: What is it's actual purpose?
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