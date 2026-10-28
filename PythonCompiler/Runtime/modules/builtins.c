#include "builtins.h"
#include <math.h>
#include <stddef.h>
#include <stdio.h>
#include <stdlib.h>
#include "extern.h"
#include "runtime.h"
#include "util.h"
#include "objects/float.h"
#include "objects/int.h"
#include "objects/range.h"
#include "objects/set.h"
#include "objects/super.h"
#include "objects/tuple.h"
#include "objects/zip.h"

Module* builtins_initModule() {
    Module* builtins = module_create(str_create("builtins"), NULL);

    registerBuiltinFuncWithParams(builtins, "abs", builtins_abs, sig_func_posOnly1);
    registerBuiltinFuncWithParams(builtins, "all", builtins_all, sig_func_posOnly1);
    registerBuiltinFuncWithParams(builtins, "any", builtins_any, sig_func_posOnly1);
    module_setAttribute(builtins, str_create("bool"), boolType);
    module_setAttribute(builtins, str_create("dict"), dictType);
    module_setAttribute(builtins, str_create("float"), floatType);
    registerBuiltinFuncWithParams(builtins, "getattr", getAttribute, sig_func_posOnly3);
    registerBuiltinFunc(builtins, "globals", getGlobals);
    registerBuiltinFuncWithParams(builtins, "hasattr", hasAttribute, sig_func_posOnly2);
    registerBuiltinFuncWithParams(builtins, "hash", builtins_hash, sig_func_posOnly1);
    registerBuiltinFuncWithParams(builtins, "id", builtins_id, sig_func_posOnly1);
    registerBuiltinFuncWithParams(builtins, "input", builtins_input, sig_func_posOnly1);
    module_setAttribute(builtins, str_create("int"), intType);
    registerBuiltinFuncWithParams(builtins, "isinstance", builtins_isInstance, sig_func_posOnly2);
    registerBuiltinFuncWithParams(builtins, "issubclass", builtins_isSubclass_obj, sig_func_posOnly2);
    registerBuiltinFuncWithParams(builtins, "iter", builtins_iter, sig_func_posOnly2);
    registerBuiltinFuncWithParams(builtins, "len", builtins_len, sig_func_posOnly1);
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

    module_setAttribute(builtins, str_create("range"), rangeType);
    module_setAttribute(builtins, str_create("set"), setType);
    registerBuiltinFuncWithParams(builtins, "setattr", setAttribute, sig_func_posOnly3);
    module_setAttribute(builtins, str_create("str"), strType);
    module_setAttribute(builtins, str_create("slice"), sliceType);

    Signature* sumSig = signature_create(list_create(1, int_newFrom(0)), 1, list_fromStrings(1, "start"), 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "sum", builtins_sum, sumSig);

    Signature* superSig = signature_create(list_create(1, noneObject), 2, 0, 0, 0, 0, 0);
    //TODO: Add builtins_super? For arg checking maybe?
    registerBuiltinFuncWithParams(builtins, "super", super_create, superSig);
    module_setAttribute(builtins, str_create("tuple"), tupleType);
    registerBuiltinFuncWithParams(builtins, "type", builtins_type, sig_func_posOnly1);

    Signature* zipSig = signature_create(0, 0, 0, list_fromStrings(1, "strict"), dict_create(2, str_create("strict"), falseObject), "iterables", 0);
    registerBuiltinFuncWithParams(builtins, "zip", zip_create, zipSig);

    return builtins;
}

PyObject* builtins_abs(PyObject* number) {
    switch (number->typeTag) {
        case INT:
            return int_newFrom(llabs(((PyInt*)number)->value));
        case FLOAT:
            return float_newFrom(fabs(((PyFloat*)number)->value));
        case BOOL:
            return int_newFrom(((PyBool*)number)->value);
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

PyObject* builtins_hash(PyObject* obj) {
    return int_newFrom(pyObject_hash(obj));
}

PyObject* builtins_id(PyObject* obj) {
    return int_newFrom((uintptr_t) obj);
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

// isinstance(object, classinfo, /)
PyBool* builtins_isInstance(PyObject* obj, PyObject* classInfo) {
    if (classInfo->type == tupleType) {
        PyTuple* tuple = (PyTuple*) classInfo;
        for (int i = 0; i < tuple->size; i++) {
            checkArgType(tuple->head[i], typeType);
            if (builtins_isSubclass(obj->type, tuple->head[i])) return trueObject;
        }
        return falseObject;
    }
    checkArgType(classInfo, typeType);
    return builtins_isSubclass_obj(obj->type, classInfo);
}

// issubclass(cls, classinfo, /)
PyBool* builtins_isSubclass_obj(PyType* type, PyType* other) {
    return bool_newFrom(builtins_isSubclass(type, other));
}

bool builtins_isSubclass(PyType* type, PyType* other) {
    return tuple_contains(type->mro, other);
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
            return int_newFrom(((PyList*)obj)->size);
        case TUPLE:
            return int_newFrom(((PyTuple*)obj)->size);
        case DICT:
            return int_newFrom(((PyDict*)obj)->size);
        case SET:
            return int_newFrom(((PySet*)obj)->count);
        case STRING:
            return int_newFrom(((PyString*)obj)->codePointLength);
        default:
            printf("RUNTIME ERROR: len is not defined for type %d\n", obj->typeTag);
            panic();
    }
}

//TODO:
// next(iterator, /)
// next(iterator, default, /)
PyObject* builtins_next(Iterator* iter, PyObject* defaultValue) {
    PyObject* item = iterator_next(iter);
    if (item == NULL && defaultValue != NULL) return defaultValue;
    if (item == NULL) {
        error("StopIteration");
    }
    return item;
}

PyObject* builtins_ord(PyObject* character) {
    if (character->typeTag != STRING) {
        error("argument must be a string.");
    }

    PyString* str = (PyString*) character;

    if (str->codePointLength != 1) {
        error("expected a string of length 1.");
    }

    int width;
    unsigned int codePoint = utf8_decode((unsigned char*) str->data, &width);
    return int_newFrom(codePoint);
}

PyObject* builtins_pow(PyObject* base, PyObject* exp, PyObject* mod) {
    PyObject* powResult = pyObject_pow(base, exp);
    if (mod != NULL && mod->typeTag != NONE) {
        if (mod->typeTag != INT) {
            error("mod argument must be an integer.");
        }
        if (((PyInt*)mod)->value == 0) {
            error("mod argument must be non-zero.");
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

PyObject* builtins_sum(Iterable* iterable, PyObject* start) {
    if (start->typeTag == STRING) {
        printf("RUNTIME ERROR: start argument can not be a string\n");
        panic();
    }
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    PyObject* result = int_newFrom(0);
    while(item != NULL) {
        result = pyObject_add(result, item);
        item = iterator_next(iterator);
    }
    return pyObject_add(result, start);
}

PyType* builtins_type(PyObject* obj) {
    return obj->type;
}