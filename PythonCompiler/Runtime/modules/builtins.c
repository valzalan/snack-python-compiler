#include "builtins.h"

#include <math.h>
#include <stddef.h>
#include <stdio.h>
#include <stdlib.h>

#include "extern.h"
#include "runtime.h"
#include "util.h"
#include "objects/range.h"
#include "objects/set.h"
#include "objects/super.h"
#include "objects/tuple.h"
#include "objects/zip.h"

Module* builtins_initModule() {
    Module* builtins = module_create(str_create("builtins"), NULL);

    Signature* argsSig = signature_create(0, 0, 0, 0, 0, "args", 0);

    registerBuiltinFuncWithParams(builtins, "abs", builtins_abs, sig_func_posOnly1);

    Signature* zipSig = signature_create(0, 0, 0, list_fromStrings(1, "strict"), dict_create(2, str_create("strict"), falseObject), "iterables", 0);
    registerBuiltinFuncWithParams(builtins, "zip", zip_create, zipSig);

    registerBuiltinFuncWithParams(builtins, "all", builtins_all, sig_func_posOnly1);
    registerBuiltinFuncWithParams(builtins, "any", builtins_any, sig_func_posOnly1);

    // Signature* boolSig = signature_create(list_create(1, falseObject), 1, 0, 0, 0, 0, 0);
    // registerBuiltinFuncWithParams(builtins, "bool", pyObject_convertToBoolObj, boolSig);
    module_setAttribute(builtins, str_create("bool"), boolType);

    // Signature* dictSig = signature_create(0, 1, 0, 0, 0, 0, "kwargs");
    // registerBuiltinFuncWithParams(builtins, "dict", builtins_dict, dictSig);
    module_setAttribute(builtins, str_create("dict"), dictType);

    //TODO:
    // class float(number=0.0, /)
    // class float(string, /)
    // Signature* floatSig = signature_create(list_create(1, pyObject_create_int(0)), 1, 0, 0, 0, 0, 0);
    // registerBuiltinFuncWithParams(builtins, "float", builtins_float, floatSig);
    module_setAttribute(builtins, str_create("float"), floatType);

    registerBuiltinFuncWithParams(builtins, "getattr", getAttribute, sig_func_posOnly3);
    registerBuiltinFunc(builtins, "globals", getGlobals);
    registerBuiltinFuncWithParams(builtins, "hasattr", hasAttribute, sig_func_posOnly2);
    registerBuiltinFuncWithParams(builtins, "hash", builtins_hash, sig_func_posOnly1);
    registerBuiltinFuncWithParams(builtins, "id", builtins_id, sig_func_posOnly1);
    registerBuiltinFuncWithParams(builtins, "input", builtins_input, sig_func_posOnly1);

    //TODO:
    // class int(number=0, /)
    // class int(string, /, base=10)
    // Signature* intSig = signature_create(list_create(1, pyObject_create_int(0)), 1, 0, 0, 0, 0, 0);
    // registerBuiltinFuncWithParams(builtins, "int", builtins_int, intSig);
    module_setAttribute(builtins, str_create("int"), intType);

    registerBuiltinFuncWithParams(builtins, "iter", builtins_iter, sig_func_posOnly2);
    registerBuiltinFuncWithParams(builtins, "len", builtins_len, sig_func_posOnly1);
    // registerBuiltinFuncWithParams(builtins, "list", builtins_list, sig_func_posOnly1);
    module_setAttribute(builtins, str_create("list"), listType);
    registerBuiltinFuncWithParams(builtins, "next", builtins_next, sig_func_posOnly2);
    module_setAttribute(builtins, str_create("object"), objType);
    registerBuiltinFuncWithParams(builtins, "ord", builtins_ord, sig_func_posOnly1);

    Signature* powSig = signature_create(list_create(1, noneObject), 0, list_fromStrings(3, "base", "exp", "mod"), 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "pow", builtins_pow, powSig);

    //TODO:
    // print(*objects, sep=' ', end='\n', file=None, flush=False)
    Signature* printSig = signature_create(0, 0, 0, 0, 0, "objects", 0);
    registerBuiltinFuncWithParams(builtins, "print", builtins_print, printSig);

    registerBuiltinFuncWithParams(builtins, "range", builtins_range, argsSig);

    // Signature* setSig = signature_create(list_create(1, set_create(0)), 1, 0, 0, 0, 0, 0);
    // registerBuiltinFuncWithParams(builtins, "set", builtins_set, setSig);
    module_setAttribute(builtins, str_create("set"), setType);

    registerBuiltinFuncWithParams(builtins, "setattr", setAttribute, sig_func_posOnly3);
    //TODO:
    // class str(*, encoding='utf-8', errors='strict')
    // class str(object)
    // class str(object, encoding, errors='strict')
    // class str(object, *, errors)
    module_setAttribute(builtins, str_create("str"), strType);

    registerBuiltinFuncWithParams(builtins, "slice", builtins_slice, argsSig);

    Signature* sumSig = signature_create(list_create(1, pyObject_create_int(0)), 1, list_fromStrings(1, "start"), 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "sum", builtins_sum, sumSig);

    Signature* superSig = signature_create(list_create(1, noneObject), 2, 0, 0, 0, 0, 0);
    //TODO: Add builtins_super? For arg checking maybe?
    registerBuiltinFuncWithParams(builtins, "super", super_create, superSig);

    Signature* tupleSig = signature_create(list_create(1, set_create(0)), 1, 0, 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "tuple", builtins_tuple, tupleSig);

    registerBuiltinFuncWithParams(builtins, "type", builtins_type, sig_func_posOnly1);

    return builtins;
}

PyObject* builtins_abs(PyObject* number) {
    switch (number->typeTag) {
        case INT:
            return pyObject_create_int(llabs(number->intValue));
        case FLOAT:
            return pyObject_create_float(fabs(number->floatValue));
        case BOOL:
            return pyObject_create_int(number->boolValue);
        default:
            printf("RUNTIME ERROR: Value must be a number!\n");
            panic();
    }
}

PyObject* builtins_all(Iterable* iterable) {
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

PyObject* builtins_any(Iterable* iterable) {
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

//TODO:
// class dict(**kwargs)
// class dict(mapping, /, **kwargs)
// class dict(iterable, /, **kwargs)

//TODO: add type checking and mapping version
PyDict* builtins_dict(PyObject* iterable, PyDict* kwargs) {
    if (iterable == NULL) return kwargs;
    PyDict* dict = dict_create(0);
    Iterator* iterator = iterator_create((Iterable*) iterable);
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

PyObject* builtins_float(PyObject* obj) {
    if (obj->typeTag == FLOAT) return obj;
    if (obj->typeTag == STRING) {
        error("Float parsing not yet supported.");
    }
    return pyObject_create_float(pyObject_cast_float(obj));
}

PyObject* builtins_hash(PyObject* obj) {
    return pyObject_create_int(pyObject_hash(obj));
}

PyObject* builtins_id(PyObject* obj) {
    return pyObject_create_int((uintptr_t) obj);
}

//TODO:
// input()
// input(prompt, /)
PyString* builtins_input(PyObject* prompt) {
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

//TODO: This should actually be a class registered at the module level and int() should call the constructor??
PyObject* builtins_int(PyObject* obj) {
    if (obj == NULL) return pyObject_create_int(0);
    switch (obj->typeTag) {
        case INT: return obj;
        case FLOAT: return pyObject_create_int(obj->floatValue);
        case BOOL: return pyObject_create_int(obj->boolValue);
        default:
            printf("RUNTIME ERROR: Not yet supported.\n");
            panic();
    }
}

//TODO:
// iter(iterable, /)
// iter(callable, sentinel, /)
Iterator* builtins_iter(PyObject* obj, PyObject* sentinel) {
    if (obj == NULL) {
        printf("TypeError: iter expected at least 1 argument, got 0\n");
        panic();
    }
    if (sentinel != NULL) {
        printf("RUNTIME ERROR: sentinel argument not yet supported.\n");
        panic();
    }

    //TODO: Type check for iterable or callable;

    return iterator_create((Iterable*) obj);
}

PyObject* builtins_len(PyObject* obj) {
    switch (obj->typeTag) {
        case LIST:
            return pyObject_create_int(((PyList*)obj)->size);
        case TUPLE:
            return pyObject_create_int(((PyTuple*)obj)->size);
        case DICT:
            return pyObject_create_int(((PyDict*)obj)->size);
        case SET:
            return pyObject_create_int(((PySet*)obj)->count);
        case STRING:
            return pyObject_create_int(((PyString*)obj)->codePointLength);
        default:
            printf("RUNTIME ERROR: len is not defined for type %d\n", obj->typeTag);
            panic();
    }
}

//TODO: These would have to be added as symbols to the builtins module (class objects)
PyList* builtins_list(Iterable* iterable) {
    PyList* list = list_create(0);
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        list_append(list, item);
        item = iterator_next(iterator);
    }
    return list;
}

//TODO:
// next(iterator, /)
// next(iterator, default, /)
PyObject* builtins_next(Iterator* iter, PyObject* defaultValue) {
    PyObject* item = iterator_next(iter);
    if (item == NULL && defaultValue != NULL) return defaultValue;
    if (item == NULL) {
        printf("StopIteration\n");
        panic();
    }
    return item;
}

PyObject* builtins_ord(PyObject* character) {
    if (character->typeTag != STRING) {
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

PyObject* builtins_pow(PyObject* base, PyObject* exp, PyObject* mod) {
    PyObject* powResult = pyObject_pow(base, exp);
    if (mod != NULL && mod->typeTag != NONE) {
        if (mod->typeTag != INT) {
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

//TODO: Add kw only args here
// print(*objects, sep=' ', end='\n', file=None, flush=False)
void builtins_print(PyTuple* objects) {
    int count = objects->size;
    for (int i = 0; i < count; i++) {
        if (i > 0 && i < count) printf(" ");
        printPyObject(objects->head[i], false);
    }
    printf("\n");
}

// class range(stop, /)
// class range(start, stop, step=1, /)
Range* builtins_range(PyTuple* args) {
    switch (args->size) {
        case 1: return range_create(1, args->head[0]);
        case 2: return range_create(2, args->head[0], args->head[1]);
        case 3: return range_create(3, args->head[0], args->head[1], args->head[2]);
        default:
            if (args->size == 0) {
                printf("TypeError: range expected at least 1 argument, got 0\n");
            } else {
                printf("TypeError: range expected at most 3 arguments, got %d\n", args->size);
            }
            panic();
    }
}

PySet* builtins_set(Iterable* iterable) {
    PySet* set = set_create(0);
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        set_add(set, item);
        item = iterator_next(iterator);
    }
    return set;
}

PySlice* builtins_slice(PyTuple* args) {
    switch (args->size) {
        case 1: return slice_create(1, args->head[0]);
        case 2: return slice_create(2, args->head[0], args->head[1]);
        case 3: return slice_create(3, args->head[0], args->head[1], args->head[2]);
        default:
            if (args->size == 0) {
                printf("TypeError: slice() expected at least 1 argument, got 0\n");
            } else {
                printf("TypeError: slice() expected at most 3 arguments, got %d\n", args->size);
            }
            panic();
    }
}

PyObject* builtins_sum(Iterable* iterable, PyObject* start) {
    if (start->typeTag == STRING) {
        printf("RUNTIME ERROR: start argument can not be a string\n");
        panic();
    }
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    PyObject* result = pyObject_create_int(0);
    while(item != NULL) {
        result = pyObject_add(result, item);
        item = iterator_next(iterator);
    }
    return pyObject_add(result, start);
}

PyTuple* builtins_tuple(Iterable* iterable) {
    PyTuple* tuple = tuple_create(0);
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    while(item != NULL) {
        tuple_append(tuple, item);
        item = iterator_next(iterator);
    }
    return tuple;
}

PyType* builtins_type(PyObject* obj) {
    return obj->type;
}