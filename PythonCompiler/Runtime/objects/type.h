#ifndef CLASS_H
#define CLASS_H
#include "dict.h"
#include "string.h"
#include "tuple.h"

#define NOT_IMPLEMENTED ((PyObject*) -1)

typedef PyObject* (*PyTypeCallFn)(PyType*, PyList*, PyDict*);
typedef PyObject* (*PyTypeInitFn)(PyObject*, PyList*, PyDict*);
// TODO: ()(PyType* type, PyList* args, PyDict* kwargs)??
typedef PyObject* (*PyTypeNewFn)();
typedef PyObject* (*PyTypeBinopFn)(PyObject*, PyObject*);

typedef struct PyType {
    PyObject base;
    char* name;
    PyDict* dict;
    PyTuple* bases;
    PyTuple* mro;
    //TODO: Why do i need this? Bc of this: type(type) is type!?
    // PyType* type;

    PyTypeCallFn _call;
    PyTypeNewFn _new;
    PyTypeInitFn _init;

    PyTypeBinopFn _add;
    PyTypeBinopFn _sub;
    PyTypeBinopFn _mult;
    PyTypeBinopFn _div;
} PyType;

PyType* type_create(char* name, int baseCount, ...);
void type_setAttribute(PyType* cls, PyObject* attr, PyObject* value);
PyObject* type_getAttribute(PyType* type, PyObject* attr);
PyObject* type_getAttributeOrNull(PyType* type, PyObject* attr);
PyObject* type_call(PyType* type, PyList* args, PyDict* kwargs);
void type_print(PyType* type);
PyTuple* type_computeMro(PyType* type);

#endif //CLASS_H
