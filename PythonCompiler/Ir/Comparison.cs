namespace PythonCompiler.Ir;

//NOTE: Keep in sync with runtime!
public enum Comparison
{
    Eq,
    NotEq,
    Lt,
    LtE,
    Gt,
    GtE,
    
    //TODO: Remove when we have desugaring?
    In,
    NotIn,
    
    //TODO: What about these?
    Is,
    IsNot,
}