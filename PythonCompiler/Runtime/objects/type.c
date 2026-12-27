#include <stdlib.h>
#include <stdio.h>
#include <string.h>
#include <stdarg.h>
#include "type.h"
#include "PyTypeEnum.h"
#include "extern.h"
#include "runtime.h"
#include "string.h"
#include "tuple.h"
#include "util.h"

PyType* typeType;

void type_initType() {
    type_initFor(typeType, "type", 1, objType);
    typeType->_new = type_new;
    typeType->init = type_init;
    typeType->getattr = type_getAttributeOrNull;
    typeType->setattr = type_setAttribute;
    typeType->repr = type_repr;
}

PyObject* type_new(PyType* type) {
    debugPrint("type_new(type: %p)\n", type);
    PyType* result = calloc(1, sizeof(PyType));
    result->base.typeTag = TYPE;
    result->base.type = typeType;
    return result;
}

// class type(object, /)
// class type(name, bases, dict, /, **kwargs)
PyObject* type_init(PyObject* obj, PyList* args, PyDict* kwargs) {
    debugPrint("super_init(obj: %p, args: %p, kwargs: %p)\n", obj, args, kwargs);
    //TODO: Max should be 3 when implemented
    checkArgCount(args, 1, 1);
    //TODO: Implement the other variations: https://docs.python.org/3/builtins/functions.html#type
    return args->head[0]->type;
}

void type_initFor(PyType* type, char* name, int baseCount, ...) {
    type->base.typeTag = TYPE;
    type->base.type = typeType;
    type->base.dict = dict_create(0);
    type->name = strdup(name);
    type->hasDict = false;
    type->bases = tuple_create(0);
    type->call = type_call;

    type_setAttribute(type, str_create("__name__"), str_create(name));
    type_setAttribute(type, (PyObject*) str_create("__bases__"), (PyObject*) type->bases);

    va_list baseArgs;
    va_start(baseArgs, baseCount);
    for (int i = 0; i < baseCount; i++) {
        type_inheritFrom(type, va_arg(baseArgs, PyType*));
    }
    va_end(baseArgs);

    if (baseCount == 0) {
        type_setAttribute(type, str_create("__base__"), noneObject);
        type->mro = type_computeMro(type);
        type_setAttribute(type, (PyObject*) str_create("__mro__"), (PyObject*) type->mro);
    }
}

PyType* type_create(char* name, int baseCount, ...) {
    debugPrint("type_create(name: %p, baseCount: %d)\n", name, baseCount);
    PyType* result = calloc(1, sizeof(PyType));
    result->base.typeTag = TYPE;
    result->base.type = typeType;
    result->base.dict = dict_create(0);
    result->name = strdup(name);
    result->hasDict = false;
    result->bases = tuple_create(0);
    result->call = type_call;

    va_list baseArgs;
    va_start(baseArgs, baseCount);
    for (int i = 0; i < baseCount; i++) {
        tuple_append(result->bases, va_arg(baseArgs, PyObject*));
    }
    va_end(baseArgs);

    type_setAttribute(result, str_create("__name__"), str_create(name));
    type_setAttribute(result, (PyObject*) str_create("__bases__"), (PyObject*) result->bases);
    PyObject* firstBase = result->bases->size > 0 ? result->bases->head[0] : noneObject;
    type_setAttribute(result, str_create("__base__"), firstBase);
    result->mro = type_computeMro(result);
    type_setAttribute(result, (PyObject*) str_create("__mro__"), (PyObject*) result->mro);

    debugPrint("class: %p\n", result);
    return result;
}

PyType* type_createUserType(char* name, int baseCount, ...) {
    debugPrint("type_create(name: %p, baseCount: %d)\n", name, baseCount);
    PyType* result = calloc(1, sizeof(PyType));
    result->base.typeTag = TYPE;
    result->base.type = typeType;
    result->base.dict = dict_create(0);
    result->name = strdup(name);
    result->hasDict = true;
    result->bases = tuple_create(0);
    result->call = type_call;

    // Inherit these from obj
    //TODO: Maybe this should actually be an mro walk and call inheritFrom for every base?
    result->_new = obj_new;
    result->getattr = obj_getAttributeOrNull;
    result->setattr = obj_setAttribute;

    va_list baseArgs;
    va_start(baseArgs, baseCount);
    for (int i = 0; i < baseCount; i++) {
        tuple_append(result->bases, va_arg(baseArgs, PyObject*));
    }
    va_end(baseArgs);

    if (baseCount == 0) tuple_append(result->bases, objType);

    type_setAttribute(result, str_create("__name__"), str_create(name));
    type_setAttribute(result, (PyObject*) str_create("__bases__"), (PyObject*) result->bases);
    //TODO: Wouldn't this always be object this way?? Is that correct?
    type_setAttribute(result, str_create("__base__"), result->bases->head[0]);
    result->mro = type_computeMro(result);
    type_setAttribute(result, (PyObject*) str_create("__mro__"), (PyObject*) result->mro);

    debugPrint("class: %p\n", result);
    return result;
}

void type_setAttribute(PyObject* obj, PyObject* attr, PyObject* value) {
    debugPrint("type_setAttribute(obj: %p, attr: %p, value: %p)\n", obj, attr, value);
    PyType* type = (PyType*) obj;
    dict_setItem(type->base.dict, attr, value);
}

PyObject* type_getAttribute(PyObject* obj, PyObject* attr) {
    debugPrint("type_getAttribute(obj: %p, attr: %p)\n", obj, attr);
    PyObject* result = type_getAttributeOrNull(obj, attr);
    if (result != NULL) return result;
    printf("RUNTIME ERROR: Attribute ");
    str_print((PyString*) attr, true);
    printf("not found on class.\n");
    panic();
}

PyObject* type_getAttributeOrNull(PyObject* obj, PyObject* attr) {
    debugPrint("type_getAttributeOrNull(obj: %p, attr: %p)\n", obj, attr);

    //TODO: Special attribute handling is done through descriptors, not key comparisons
    if (pyObject_eq(attr, (PyObject*) str_create("__dict__"))) {
        return (PyObject*) obj->dict;
    }

    PyType* type = (PyType*) obj;
    for (int i = 0; i < type->mro->size; i++) {
        PyType* base = (PyType*) type->mro->head[i];
        PyObject* result = dict_getItem(base->base.dict, attr, false);
        if (result != NULL) return result;
    }
    return NULL;
}

PyObject* type_call(PyType* type, PyList* args, PyDict* kwargs) {
    debugPrint("type_call(type: %p, args: %p, kwargs: %p)\n", type, args, kwargs);
    PyObject* obj;
    PyString* newStr = str_create("__new__");
    if (type->_new != NULL) {
        obj = type->_new(type);
    } else if((PyBool*) hasAttribute(type, newStr) == trueObject) {
        Function* newFunc = getAttribute(type, newStr, 0);
        obj = callFunction(newFunc, args, kwargs);
    } else {
        error_fmt("type '%s' is not callable because __new__ is not defined", type->name);
    }

    if (obj == NULL || obj->type != type) return obj;

    PyString* initStr = str_create("__init__");
    if (type->init != NULL) {
        obj = type->init(obj, args, kwargs);
    } else if((PyBool*) hasAttribute(type, initStr) == trueObject) {
        Function* initFunc = getAttribute(type, initStr, 0);
        callBound(initFunc, obj, args, kwargs);
    }

    // PyObject* obj = type->_new();
    // if (obj != NULL && type->init != NULL && obj->type == type) {
    //     return type->init(obj, args, kwargs);
    // }
    return obj;
}

// void type_setSlot(PyType* type, Function* func, int slotType) {
//     switch (slotType) {
//         case 0:
//             type->init = func->ptr;
//             break;
//         default:
//             error_fmt("Slot type %d not supported", slotType);
//     }
// }

PyString* type_repr(PyObject* obj) {
    //eg.: <class '__main__.A'>
    //TODO: Print module name too (except for builtins)
    PyType* type = (PyType*) obj;
    return str_create(format_str("<class '%s'>", type->name));
}

// Helper function to compute MRO
PyType* pickGoodHead(PyType** seq[], int* cursors, int* lens, int seqCount, bool* done) {
    *done = true;
    for (int i = 0; i < seqCount; i++) {
        // exhausted
        if (cursors[i] >= lens[i]) continue;
        *done = false;
        PyType* head = seq[i][cursors[i]];

        bool inSomeTail = false;
        for (int j = 0; j < seqCount && !inSomeTail; j++) {
            for (int k = cursors[j] + 1; k < lens[j]; k++) {
                if (seq[j][k] == head) inSomeTail = true;
            }
        }

        if (!inSomeTail) return head;
    }
    return NULL;
}

PyTuple* type_computeMro(PyType* type) {
    PyTuple* result = tuple_create(0);

    int baseCount = type->bases->size;
    int seqCount = baseCount + 1;

    PyType** seq[seqCount];
    int lens[seqCount];
    int cursors[seqCount];
    // init cursors to 0
    for (int i = 0; i < seqCount; i++) cursors[i] = 0;

    // eg: L[B], L[C]
    for (int i = 0; i < baseCount; i++) {
        PyType* base = (PyType*) type->bases->head[i];
        lens[i] = base->mro->size;
        seq[i] = (PyType**) base->mro->head;
    }

    // the direct bases in order
    seq[baseCount] = (PyType**) type->bases->head;
    lens[baseCount] = baseCount;

    // start with itself
    tuple_append(result, (PyObject*) type);

    // while any sequence in sequences is non-empty
    for (;;) {
        bool done;
        PyType* candidate = pickGoodHead(seq, cursors, lens, seqCount, &done);
        if (done) break;
        if (candidate == NULL) {
            error("inconsistent hierarchy, no valid linearization found");
        }

        tuple_append(result, (PyObject*) candidate);

        // remove the candidate from the front of every sequence that starts with it
        for (int i = 0; i < seqCount; i++) {
            if (cursors[i] < lens[i] && seq[i][cursors[i]] == candidate) {
                cursors[i]++;
            }
        }
    }

    return result;
}

void type_inheritFrom(PyType* type, PyType* parent) {
    tuple_append(type->bases, (PyObject*) parent);
    type_setAttribute(type, str_create("__bases__"), (PyObject*) type->bases);
    type_setAttribute(type, str_create("__base__"), type->bases->head[0]);
    type->mro = type_computeMro(type);
    type_setAttribute(type, (PyObject*) str_create("__mro__"), (PyObject*) type->mro);

    type->call = parent->call;
    type->_new = parent->_new;
    type->init = parent->init;
    type->getattr = parent->getattr;
    type->setattr = parent->setattr;
    type->add = parent->add;
    type->sub = parent->sub;
    type->mult = parent->mult;
    type->div = parent->div;
    type->floorDiv = parent->floorDiv;
    type->mod = parent->mod;
    type->pow = parent->pow;
    type->bitAnd = parent->bitAnd;
    type->bitOr = parent->bitOr;
    type->bitXor = parent->bitXor;
    type->lshift = parent->lshift;
    type->rshift = parent->rshift;
    type->neg = parent->neg;
    type->invert = parent->invert;
}