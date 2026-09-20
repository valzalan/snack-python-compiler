#include "builtins.h"

#include <math.h>
#include <stddef.h>
#include <stdio.h>
#include <stdlib.h>

#include "extern.h"
#include "runtime.h"
#include "util.h"
#include "objects/set.h"
#include "objects/tuple.h"
#include "objects/zip.h"

Module* builtins_initModule() {
    Module* builtins = module_create(str_create("builtins"), NULL);

    Signature* objSig = signature_create(0, list_fromStrings(1, "object"), 0, 0, 0, 0, 0);

    Signature* absSig = signature_create(0, list_fromStrings(1, "number"), 0, 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "abs", builtins_abs, absSig);

    Signature* zipSig = signature_create(0, 0, 0, list_fromStrings(1, "strict"), dict_create(2, str_create("strict"), falseObject), "iterables", 0);
    registerBuiltinFuncWithParams(builtins, "zip", zip_create, zipSig);

    Signature* iterableSig = signature_create(0, list_fromStrings(1, "iterable"), 0, 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "all", builtins_all, iterableSig);
    registerBuiltinFuncWithParams(builtins, "any", builtins_any, iterableSig);

    Signature* boolSig = signature_create(list_create(1, falseObject), list_fromStrings(1, "object"), 0, 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "bool", pyObject_convertToBoolObj, boolSig);

    //TODO:
    // class dict(**kwargs)
    // class dict(mapping, /, **kwargs)
    // class dict(iterable, /, **kwargs)
    Signature* dictSig = signature_create(0, 0, 0, 0, 0, 0, "kwargs");
    registerBuiltinFuncWithParams(builtins, "dict", builtins_dict, dictSig);

    //TODO:
    // getattr(object, name, /)
    // getattr(object, name, default, /)

    Signature* getattrSig = signature_create(0, list_fromStrings(3, "object", "name", "default"), 0, 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "getattr", getAttribute, getattrSig);

    registerBuiltinFunc(builtins, "globals", getGlobals());

    Signature* hasattrSig = signature_create(0, list_fromStrings(2, "object", "name"), 0, 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "hasattr", hasAttribute, hasattrSig);

    registerBuiltinFuncWithParams(builtins, "hash", builtins_hash, objSig);
    registerBuiltinFuncWithParams(builtins, "id", builtins_id, objSig);

    //TODO:
    // input()
    // input(prompt, /)
    Signature* inputSig = signature_create(0, list_fromStrings(1, "prompt"), 0, 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "input", builtins_input, inputSig);

    //TODO:
    // class int(number=0, /)
    // class int(string, /, base=10)
    Signature* intSig = signature_create(list_create(1, pyObject_create_int(0)), list_fromStrings(1, "number"), 0, 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "int", builtins_int, intSig);

    //TODO:
    // iter(iterable, /)
    // iter(callable, sentinel, /)
    registerBuiltinFuncWithParams(builtins, "iter", builtins_iter, iterableSig);

    registerBuiltinFuncWithParams(builtins, "len", builtins_len, objSig);

    registerBuiltinFuncWithParams(builtins, "list", builtins_list, iterableSig);

    //TODO:
    // next(iterator, /)
    // next(iterator, default, /)
    Signature* nextSig = signature_create(0, list_fromStrings(2, "iterator", "default"), 0, 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "next", builtins_next, nextSig);

    Signature* ordSig = signature_create(0, list_fromStrings(1, "character"), 0, 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "ord", builtins_ord, ordSig);

    Signature* printSig = signature_create(0, 0, 0, 0, 0, "objects", 0);
    registerBuiltinFuncWithParams(builtins, "print", builtins_print, printSig);

    //TODO:
    // class range(stop, /)
    // class range(start, stop, step=1, /)
    // Signature* rangeSig = signature_create(0)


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

PyDict* builtins_dict(PyDict* kwargs) {
    return kwargs;
}

PyObject* builtins_hash(PyObject* obj) {
    return pyObject_create_int(pyObject_hash(obj));
}

PyObject* builtins_id(PyObject* obj) {
    return pyObject_create_int((uintptr_t) obj);
}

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

Iterator* builtins_iter(PyObject* obj) {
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