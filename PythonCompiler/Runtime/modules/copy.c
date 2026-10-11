#include "copy.h"
#include <stddef.h>
#include "runtime.h"
#include "util.h"
#include "objects/function.h"
#include "objects/set.h"

Module* copy_initModule() {
    Module* module = module_create(str_create("copy"), NULL);

    Signature* copySig = signature_create(0, 0, list_fromStrings(1, "obj"), 0, 0, 0, 0);
    registerBuiltinFuncWithParams(module, "copy", copy_copy, copySig);

    return module;
}

PyObject* copy_copy(PyObject* obj) {
    switch (obj->typeTag) {
        case LIST: return (PyObject*) list_copy((PyList*) obj);
        case DICT: return (PyObject*) dict_copy((PyDict*) obj);
        case SET: return (PyObject*) set_copy((PySet*) obj);
        case INSTANCE: return (PyObject*) instance_copy((Instance*) obj);

        // Immutable values, return the obj itself
        case NONE:
        case INT:
        case FLOAT:
        case BOOL:
        case STRING:
        case TUPLE:
        case RANGE:
        case SLICE:
        case FUNCTION:
        case METHOD:
        case TYPE:
            return obj;

        default:
            error_fmt("copy.copy() is not supported for type %d", obj->typeTag);
        }
}
