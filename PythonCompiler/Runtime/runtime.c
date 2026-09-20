#include <stdio.h>
#include <stdlib.h>
#include <stdarg.h>
#include <math.h>
#include "runtime.h"
#include "extern.h"
#include "strings.h"
#include "util.h"
#include "modules/builtins.h"
#include "objects/function.h"
#include "objects/iterator.h"
#include "objects/method.h"
#include "objects/range.h"
#include "objects/super.h"

//TODO: There are a lot more things in globals eg.: {'__name__': '__main__', '__doc__': None, '__package__': None, '__loader__': <_frozen_importlib_external.SourceFileLoader object at 0x10bfec4d0>, '__spec__': None, '__builtins__': <module 'builtins' (built-in)>, '__file__': '/Users/macintosh/Projects/python-compiler/PythonCompiler/Input/test-script.py', '__cached__': None}
PyDict* mainGlobals;
PyDict* currentGlobals;
PyDict* modules;
Module* builtins;

Class* listClass;
Class* setClass;
Class* strClass;

PyObject* noneObject;
PyObject* trueObject;
PyObject* falseObject;

// NOTE: It seems like this attribute is not needed anymore
// __attribute__((force_align_arg_pointer))

void startRuntime() {
    // NOTE: This is only needed for running tests!
    setvbuf(stdout, NULL, _IONBF, 0);

    debugPrint("runtime.c:startRuntime\n");

    noneObject = calloc(1, sizeof(PyObject));
    noneObject->type = NONE;
    debugPrint("noneObject: %p\n", noneObject);

    trueObject = pyObject_create_bool(true);
    debugPrint("trueObject: %p\n", trueObject);

    falseObject = pyObject_create_bool(false);
    debugPrint("falseObject: %p\n", falseObject);

    mainGlobals = dict_create(0);
    dict_setItem(mainGlobals, str_create("__name__"), str_create("__main__"));
    currentGlobals = mainGlobals;

    builtins = builtins_initModule();
    modules = dict_create(0);
    dict_setItem(modules, str_create("builtins"), builtins);

    listClass = list_initClass();
    setClass = set_initClass();
    strClass = str_initClass();
}

void stopRuntime() {
    debugPrint("runtime.c:stopRuntime\n");
    // NOTE: We don't have to free because everything is released on program exit automatically
    // TODO: What to do here? something at some point maybe
}

//TODO: We could drop these functions with direct offset access later.
uint64_t unbox(PyObject* obj) {
    return obj->rawBits;
}

//TODO: Use ids instead of strings?
//TODO: Use an explicit int dict instead of PyDict?
void setGlobal(char* name, PyObject* obj) {
    dict_setItem(currentGlobals, str_create(name), obj);
}

//TODO: Use ids instead of strings?
//TODO: Use an explicit int dict instead of PyDict?
PyObject* getGlobal(char* name) {
    PyObject* global = dict_getItem(currentGlobals, str_create(name), false);
    if (global == NULL) {
        PyObject* builtin = dict_getItem(builtins->dict, str_create(name), false);
        if (builtin == NULL) {
            printf("NameError: name '%s' is not defined\n", name);
            panic();
        }
        return builtin;
    }
    return global;
}

PyDict* getGlobals() {
    //TODO: Is there a way to just somehow *know* the address and bake it in? this function call seems redundant.
    //TODO:  YESSS SAME WITH NONEOBJECT
    return currentGlobals;
}

void setCurrentModule(Module* module) {
    //TODO: "main" shouldn't be special. This null check won't work later.
    currentGlobals = module == NULL ? mainGlobals : module->dict;
}

PyObject* getItem(PyObject* container, PyObject* subscript) {
    debugPrint("getItem(container: %p, subscript: %p)\n", container, subscript);
    switch (container->type) {
        case LIST:
            return list_getItem((PyList*) container, subscript);
        case DICT:
            return dict_getItem((PyDict*) container, subscript, true);
        case TUPLE:
            return tuple_getItem((PyTuple*) container, subscript);
        case STRING:
            return (PyObject*) str_charAt_obj((PyString*) container, subscript);
        default:
            printf("RUNTIME ERROR: %d type does not support subscripting!\n", container->type);
            panic();
    }
}

void setItem(PyObject* container, PyObject* subscript, PyObject* value) {
    debugPrint("getItem(container: %p, subscript: %p)\n", container, subscript);
    switch (container->type) {
        case LIST:
            list_setItem((PyList*) container, subscript, value);
            break;
        case DICT:
            dict_setItem((PyDict*) container, subscript, value);
            break;
        default:
            printf("RUNTIME ERROR: %d type does not support subscripting!\n", container->type);
            panic();
    }
}

PyObject* getSlice(PyObject* container, PySlice* slice) {
    debugPrint("getSlice(container: %p, slice: %p)\n", container, slice);
    switch (container->type) {
        case LIST:
            return (PyObject*) list_slice((PyList*) container, slice);
        case TUPLE:
            return (PyObject*) tuple_slice((PyTuple*) container, slice);
        case RANGE:
            return (PyObject*) range_slice((Range*) container, slice);
        case STRING:
            return str_slice(container, slice);
        default:
            printf("RUNTIME ERROR: %d type does not support slicing!\n", container->type);
            panic();
    }
}

void setAttribute(PyObject* target, PyObject* attr, PyObject* value) {
    debugPrint("setAttribute(target: %p, attribute: %p, value: %p)\n", target, attr, value);
    switch (target->type) {
        case CLASS:
            class_setAttribute((Class*) target, attr, value);
            break;
        case INSTANCE:
            instance_setAttribute((Instance*) target, attr, value);
            break;
        case MODULE:
            module_setAttribute((Module*) target, attr, value);
            break;
        case FUNCTION:
            function_setAttribute((Function*) target, attr, value);
            break;
        default:
            printf("RUNTIME ERROR: setAttribute for type %d is not implemented!\n", target->type);
            panic();
    }
}

PyObject* getAttribute(PyObject* target, PyObject* attr, PyObject* defaultValue) {
    debugPrint("getAttribute(target: %p, attribute: %p)\n", target, attr);
    if (attr->type != STRING) {
        printf("RUNTIME ERROR: attribute name must be string\n");
        panic();
    }

    PyObject* value = NULL;

    switch (target->type) {
        case CLASS:
            value = class_getAttributeOrNull((Class*) target, attr);
            break;
        case INSTANCE:
            value = instance_getAttributeOrNull((Instance*) target, attr);
            break;
        case SUPER:
            value = super_getAttributeOrNull((Super*) target, attr);
            break;
        case LIST:
            value = bindAttribute(class_getAttributeOrNull(listClass, attr), target);
            break;
        case SET:
            value = bindAttribute(class_getAttributeOrNull(setClass, attr), target);
            break;
        case STRING:
            value = bindAttribute(class_getAttributeOrNull(strClass, attr), target);
            break;
        case MODULE:
            value = module_getAttributeOrNull((Module*) target, attr);
            break;
        case FUNCTION:
            value = function_getAttributeOrNull((Function*) target, attr);
            break;
        default:
            printf("RUNTIME ERROR: getAttribute for type %d is not implemented!\n", target->type);
            panic();
    }

    if (value != NULL) return value;
    if (defaultValue != NULL) return defaultValue;

    printf("AttributeError: attribute ");
    str_print(attr, true);
    printf(" not found!\n");
    panic();
}

PyObject* hasAttribute(PyObject* target, PyObject* attr) {
    debugPrint("hasAttribute(target: %p, attr: %p)\n", target, attr);
    if (attr->type != STRING) {
        printf("RUNTIME ERROR: attribute name must be string\n");
        panic();
    }

    PyObject* value = NULL;
    switch (target->type) {
        case CLASS:
            value = class_getAttributeOrNull((Class*) target, attr);
            break;
        case INSTANCE:
            value = instance_getAttributeOrNull((Instance*) target, attr);
            break;
        case SUPER:
            value = super_getAttributeOrNull((Super*) target, attr);
            break;
        case LIST:
            value = class_getAttributeOrNull(listClass, attr);
            break;
        case SET:
            value = class_getAttributeOrNull(setClass, attr);
            break;
        case STRING:
            value = class_getAttributeOrNull(strClass, attr);
            break;
        case MODULE:
            value = module_getAttributeOrNull((Module*) target, attr);
            break;
        case FUNCTION:
            value = function_getAttributeOrNull((Function*) target, attr);
            break;
        default:
            printf("RUNTIME ERROR: hasAttribute for type %d is not implemented!\n", target->type);
            panic();
    }

    return value == NULL ? falseObject : trueObject;
}


PyObject* callFunction(Function* func, int argc, PyObject** args, PyDict* kwargs) {
    debugPrint("callFunction(func: %p, argc: %d, args: %p, kwargs: %p)\n", func, argc, args, kwargs);

    Signature* sig = func->signature;

    const int standardCount = sig->standardParams->size;
    const int posOnlyCount = sig->posOnlyParams->size;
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
    for (int i = 0; i < min(positionalCount, argc); i++) bound[i + offset] = args[i];

    if (hasVararg) {
        int extra = argc > positionalCount ? argc - positionalCount : 0;
        PyObject* varargs[extra];
        for (int i = 0; i < extra; i++) varargs[i] = args[positionalCount + i];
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

        if (list_contains(sig->posOnlyParams, key)) {
            // TODO CHECK: positional-only name as keyword?
            if (hasKwarg) {
                dict_setItem(kwargDict, key, kwargs->values[i]);
                continue;
            }
            printf("TypeError: %s got some positional-only arguments passed as keyword arguments: ", func->name->data);
            printPyObject(key, true);
            printf("\n");
            panic();
        }

        int stdIndex = list_getIndex(sig->standardParams, key);
        if (stdIndex != -1) {
            int slot = posOnlyCount + stdIndex + offset;
            if (bound[slot] != 0) {
                printf("TypeError: %s got multiple values for argument ", func->name->data);
                str_print(sig->standardParams->head[stdIndex], true);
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
                str_print(sig->kwOnlyParams->head[kwIndex], true);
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

    for (int i = 0; i < positionalCount; i++) {
        if (bound[i + offset] != 0) continue;
        printf("TypeError: %s() missing required positional argument\n", func->name->data);
        panic();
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

    return call_native(func->ptr, slotCount + offset, bound);
}

// Prepends self, then defer to callFunction.
PyObject* callBound(Function* func, PyObject* self, int argc, PyObject** args, PyDict* kwargs) {
    debugPrint("callBound(func: %p, self: %p, argc: %d, argv: %p, kwargs: %p)\n", func, self, argc, args, kwargs);
    PyObject* bound[argc + 1];
    bound[0] = self;
    for (int i = 0; i < argc; i++) bound[i + 1] = args[i];
    return callFunction(func, argc + 1, bound, kwargs);
}

PyObject* instantiate(Class* cls, int argc, PyObject** args, PyDict* kwargs) {
    debugPrint("instantiate(cls: %p, argc: %d, argv: %p, kwargs: %p)\n", cls, argc, args, kwargs);
    Instance* inst = instance_create(cls);
    //TODO: Use string key only dict for attributes?
    // Yes, but ALSO, just store the init func ptr on class struct and check that?
    PyObject* init = class_getAttributeOrNull(cls, str_create("__init__"));
    if (init) callBound((Function*) init, (PyObject*) inst, argc, args, kwargs);
    return (PyObject*) inst;
}

PyObject* callPyObject(PyObject* callable, int argc, PyObject** args, PyDict* kwargs) {
    debugPrint("callPyObject(callable: %p, argc: %d, args: %p, kwargs: %p)\n", callable, argc, args, kwargs);

    switch (callable->type) {
        case FUNCTION:
            return callFunction((Function*) callable, argc, args, kwargs);
        case METHOD:
            Method* method = (Method*) callable;
            return callBound(method->func, method->self, argc, args, kwargs);
        case CLASS:
            return instantiate((Class*) callable, argc, args, kwargs);
        default:
            printf("RUNTIME ERROR: Object type is not callable!\n");
            panic();
    }
}

//TODO: Function pointer on PyObject maybe?
void printPyObject(PyObject* obj, bool quoteStrings) {
    debugPrint("printPyObject(obj: %p, quoteStrings: %d)\n", obj, quoteStrings);
    switch (obj->type) {
        case NONE:
            printf("None");
            break;
        case INT:
            printf("%lld", obj->intValue);
            break;
        case FLOAT:
            printf("%f", obj->floatValue);
            break;
        case BOOL:
            printf("%s", obj->boolValue ? "True" : "False");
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
        case CLASS:
            class_print((Class*) obj);
            break;
        case INSTANCE:
            instance_print((Instance*) obj);
            break;
        case MODULE:
            module_print((Module*) obj);
            break;
        case FUNCTION:
            function_print((Function*) obj);
            break;
        case ITERATOR:
            iterator_print((Iterator*) obj);
            break;
        default:
            printf("RUNTIME ERROR: Printing not implemented for type: %d\n", obj->type);
            panic();
    }
}

PyList* zip(int argc, ...) {
    Iterator* iterators[argc];
    va_list args;
    va_start(args, argc);
    for (int i = 0; i < argc; i++) {
        iterators[i] = iterator_create(va_arg(args, Iterable*));
    }
    va_end(args);

    PyList* result = list_create(0);
    bool hasNull = false;
    while(!hasNull) {
        PyTuple* tuple = tuple_create(0);
        for(int i = 0; i < argc; i++) {
            PyObject* item = iterator_next(iterators[i]);
            if (item == NULL) {
                hasNull = true;
                break;
            }
            tuple_append(tuple, item);
        }
        if (!hasNull) {
            list_append(result, (PyObject*) tuple);
        }
    }

    return result;
    // return iterator_create((Iterable*) result);
}

PyObject* py_abs(PyObject* obj) {
    switch (obj->type) {
        case INT:
            return pyObject_create_int(llabs(obj->intValue));
        case FLOAT:
            return pyObject_create_float(fabs(obj->floatValue));
        case BOOL:
            return pyObject_create_int(obj->boolValue);
        default:
            printf("RUNTIME ERROR: Value must be a number!\n");
            panic();
    }
}

PyObject* all(Iterable* iterable) {
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        if(!pyObject_convertToBool(item)) {
            return falseObject;
        }
        item = iterator_next(iterator);
    }
    return trueObject;
}

PyObject* any(Iterable* iterable) {
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        if(pyObject_convertToBool(item)) {
            return trueObject;
        }
        item = iterator_next(iterator);
    }
    return falseObject;
}

PyObject* py_bool(PyObject* obj) {
    return pyObject_convertToBool(obj) ? trueObject : falseObject;
}

//TODO: How to handle optional arguments? sum(iterable, start=0)?
// Probably with explicit other function

PyObject* sum(Iterable* iterable) {
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    PyObject* result = pyObject_create_int(0);
    while(item != NULL) {
        result = pyObject_add(result, item);
        item = iterator_next(iterator);
    }
    return result;
}

PyString* input(PyObject* prompt) {
    if (prompt != NULL) {
        printPyObject(prompt, false);
    }

    char* line = NULL;
    size_t cap = 0;
    ssize_t n = getline(&line, &cap, stdin);

    if (n < 0) {
        printf("RUNTIME ERROR: EOF when reading a line\n");
        panic();
    }

    if (n > 0 && line[n - 1] == '\n') {
        n--;
        if (n > 0 && line[n - 1] == '\r') n--;
    }

    return str_create_len(line, n);
}

PyObject* id(PyObject* obj) {
    return pyObject_create_int((uintptr_t) obj);
}

PyObject* hash(PyObject* obj) {
    return pyObject_create_int(pyObject_hash(obj));
}

// PyObject* sum_start(Iterable* iterable, int start) {
//
// }

//TODO: This should actually be a class registered at the module level and int() should call the constructor??
PyObject* py_int(PyObject* obj) {
    if (obj == NULL) return pyObject_create_int(0);
    switch (obj->type) {
        case INT: return obj;
        case FLOAT: return pyObject_create_int(obj->floatValue);
        case BOOL: return pyObject_create_int(obj->boolValue);
        default:
            printf("RUNTIME ERROR: Not yet supported.\n");
            panic();
    }
}

Iterator* iter(PyObject* obj, PyObject* sentinel) {
    if (sentinel != NULL) {
        printf("RUNTIME ERROR: sentinel param not yet supported!\n");
        panic();
    }

    //TODO: Better solution? Descriptor things maybe? something else?
    if (obj->type != LIST && obj->type != SET && obj->type != DICT
        && obj->type != STRING && obj->type != TUPLE) {
        printf("RUNTIME ERROR: object is not iterable\n");
        panic();
    }

    return iterator_create(obj);
}

PyObject* next(Iterator* iter, PyObject* defaultValue) {
    PyObject* item = iterator_next(iter);
    if (item == NULL && defaultValue != NULL) return defaultValue;
    if (item == NULL) {
        printf("StopIteration\n");
        panic();
    }
    return item;
}

PyObject* ord(PyObject* character) {
    if (character->type != STRING) {
        printf("RUNTIME ERROR: argument must be a string.\n");
        panic();
    }

    PyString* str = (PyString*) character;

    if (str->codePointLength != 1) {
        printf("RUNTIME ERROR: expected a string of length 1.\n");
        panic();
    }

    int width;
    unsigned int codePoint = utf8_decode((unsigned char*) str->data, &width);
    return pyObject_create_int(codePoint);
}

//TODO: mod should be a keyword argument!!!
// We have to register builtin functions the same way we do builtin type methods.

PyObject* py_pow(PyObject* base, PyObject* exp, PyObject* mod) {
    PyObject* powResult = pyObject_pow(base, exp);
    if (mod != NULL && mod->type != NONE) {
        if (mod->type != INT) {
            printf("RUNTIME ERROR: mod argument must be an integer.\n");
            panic();
        }
        if (mod->intValue == 0) {
            printf("RUNTIME ERROR: mod argument must be non-zero.\n");
            panic();
        }
        return pyObject_mod(powResult, mod);
    }
    return powResult;
}

//TODO: These would have to be added as symbols to the builtins module (class objects)
PyList* list(Iterable* iterable) {
    PyList* list = list_create(0);
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        list_append(list, item);
        item = iterator_next(iterator);
    }
    return list;
}

PyTuple* tuple(Iterable* iterable) {
    PyTuple* tuple = tuple_create(0);
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        tuple_append(tuple, item);
        item = iterator_next(iterator);
    }
    return tuple;
}

PySet* set(Iterable* iterable) {
    PySet* set = set_create(0);
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        set_add(set, item);
        item = iterator_next(iterator);
    }
    return set;
}

PyDict* dict(Iterable* iterable) {
    PyDict* dict = dict_create(0);
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        Iterator* subIterator = iterator_create((Iterable*) item);
        PyObject* key = iterator_next(subIterator);
        PyObject* value = iterator_next(subIterator);
        dict_setItem(dict, key, value);
        item = iterator_next(iterator);
    }
    return dict;
}