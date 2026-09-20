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

    Signature* printSig = signature_create(0, 0, 0, 0, 0, "objects", 0);
    registerBuiltinFunction(builtins, "print", builtins_print, printSig);

    Signature* lenSig = signature_create(0, list_fromStrings(1, "object"), 0, 0, 0, 0, 0);
    registerBuiltinFunction(builtins, "len", builtins_len, lenSig);

    Signature* zipSig = signature_create(0, 0, 0, list_fromStrings(1, "strict"), dict_create(2, str_create("strict"), falseObject), "iterables", 0);
    registerBuiltinFunction(builtins, "zip", zip_create, zipSig);

    Signature* absSig = signature_create(0, list_fromStrings(1, "number"), 0, 0, 0, 0, 0);
    registerBuiltinFunction(builtins, "abs", builtins_abs, absSig);

    return builtins;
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