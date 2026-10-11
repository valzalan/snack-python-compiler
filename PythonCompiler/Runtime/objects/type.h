#ifndef CLASS_H
#define CLASS_H
#include "dict.h"
#include "string.h"
#include "tuple.h"

typedef struct PyType {
    PyObject base;
    char* name;
    PyDict* dict;
    PyTuple* bases;
    PyTuple* mro;
    //TODO: Why do i need this?
    // PyType* type;
} PyType;

PyType* type_create(char* name, int baseCount, ...);
void type_setAttribute(PyType* cls, PyObject* attr, PyObject* value);
PyObject* type_getAttribute(PyType* type, PyObject* attr);
PyObject* type_getAttributeOrNull(PyType* type, PyObject* attr);
void type_print(PyType* type);
PyTuple* type_computeMro(PyType* type);

#endif //CLASS_H
