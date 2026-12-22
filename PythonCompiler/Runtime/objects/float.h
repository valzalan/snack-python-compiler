#ifndef PYFLOAT_H
#define PYFLOAT_H
#include "list.h"
#include "object.h"
#include "string.h"

extern PyType* floatType;

typedef struct PyFloat {
    PyObject base;
    double value;
} PyFloat;

PyType* float_createType();
PyObject* float_new(PyType* type);
PyFloat* float_newFrom(double value);
PyObject* float_init(PyObject* obj, PyList* args, PyDict* kwargs);
double float_parseString(PyString* str);
PyObject* float_add(PyObject* a, PyObject* b);
PyObject* float_sub(PyObject* a, PyObject* b);
PyObject* float_mult(PyObject* a, PyObject* b);
PyObject* float_div(PyObject* a, PyObject* b);
PyObject* float_floorDiv(PyObject* a, PyObject* b);
PyObject* float_mod(PyObject* a, PyObject* b);
PyObject* float_pow(PyObject* a, PyObject* b);
PyObject* float_neg(PyObject* obj);
void float_print(PyFloat* obj);
PyString* float_str(PyObject* obj);

#endif //PYFLOAT_H
