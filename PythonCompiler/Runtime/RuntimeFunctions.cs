using System.Reflection;
using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Runtime;

public static class RuntimeFunctions
{
    public static ExternFunction StartRuntime = new("startRuntime");
    public static ExternFunction StopRuntime = new("stopRuntime");
    public static ExternFunction Error = new("error", 1);

    public static ExternFunction SetGlobal = new("setGlobal", 2);
    public static ExternFunction GetGlobal = new("getGlobal", 1);
    public static ExternFunction Globals = new("getGlobals");
    public static ExternFunction CreateCell = new("cell_create", 1);
    public static ExternFunction SetCurrentModule = new("setCurrentModule", 1);
    public static ExternFunction LoadModule = new("loadModule", 2);
    
    // Value boxing
    public static ExternFunction BoxInt = new("int_newFrom", 1);
    public static ExternFunction BoxFloat = new("float_newFrom", 1);
    public static ExternFunction Unbox = new("unbox", 1);

    // PyObject
    public static ExternFunction ConvertToBool = new("pyObject_convertToBool", 1);
    public static ExternFunction Compare = new("pyObject_cmp_obj", 3);
    
    // Binary operations
    public static ExternFunction Add = new("pyObject_add", 2);
    public static ExternFunction Sub = new("pyObject_sub", 2);
    public static ExternFunction Mult = new("pyObject_mult", 2);
    public static ExternFunction Div = new("pyObject_div", 2);
    public static ExternFunction FloorDiv = new("pyObject_floorDiv", 2);
    public static ExternFunction Mod = new("pyObject_mod", 2);
    public static ExternFunction Pow = new("pyObject_pow", 2);
    public static ExternFunction BitAnd = new("pyObject_bitAnd", 2);
    public static ExternFunction BitOr = new("pyObject_bitOr", 2);
    public static ExternFunction BitXor = new("pyObject_bitXor", 2);
    public static ExternFunction Lshift = new("pyObject_lshift", 2);
    public static ExternFunction Rshift = new("pyObject_rshift", 2);

    // Unary operations
    public static ExternFunction Neg = new("pyObject_neg", 1);
    public static ExternFunction Invert = new("pyObject_invert", 1);
    public static ExternFunction Not = new("pyObject_not", 1);

    // Boolean operations
    public static ExternFunction And = new("pyObject_and", 2);
    public static ExternFunction Or = new("pyObject_or", 2);

    // Iterator
    public static ExternFunction IteratorCreate = new("iterator_create", 1);
    public static ExternFunction IteratorNext = new("iterator_next", 1);

    // Dispatching operations
    public static ExternFunction GetItem = new("getItem", 2);
    public static ExternFunction SetItem = new("setItem", 3);
    public static ExternFunction GetSlice = new("getSlice", 4);
    public static ExternFunction SetAttribute = new("setAttribute", 3);
    public static ExternFunction GetAttribute = new("getAttribute", 3);
    public static ExternFunction HasAttribute = new("hasAttribute", 2);
    public static ExternFunction Call = new("callPyObject", 3);

    // Builtins
    public static ExternFunction Print = new("print", 0, true);
    public static ExternFunction Range = new("range_create", 0, true);
    // public static ExternFunction Len = new("len", 1);
    public static ExternFunction Zip = new("zip", 0, true);
    public static ExternFunction Abs = new("py_abs", 1);
    public static ExternFunction All = new("all", 1);
    public static ExternFunction Any = new("any", 1);
    public static ExternFunction Sum = new("sum", 1);
    public static ExternFunction Input = new("input", 1);
    public static ExternFunction Int = new("py_int", 1);
    public static ExternFunction Id = new("id", 1);
    public static ExternFunction List = new("list", 1);
    public static ExternFunction Tuple = new("tuple", 1);
    public static ExternFunction Set = new("set", 1);
    public static ExternFunction Dict = new("dict", 1);
    public static ExternFunction Bool = new("py_bool", 1);
    public static ExternFunction Hash = new("hash", 1);
    public static ExternFunction Iter = new("iter", 2);
    public static ExternFunction Next = new("next", 2);
    public static ExternFunction Ord = new("ord", 1);

    // List
    public static ExternFunction CreateList = new("list_create", 0, true);
    public static ExternFunction ListAppend = new("list_append", 2);

    // Tuple
    public static ExternFunction CreateTuple = new("tuple_create", 0, true);

    // Dict
    public static ExternFunction CreateDict = new("dict_create", 0, true);
    public static ExternFunction DictSetItem = new("dict_setItem", 3);
    public static ExternFunction DictGetValue = new("dict_getValue", 1);

    // Set
    public static ExternFunction CreateSet = new("set_create", 0, true);
    public static ExternFunction SetAdd = new("set_add", 2);
    public static ExternFunction SetRemove = new("set_remove", 2);

    // Classes
    public static ExternFunction CreateType = new("type_createUserType", 1, true);
    public static ExternFunction CreateSuper = new("super_create", 2);
    
    // Functions
    public static ExternFunction CreateFunction = new("function_create", 4);
    public static ExternFunction CreateSignature = new("signature_create", 7);
    
    // Module
    public static ExternFunction CreateModule = new("module_create", 2);
    
    // Slice
    public static ExternFunction CreateSlice = new("slice_create", 0, true);

    // Strings
    public static ExternFunction CreateString = new("str_create", 1);
    
    // Util
    public static ExternFunction AllocateArray = new("allocate_ptr_array", 0, true);

    public static List<string> GetAllNames()
    {
        return typeof(RuntimeFunctions).GetFields(BindingFlags.Public | BindingFlags.Static)
            .Where(f => f.FieldType == typeof(ExternFunction))
            .Select(f => ((ExternFunction) f.GetValue(null)).Name)
            .ToList();
    }
    
    public static Dictionary<string, ExternFunction> Builtins = new()
    {
        {"abs", Abs},
        {"all", All},
        {"any", Any},
        {"bool", Bool},
        {"dict", Dict},
        {"getattr", GetAttribute},
        {"globals", Globals},
        {"hasattr", HasAttribute},
        {"hash", Hash},
        {"id", Id},
        {"input", Input},
        {"int", Int},
        {"iter", Iter},
        {"next", Next},
        {"ord", Ord},
        // {"len", Len},
        {"list", List},
        {"print", Print},
        {"range", Range},
        {"set", Set},
        {"slice", CreateSlice},
        {"sum", Sum},
        {"super", CreateSuper},
        {"tuple", Tuple},
        {"zip", Zip},
    };
}