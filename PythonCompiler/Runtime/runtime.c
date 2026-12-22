#include <stdio.h>
#include <stdlib.h>
#include <stdarg.h>
#include <math.h>
#include "runtime.h"
#include "extern.h"
#include "strings.h"
#include "util.h"
#include "modules/builtins.h"
#include "objects/bool.h"
#include "objects/float.h"
#include "objects/function.h"
#include "objects/iterator.h"
#include "objects/method.h"
#include "objects/int.h"
#include "objects/range.h"
#include "objects/super.h"
#include "objects/zip.h"

//TODO: There are a lot more things in globals eg.: {'__name__': '__main__', '__doc__': None, '__package__': None, '__loader__': <_frozen_importlib_external.SourceFileLoader object at 0x10bfec4d0>, '__spec__': None, '__builtins__': <module 'builtins' (built-in)>, '__file__': '/Users/macintosh/Projects/python-compiler/PythonCompiler/Input/test-script.py', '__cached__': None}
PyDict* mainGlobals;
PyDict* currentGlobals;
PyDict* modules;
Module* builtins;

PyType* noneType;

PyObject* noneObject;
PyBool* trueObject;
PyBool* falseObject;

// NOTE: It seems like this attribute is not needed anymore
// __attribute__((force_align_arg_pointer))

void startRuntime() {
    // NOTE: This is only needed for running tests!
    setvbuf(stdout, NULL, _IONBF, 0);

    debugPrint("---------------- runtime init started ----------------\n");

    sig_func_posOnly1 = signature_create(0, 1, 0, 0, 0, 0, 0);
    sig_func_posOnly2 = signature_create(0, 2, 0, 0, 0, 0, 0);
    sig_func_posOnly3 = signature_create(0, 3, 0, 0, 0, 0, 0);

    sig_method_posOnly0 = signature_create(0, 1, 0, 0, 0, 0, 0);
    sig_method_posOnly1 = signature_create(0, 2, 0, 0, 0, 0, 0);
    sig_method_posOnly2 = signature_create(0, 3, 0, 0, 0, 0, 0);
    sig_method_posOnly3 = signature_create(0, 4, 0, 0, 0, 0, 0);

    allocSingletons();
    allocTypes();
    initSingletons();
    initTypes();

    mainGlobals = dict_create(0);
    dict_setItem(mainGlobals, (PyObject*) str_create("__name__"), (PyObject*) str_create("__main__"));
    currentGlobals = mainGlobals;

    modules = dict_create(0);
    builtins = builtins_initModule();
    dict_setItem(modules, (PyObject*) str_create("builtins"), (PyObject*) builtins);

    debugPrint("---------------- runtime init finished ----------------\n");
}

void stopRuntime() {
    debugPrint("runtime.c:stopRuntime\n");
    // NOTE: We don't have to free because everything is released on program exit automatically
    // TODO: What to do here? something at some point maybe
}

void allocSingletons() {
    noneObject = calloc(1, sizeof(PyObject));
    debugPrint("noneObject: %p\n", noneObject);
    trueObject = calloc(1, sizeof(PyBool));
    debugPrint("trueObject: %p\n", trueObject);
    falseObject = calloc(1, sizeof(PyBool));
    debugPrint("falseObject: %p\n", falseObject);
}

void allocTypes() {
    objType = calloc(1, sizeof(PyType));
    typeType = calloc(1, sizeof(PyType));
    noneType = calloc(1, sizeof(PyType));
    intType = calloc(1, sizeof(PyType));
    floatType = calloc(1, sizeof(PyType));
    boolType = calloc(1, sizeof(PyType));
    dictType = calloc(1, sizeof(PyType));
    listType = calloc(1, sizeof(PyType));
    setType = calloc(1, sizeof(PyType));
    strType = calloc(1, sizeof(PyType));
    tupleType = calloc(1, sizeof(PyType));
    sliceType = calloc(1, sizeof(PyType));
    rangeType = calloc(1, sizeof(PyType));
    superType = calloc(1, sizeof(PyType));
    zipType = calloc(1, sizeof(PyType));
    funcType = calloc(1, sizeof(PyType));
}

void initSingletons() {
    noneObject->typeTag = NONE;
    noneObject->type = noneType;

    trueObject->base.typeTag = BOOL;
    trueObject->base.type = boolType;
    trueObject->value = true;

    falseObject->base.typeTag = BOOL;
    falseObject->base.type = boolType;
    falseObject->value = false;
}

void initTypes() {
    obj_initType();
    type_initType();
    int_initType();
    float_initType();
    bool_initType();
    dict_initType();
    list_initType();
    set_initType();
    str_initType();
    tuple_initType();
    slice_initType();
    range_initType();
    super_initType();
    zip_initType();
    function_initType();

    type_initFor(noneType, "NoneType", 1, objType);
}

//TODO: We could drop these functions with direct offset access later.
//TODO: This is not actually used currently?
uint64_t unbox(PyObject* obj) {
    switch (obj->typeTag) {
        case INT: return ((PyInt*)obj)->value;
        case FLOAT: return ((PyFloat*)obj)->value;
        case BOOL: return ((PyBool*)obj)->value;
        default: error_fmt("Unboxing type %d is not supported.", obj->typeTag);
    }
}

//TODO: Use ids instead of strings?
//TODO: Use an explicit int dict instead of PyDict?
void setGlobal(char* name, PyObject* obj) {
    dict_setItem(currentGlobals, (PyObject*) str_create(name), obj);
}

//TODO: Use ids instead of strings?
//TODO: Use an explicit int dict instead of PyDict?
PyObject* getGlobal(char* name) {
    PyObject* global = dict_getItem(currentGlobals, (PyObject*) str_create(name), false);
    if (global == NULL) {
        PyObject* builtin = dict_getItem(builtins->dict, (PyObject*) str_create(name), false);
        if (builtin == NULL) {
            printf("NameError: name '%s' is not defined\n", name);
            panic();
        }
        return builtin;
    }
    return global;
}

PyDict* getGlobals() {
    //TODO: This function is redundant, use the memory address directly instead! (Like with noneObject etc.)
    return currentGlobals;
}

void setCurrentModule(Module* module) {
    //TODO: "main" shouldn't be special. This null check won't work later.
    currentGlobals = module == NULL ? mainGlobals : module->dict;
}

Module* loadModule(PyString* name, ModuleInitFunc init) {
    debugPrint("loadModule(name: %s)\n", name->data);
    Module* module = (Module*) dict_getItem(modules, (PyObject*) name, false);
    if (module != NULL) return module;
    module = init();
    dict_setItem(modules, (PyObject*) name, (PyObject*) module);
    return module;
}

PyObject* getItem(PyObject* container, PyObject* subscript) {
    debugPrint("getItem(container: %p, subscript: %p)\n", container, subscript);
    switch (container->typeTag) {
        case LIST:
            return list_getItem((PyList*) container, subscript);
        case DICT:
            return dict_getItem((PyDict*) container, subscript, true);
        case TUPLE:
            return tuple_getItem((PyTuple*) container, subscript);
        case STRING:
            return (PyObject*) str_charAt_obj((PyString*) container, subscript);
        case RANGE:
            return range_getItem((Range*) container, subscript);
        default:
            printf("RUNTIME ERROR: %d type does not support subscripting!\n", container->typeTag);
            panic();
    }
}

void setItem(PyObject* container, PyObject* subscript, PyObject* value) {
    debugPrint("getItem(container: %p, subscript: %p)\n", container, subscript);
    switch (container->typeTag) {
        case LIST:
            list_setItem((PyList*) container, subscript, value);
            break;
        case DICT:
            dict_setItem((PyDict*) container, subscript, value);
            break;
        default:
            printf("RUNTIME ERROR: %d type does not support subscripting!\n", container->typeTag);
            panic();
    }
}

PyObject* getSlice(PyObject* container, PySlice* slice) {
    debugPrint("getSlice(container: %p, slice: %p)\n", container, slice);
    switch (container->typeTag) {
        case LIST:
            return (PyObject*) list_slice((PyList*) container, slice);
        case TUPLE:
            return (PyObject*) tuple_slice((PyTuple*) container, slice);
        case RANGE:
            return (PyObject*) range_slice((Range*) container, slice);
        case STRING:
            return (PyObject*) str_slice((PyString*) container, slice);
        default:
            printf("RUNTIME ERROR: %d type does not support slicing!\n", container->typeTag);
            panic();
    }
}

void setAttribute(PyObject* target, PyObject* attr, PyObject* value) {
    debugPrint("setAttribute(target: %p, attribute: %p, value: %p)\n", target, attr, value);
    if (target->type->setattr != NULL) {
        target->type->setattr(target, attr, value);
    } else {
        error_fmt("'%s' does not support setting attributes.", target->type->name);
    }
}

//TODO:
// getattr(object, name, /)
// getattr(object, name, default, /)
PyObject* getAttribute(PyObject* target, PyObject* attr, PyObject* defaultValue) {
    debugPrint("getAttribute(target: %p, attribute: %p)\n", target, attr);
    if (attr->type != strType) error("attribute name must be a string");
    if (target->type->getattr == NULL) error_fmt("'%s' does not support getting attributes.", target->type->name);

    PyObject* value = target->type->getattr(target, attr);
    if (value != NULL) return value;
    if (defaultValue != NULL) return defaultValue;
    error_fmt("attribute '%s' not found", ((PyString*)attr)->data);

    // PyObject* value = target->type->getattr(target, attr);
    // switch (target->typeTag) {
    //     case TYPE:
    //         value = type_getAttributeOrNull((PyType*) target, attr);
    //         break;
    //     case OBJECT:
    //         value = obj_getAttributeOrNull(target, attr);
    //         break;
    //     case SUPER:
    //         value = super_getAttributeOrNull((Super*) target, attr);
    //         break;
    //     case LIST:
    //         value = bindAttribute(type_getAttributeOrNull(listType, attr), target);
    //         break;
    //     case SET:
    //         value = bindAttribute(type_getAttributeOrNull(setType, attr), target);
    //         break;
    //     case STRING:
    //         value = bindAttribute(type_getAttributeOrNull(strType, attr), target);
    //         break;
    //     case MODULE:
    //         value = module_getAttributeOrNull((Module*) target, attr);
    //         break;
    //     case FUNCTION:
    //         value = function_getAttributeOrNull((Function*) target, attr);
    //         break;
    //     default:
    //         printf("RUNTIME ERROR: getAttribute for type %d is not implemented!\n", target->typeTag);
    //         panic();
    // }
}

PyObject* hasAttribute(PyObject* target, PyObject* attr) {
    debugPrint("hasAttribute(target: %p, attr: %p)\n", target, attr);
    return bool_from(target->type->getattr(target, attr) != NULL);
}

PyObject* callFunction(Function* func, PyList* args, PyDict* kwargs) {
    debugPrint("callFunction(func: %p, args: %p, kwargs: %p)\n", func, args, kwargs);
    const int argc = args->size;

    Signature* sig = func->signature;

    const int standardCount = sig->standardParams->size;
    const int posOnlyCount = sig->posOnlyCount;
    const int kwOnlyCount = sig->kwOnlyParams->size;
    const int positionalCount = posOnlyCount + standardCount;
    const bool hasVararg = sig->vararg != NULL;
    const bool hasKwarg = sig->kwarg != NULL;

    // Slot layout: [positional... , *vararg , keyword-only... , **kwarg]
    const int varargSlot = positionalCount;
    const int kwOnlyBase = positionalCount + (hasVararg ? 1 : 0);
    const int kwargSlot = kwOnlyBase + kwOnlyCount;
    const int slotCount = kwargSlot + (hasKwarg ? 1 : 0);
    const int offset = func->env != NULL ? 1 : 0;

    PyObject* bound[slotCount + offset];
    if (func->env != NULL) bound[0] = (PyObject*) func->env;

    for (int i = 0; i < slotCount; i++) bound[i + offset] = 0;

    if (!hasVararg && argc > positionalCount) {
        printf("TypeError: %s takes %d positional arguments but %d were given\n", func->name->data, positionalCount, argc);
        panic();
    }

    // Positional args
    for (int i = 0; i < min(positionalCount, argc); i++) bound[i + offset] = args->head[i];

    if (hasVararg) {
        int extra = argc > positionalCount ? argc - positionalCount : 0;
        PyObject* varargs[extra];
        for (int i = 0; i < extra; i++) varargs[i] = args->head[positionalCount + i];
        bound[varargSlot + offset] = (PyObject*) tuple_createFromArray(extra, varargs);
    }

    PyDict* kwargDict = NULL;
    if (hasKwarg) {
        kwargDict = dict_create(0);
        bound[kwargSlot + offset] = (PyObject*) kwargDict;
    }

    // Keyword args
    for (int i = 0; i < kwargs->size; i++) {
        PyObject* key = kwargs->keys[i];

        int stdIndex = list_getIndex(sig->standardParams, key);
        if (stdIndex != -1) {
            int slot = posOnlyCount + stdIndex + offset;
            if (bound[slot] != 0) {
                printf("TypeError: %s got multiple values for argument ", func->name->data);
                str_print((PyString*) sig->standardParams->head[stdIndex], true);
                printf("\n");
                panic();
            }
            bound[slot] = kwargs->values[i];
            continue;
        }

        // keyword-only params
        int kwIndex = list_getIndex(sig->kwOnlyParams, key);
        if (kwIndex != -1) {
            int slot = kwOnlyBase + kwIndex + offset;
            if (bound[slot] != 0) {
                //(https://docs.python.org/3/reference/expressions.html#calls:~:text=If%20the%20slot%20is%20already%20filled%2C%20a%20TypeError%20exception%20is%20raised.)
                printf("TypeError: %s got multiple values for keyword argument ", func->name->data);
                str_print((PyString*) sig->kwOnlyParams->head[kwIndex], true);
                printf("\n");
                panic();
            }
            bound[slot] = kwargs->values[i];
            continue;
        }

        if (hasKwarg) {
            dict_setItem(kwargDict, key, kwargs->values[i]);
        } else {
            printf("TypeError: %s got an unexpected keyword argument ", func->name->data);
            printPyObject(key, true);
            printf("\n");
            panic();
        }
    }

    // Default args
    for (int i = sig->defaultArgs->size - 1; i >= 0; i--) {
        int slot = offset + positionalCount - sig->defaultArgs->size + i;
        if (bound[slot] == 0) {
            bound[slot] = sig->defaultArgs->head[i];
        }
    }

    if (!func->isBuiltin) {
        for (int i = 0; i < positionalCount; i++) {
            if (bound[i + offset] != 0) continue;
            printf("TypeError: %s() missing required positional argument\n", func->name->data);
            panic();
        }
    }

    // KwOnly defaults
    for (int i = 0; i < kwOnlyCount; i++) {
        int slot = kwOnlyBase + i + offset;
        if (bound[slot] != 0) continue;

        PyObject* name = sig->kwOnlyParams->head[i];
        PyObject* value = sig->kwOnlyDefaults != NULL ? dict_getItem(sig->kwOnlyDefaults, name, false) : NULL;

        if (value != NULL) {
            bound[slot] = value;
        } else {
            printf("TypeError: %s missing required keyword-only argument: ", func->name->data);
            printPyObject(name, true);
            printf("\n");
            panic();
        }
    }

    //TODO: We could maybe return noneObject here if sig is IsVoid?
    return call_native(func->ptr, slotCount + offset, bound);
}

// Prepends self, then defer to callFunction.
PyObject* callBound(Function* func, PyObject* self, PyList* args, PyDict* kwargs) {
    debugPrint("callBound(func: %p, self: %p, args: %p, kwargs: %p)\n", func, self, args, kwargs);
    list_prepend(args, self);
    return callFunction(func, args, kwargs);
}

// PyObject* instantiate(PyType* cls, PyList* args, PyDict* kwargs) {
//     debugPrint("instantiate(cls: %p, args: %p, kwargs: %p)\n", cls, args, kwargs);
//     Instance* inst = instance_create(cls);
//     PyObject* init = type_getAttributeOrNull(cls, (PyObject*) str_create("__init__"));
//     if (init) callBound((Function*) init, (PyObject*) inst, args, kwargs);
//     return (PyObject*) inst;
// }

PyObject* callPyObject(PyObject* callable, PyList* args, PyDict* kwargs) {
    debugPrint("callPyObject(callable: %p, args: %p, kwargs: %p)\n", callable, args, kwargs);

    switch (callable->typeTag) {
        case FUNCTION:
            return callFunction((Function*) callable, args, kwargs);
        case METHOD:
            Method* method = (Method*) callable;
            return callBound(method->func, method->self, args, kwargs);
        case TYPE:
            PyType* type = (PyType*) callable;
            return type->call(type, args, kwargs);
            // return instantiate((PyType*) callable, args, kwargs);
        default:
            error_fmt("Object type %d is not callable!", callable->typeTag);
    }
}

//TODO: Function pointer on PyObject maybe?
void printPyObject(PyObject* obj, bool quoteStrings) {
    debugPrint("printPyObject(obj: %p, quoteStrings: %d)\n", obj, quoteStrings);
    switch (obj->typeTag) {
        case NONE:
            printf("None");
            break;
        case INT:
            int_print((PyInt*) obj);
            break;
        case FLOAT:
            // float_print((PyFloat*) obj);
            break;
        case BOOL:
            bool_print((PyBool*) obj);
            break;
        case STRING:
            str_print((PyString*) obj, quoteStrings);
            break;
        case LIST:
            list_print((PyList*) obj);
            break;
        case TUPLE:
            tuple_print((PyTuple*) obj);
            break;
        case DICT:
            dict_print((PyDict*) obj);
            break;
        case SET:
            set_print((PySet*) obj);
            break;
        case RANGE:
            range_print((Range*) obj);
            break;
        case SLICE:
            slice_print((PySlice*) obj);
            break;
        case TYPE:
            // type_print((PyType*) obj);
            break;
        case OBJECT:
            // obj_print(obj);
            break;
        case MODULE:
            module_print((Module*) obj);
            break;
        case FUNCTION:
            // function_print((Function*) obj);
            break;
        case ITERATOR:
            iterator_print((Iterator*) obj);
            break;
        case ZIP:
            zip_print((Zip*) obj);
            break;
        default:
            error_fmt("Printing not implemented for type: %d", obj->typeTag);
    }
}

void error_fmt(const char* msg, ...) {
    printf("RUNTIME ERROR: ");

    va_list args;
    va_start(args, msg);
    vprintf(msg, args);
    va_end(args);

    printf("\n");
    panic();
}

void error(char* msg) {
    printf("RUNTIME ERROR: %s\n", msg);
    panic();
}