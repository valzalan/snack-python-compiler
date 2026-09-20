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
#include "objects/tuple.h"
#include "objects/zip.h"

Module* builtins_initModule() {
    Module* builtins = module_create(str_create("builtins"), NULL);

    registerBuiltinFuncWithParams(builtins, "abs", builtins_abs, signature_posOnly1);

    Signature* zipSig = signature_create(0, 0, 0, list_fromStrings(1, "strict"), dict_create(2, str_create("strict"), falseObject), "iterables", 0);
    registerBuiltinFuncWithParams(builtins, "zip", zip_create, zipSig);

    registerBuiltinFuncWithParams(builtins, "all", builtins_all, signature_posOnly1);
    registerBuiltinFuncWithParams(builtins, "any", builtins_any, signature_posOnly1);

    Signature* boolSig = signature_create(list_create(1, falseObject), 1, 0, 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "bool", pyObject_convertToBoolObj, boolSig);

    Signature* dictSig = signature_create(0, 1, 0, 0, 0, 0, "kwargs");
    registerBuiltinFuncWithParams(builtins, "dict", builtins_dict, dictSig);

    registerBuiltinFuncWithParams(builtins, "getattr", getAttribute, signature_posOnly3);
    registerBuiltinFunc(builtins, "globals", getGlobals());
    registerBuiltinFuncWithParams(builtins, "hasattr", hasAttribute, signature_posOnly2);
    registerBuiltinFuncWithParams(builtins, "hash", builtins_hash, signature_posOnly1);
    registerBuiltinFuncWithParams(builtins, "id", builtins_id, signature_posOnly1);
    registerBuiltinFuncWithParams(builtins, "input", builtins_input, signature_posOnly1);

    //TODO:
    // class int(number=0, /)
    // class int(string, /, base=10)
    Signature* intSig = signature_create(list_create(1, pyObject_create_int(0)), 1, 0, 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "int", builtins_int, intSig);

    registerBuiltinFuncWithParams(builtins, "iter", builtins_iter, signature_posOnly2);
    registerBuiltinFuncWithParams(builtins, "len", builtins_len, signature_posOnly1);
    registerBuiltinFuncWithParams(builtins, "list", builtins_list, signature_posOnly1);
    registerBuiltinFuncWithParams(builtins, "next", builtins_next, signature_posOnly2);
    registerBuiltinFuncWithParams(builtins, "ord", builtins_ord, signature_posOnly1);

    //TODO:
    // print(*objects, sep=' ', end='\n', file=None, flush=False)
    Signature* printSig = signature_create(0, 0, 0, 0, 0, "objects", 0);
    registerBuiltinFuncWithParams(builtins, "print", builtins_print, printSig);

    //TODO:
    // class range(stop, /)
    // class range(start, stop, step=1, /)
    Signature* rangeSig = signature_create(0, 0, 0, 0, 0, "args", 0);
    registerBuiltinFuncWithParams(builtins, "range", builtins_range, rangeSig);

    return builtins;
}

PyObject* builtins_abs(PyObject* number) {
    switch (number->type) {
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
PyDict* builtins_dict(PyObject* param1, PyDict* kwargs) {
    if (param1 == NULL) return kwargs;
    printf("RUNTIME ERROR: mapping / iterable param version is not implemented yet.\n");
    panic();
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
    switch (obj->type) {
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
    //TODO: Better solution? Descriptor things maybe? something else?
    if (obj->type != LIST && obj->type != SET && obj->type != DICT
        && obj->type != STRING && obj->type != TUPLE) {
        printf("RUNTIME ERROR: object is not iterable\n");
        panic();
        }

    return iterator_create(obj);
}

PyObject* builtins_len(PyObject* obj) {
    switch (obj->type) {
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
        printf("RUNTIME ERROR: len is not defined for type %d\n", obj->type);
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