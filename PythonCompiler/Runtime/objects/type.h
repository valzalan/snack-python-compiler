#ifndef CLASS_H
#define CLASS_H
#include "dict.h"
#include "string.h"
#include "tuple.h"

typedef struct PyType {
    PyObject base;
    char* name;
    PyDict* attrs;
    PyTuple* bases;
    PyTuple* mro;
    //TODO: We could do things like these so no attr lookup?
    // void* initMethodPtr;
} PyType;

PyType* type_create(char* name, int baseCount, ...);
void type_setAttribute(PyType* cls, PyObject* attr, PyObject* value);
PyObject* type_getAttribute(PyType* type, PyObject* attr);
PyObject* type_getAttributeOrNull(PyType* type, PyObject* attr);
void type_print(PyType* type);
PyTuple* type_computeMro(PyType* type);

#endif //CLASS_H
