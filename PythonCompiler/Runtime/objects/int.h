#ifndef PYINT_H
#define PYINT_H
#include "list.h"
#include "object.h"
#include "string.h"

extern PyType* intType;

typedef struct PyInt {
    PyObject base;
    int64_t value;
} PyInt;

PyType* int_createType();
PyObject* int_new(PyType* type);
PyInt* int_newFrom(int64_t value);
PyObject* int_init(PyObject* obj, PyList* args, PyDict* kwargs);
int64_t int_parseString(PyString* str, int base);
PyObject* int_add(PyObject* a, PyObject* b);
PyObject* int_sub(PyObject* a, PyObject* b);
PyObject* int_mult(PyObject* a, PyObject* b);
PyObject* int_div(PyObject* a, PyObject* b);
PyObject* int_floorDiv(PyObject* a, PyObject* b);
PyObject* int_mod(PyObject* a, PyObject* b);
PyObject* int_pow(PyObject* a, PyObject* b);
PyObject* int_bitAnd(PyObject* a, PyObject* b);
PyObject* int_bitOr(PyObject* a, PyObject* b);
PyObject* int_bitXor(PyObject* a, PyObject* b);
PyObject* int_lshift(PyObject* a, PyObject* b);
PyObject* int_rshift(PyObject* a, PyObject* b);
PyObject* int_neg(PyObject* obj);
PyObject* int_invert(PyObject* obj);
void int_print(PyInt* obj);
PyString* int_str(PyObject* obj);

#endif //PYINT_H
