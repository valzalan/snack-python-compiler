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
    registerBuiltinFuncWithParams(builtins, "repr", builtins_repr, sig_func_posOnly1);
    module_setAttribute(builtins, str_create("range"), rangeType);
    module_setAttribute(builtins, str_create("set"), setType);
    registerBuiltinFuncWithParams(builtins, "setattr", setAttribute, sig_func_posOnly3);
    module_setAttribute(builtins, str_create("str"), strType);
    module_setAttribute(builtins, str_create("slice"), sliceType);

    Signature* sumSig = signature_create(list_create(1, int_newFrom(0)), 1, list_fromStrings(1, "start"), 0, 0, 0, 0);
    registerBuiltinFuncWithParams(builtins, "sum", builtins_sum, sumSig);

    module_setAttribute(builtins, str_create("super"), superType);
    module_setAttribute(builtins, str_create("tuple"), tupleType);
    module_setAttribute(builtins, str_create("type"), typeType);
    module_setAttribute(builtins, str_create("zip"), zipType);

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
            error("value must be a number!");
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
    if (prompt != NULL) printPyObject(prompt, false);
    fflush(stdout);

    size_t cap = 128, len = 0;
    char* line = malloc(cap);
    if (line == NULL) error("out of memory");

    int c;
    while ((c = fgetc(stdin)) != EOF && c != '\n') {
        if (len + 1 >= cap) {
            cap *= 2;
            char* grown = realloc(line, cap);
            if (grown == NULL) {
                free(line);
                error("out of memory");
            }
            line = grown;
        }
        line[len++] = (char) c;
    }

    if (c == EOF && len == 0) {
        free(line);
        error("EOF when reading a line");
    }

    if (len > 0 && line[len - 1] == '\r') len--;

    line[len] = '\0';
    return str_create_len(line, len);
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
    return bool_from(builtins_isSubclass(type, other));
}

bool builtins_isSubclass(PyType* type, PyType* other) {
    return tuple_contains(type->mro, other);
}

//TODO:
// iter(iterable, /)
// iter(callable, sentinel, /)
Iterator* builtins_iter(PyObject* obj, PyObject* sentinel) {
    if (obj == NULL) error("iter expected at least 1 argument, got 0");
    if (sentinel != NULL) error("sentinel argument not yet supported");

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
        case RANGE:
            return int_newFrom(range_length((Range*) obj));
        default:
            error_fmt("len is not defined for '%s'", obj->type->name);
    }
}

//TODO:
// next(iterator, /)
// next(iterator, default, /)
PyObject* builtins_next(Iterator* iter, PyObject* defaultValue) {
    PyObject* item = iterator_next(iter);
    if (item == NULL && defaultValue != NULL) return defaultValue;
    if (item == NULL) error("StopIteration");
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
        PyObject* obj = objects->head[i];
        if (obj->type->str != NULL) {
            printf(obj->type->str(obj)->data);
        } else if(obj->type->repr != NULL) {
            printf(obj->type->repr(obj)->data);
        } else {
            // NOTE: For the case where maybe __str__ was nulled? every object inherits this from object btw
            printf(obj_str(obj)->data);
        }

    }
    printf("\n");
}

PyString* builtins_repr(PyObject* obj) {
    if (obj->type->repr != NULL) return obj->type->repr(obj);
    return noneObject;
}

PyObject* builtins_sum(Iterable* iterable, PyObject* start) {
    if (start->type == strType) error("start argument can not be a string");
    Iterator* iterator = iterator_create(iterable);
    PyObject* item = iterator_next(iterator);
    PyObject* result = int_newFrom(0);
    while(item != NULL) {
        result = pyObject_add(result, item);
        item = iterator_next(iterator);
    }
    return pyObject_add(result, start);
}