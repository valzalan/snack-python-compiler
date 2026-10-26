#ifndef CLASS_H
#define CLASS_H
#include "dict.h"
#include "string.h"
#include "tuple.h"

#define NOT_IMPLEMENTED ((PyObject*) -1)

typedef PyObject* (*CallFn)(PyType*, PyList*, PyDict*);
typedef PyObject* (*InitFn)(PyObject*, PyList*, PyDict*);
// TODO: ()(PyType* type, PyList* args, PyDict* kwargs)??
typedef PyObject* (*NewFn)();
typedef PyObject* (*BinopFn)(PyObject*, PyObject*);

typedef struct PyType {
    PyObject base;
    char* name;
    PyDict* dict;
    PyTuple* bases;
    PyTuple* mro;
    //TODO: Why do i need this? Bc of this: type(type) is type!?
    // PyType* type;

    CallFn call;
    NewFn _new;
    InitFn init;

    BinopFn add;
    BinopFn sub;
    BinopFn mult;
    BinopFn div;
    BinopFn floorDiv;
    BinopFn mod;
    BinopFn pow;
    BinopFn bitAnd;
    BinopFn bitOr;
    BinopFn bitXor;
    BinopFn lshift;
    BinopFn rshift;
} PyType;

PyType* type_create(char* name, int baseCount, ...);
void type_setAttribute(PyType* cls, PyObject* attr, PyObject* value);
PyObject* type_getAttribute(PyType* type, PyObject* attr);
PyObject* type_getAttributeOrNull(PyType* type, PyObject* attr);
PyObject* type_call(PyType* type, PyList* args, PyDict* kwargs);
void type_print(PyType* type);
PyTuple* type_computeMro(PyType* type);

#endif //CLASS_H
