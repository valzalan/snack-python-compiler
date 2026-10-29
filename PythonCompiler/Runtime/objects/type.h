#ifndef CLASS_H
#define CLASS_H
#include "dict.h"
#include "string.h"
#include "tuple.h"

#define NOT_IMPLEMENTED ((PyObject*) -1)

extern PyType* typeType;

typedef PyObject* (*CallFn)(PyType*, PyList*, PyDict*);
typedef PyObject* (*InitFn)(PyObject*, PyList*, PyDict*);
// TODO: ()(PyType* type, PyList* args, PyDict* kwargs)??
typedef PyObject* (*NewFn)();
typedef PyObject* (*BinOpFn)(PyObject*, PyObject*);
typedef PyObject* (*UnaryOpFn)(PyObject*);

typedef struct PyType {
    PyObject base;
    //TODO: This should be extended with module name as well for user defined types. Maybe we should add a separate moduleName field?
    char* name;
    PyDict* dict;
    PyTuple* bases;
    PyTuple* mro;
    //TODO: Why do i need this? Bc of this: type(type) is type!?
    // PyType* type;

    CallFn call;
    NewFn _new;
    InitFn init;

    BinOpFn add;
    BinOpFn sub;
    BinOpFn mult;
    BinOpFn div;
    BinOpFn floorDiv;
    BinOpFn mod;
    BinOpFn pow;
    BinOpFn bitAnd;
    BinOpFn bitOr;
    BinOpFn bitXor;
    BinOpFn lshift;
    BinOpFn rshift;

    UnaryOpFn neg;
    UnaryOpFn invert;
    //TODO: This doesn't need to be slot?
    // UnaryOpFn not;

} PyType;

PyType* type_create(char* name, int baseCount, ...);
void type_setAttribute(PyType* cls, PyObject* attr, PyObject* value);
PyObject* type_getAttribute(PyType* type, PyObject* attr);
PyObject* type_getAttributeOrNull(PyType* type, PyObject* attr);
PyObject* type_call(PyType* type, PyList* args, PyDict* kwargs);
void type_print(PyType* type);
PyTuple* type_computeMro(PyType* type);

#endif //CLASS_H
