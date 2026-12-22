#ifndef BOOL_H
#define BOOL_H
#include "list.h"
#include "object.h"
#include "string.h"

extern PyType* boolType;

typedef struct PyBool {
    PyObject base;
    bool value;
} PyBool;

PyType* bool_createType();
PyObject* bool_new(PyType* type);
PyBool* bool_from(bool value);
PyObject* bool_init(PyObject* obj, PyList* args, PyDict* kwargs);
void bool_print(PyBool* obj);
PyString* bool_str(PyObject* obj);

#endif //BOOL_H
