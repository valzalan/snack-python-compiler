using System.Reflection;
using PythonCompiler.Codegen.Assembly;

namespace PythonCompiler.Runtime;

public static class RuntimeFunctions
{
    public static ExternFunction StartRuntime = new("_startRuntime");
    public static ExternFunction StopRuntime = new("_stopRuntime");
    public static ExternFunction Error = new("_error", 1);

    public static ExternFunction SetGlobal = new("_setGlobal", 2);
    public static ExternFunction GetGlobal = new("_getGlobal", 1);
    public static ExternFunction Globals = new("_getGlobals");
    public static ExternFunction CreateCell = new("_cell_create", 1);
    public static ExternFunction SetCurrentModule = new("_setCurrentModule", 1);
    public static ExternFunction LoadModule = new("_loadModule", 2);
    
    // Value boxing
    public static ExternFunction BoxInt = new("_pyObject_create_int", 1);
    public static ExternFunction BoxFloat = new("_pyObject_create_float", 1);
    public static ExternFunction Unbox = new("_unbox", 1);

    // PyObject
    public static ExternFunction ConvertToBool = new("_pyObject_convertToBool", 1);
    public static ExternFunction Compare = new("_pyObject_cmp_obj", 3);
    
    // Binary operations
    public static ExternFunction Add = new("_pyObject_add", 2);
    public static ExternFunction Sub = new("_pyObject_sub", 2);
    public static ExternFunction Mult = new("_pyObject_mult", 2);
    public static ExternFunction Div = new("_pyObject_div", 2);
    public static ExternFunction FloorDiv = new("_pyObject_floorDiv", 2);
    public static ExternFunction Mod = new("_pyObject_mod", 2);
    public static ExternFunction Pow = new("_pyObject_pow", 2);
    public static ExternFunction BitAnd = new("_pyObject_bitAnd", 2);
    public static ExternFunction BitOr = new("_pyObject_bitOr", 2);
    public static ExternFunction BitXor = new("_pyObject_bitXor", 2);
    public static ExternFunction Lshift = new("_pyObject_lshift", 2);
    public static ExternFunction Rshift = new("_pyObject_rshift", 2);

    // Unary operations
    public static ExternFunction Neg = new("_pyObject_neg", 1);
    public static ExternFunction Invert = new("_pyObject_invert", 1);
    public static ExternFunction Not = new("_pyObject_not", 1);

    // Boolean operations
    public static ExternFunction And = new("_pyObject_and", 2);
    public static ExternFunction Or = new("_pyObject_or", 2);

    // Iterator
    public static ExternFunction IteratorCreate = new("_iterator_create", 1);
    public static ExternFunction IteratorNext = new("_iterator_next", 1);

    // Dispatching operations
    public static ExternFunction GetItem = new("_getItem", 2);
    public static ExternFunction SetItem = new("_setItem", 3);
    public static ExternFunction GetSlice = new("_getSlice", 4);
    public static ExternFunction SetAttribute = new("_setAttribute", 3);
    public static ExternFunction GetAttribute = new("_getAttribute", 3);
    public static ExternFunction HasAttribute = new("_hasAttribute", 2);
    public static ExternFunction Call = new("_callPyObject", 3);

    // Builtins
    public static ExternFunction Print = new("_print", 0, true);
    public static ExternFunction Range = new("_range_create", 0, true);
    // public static ExternFunction Len = new("_len", 1);
    public static ExternFunction Zip = new("_zip", 0, true);
    public static ExternFunction Abs = new("_py_abs", 1);
    public static ExternFunction All = new("_all", 1);
    public static ExternFunction Any = new("_any", 1);
    public static ExternFunction Sum = new("_sum", 1);
    public static ExternFunction Input = new("_input", 1);
    public static ExternFunction Int = new("_py_int", 1);
    public static ExternFunction Id = new("_id", 1);
    public static ExternFunction List = new("_list", 1);
    public static ExternFunction Tuple = new("_tuple", 1);
    public static ExternFunction Set = new("_set", 1);
    public static ExternFunction Dict = new("_dict", 1);
    public static ExternFunction Bool = new("_py_bool", 1);
    public static ExternFunction Hash = new("_hash", 1);
    public static ExternFunction Iter = new("_iter", 2);
    public static ExternFunction Next = new("_next", 2);
    public static ExternFunction Ord = new("_ord", 1);

    // List
    public static ExternFunction CreateList = new("_list_create", 0, true);
    public static ExternFunction ListAppend = new("_list_append", 2);

    // Tuple
    public static ExternFunction CreateTuple = new("_tuple_create", 0, true);

    // Dict
    public static ExternFunction CreateDict = new("_dict_create", 0, true);
    public static ExternFunction DictSetItem = new("_dict_setItem", 3);
    public static ExternFunction DictGetValue = new("_dict_getValue", 1);

    // Set
    public static ExternFunction CreateSet = new("_set_create", 0, true);
    public static ExternFunction SetAdd = new("_set_add", 2);
    public static ExternFunction SetRemove = new("_set_remove", 2);

    // Classes
    public static ExternFunction CreateClass = new("_class_create", 1, true);
    public static ExternFunction CreateInstance = new("_instance_create", 1);
    public static ExternFunction CreateSuper = new("_super_create", 2);
    
    // Functions
    public static ExternFunction CreateFunction = new("_function_create", 4);
    public static ExternFunction CreateSignature = new("_signature_create", 7);
    
    // Module
    public static ExternFunction CreateModule = new("_module_create", 2);
    
    // Slice
    public static ExternFunction CreateSlice = new("_slice_create", 0, true);

    // Strings
    public static ExternFunction CreateString = new("_str_create", 1);
    
    // Util
    public static ExternFunction AllocateArray = new("_allocate_ptr_array", 0, true);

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